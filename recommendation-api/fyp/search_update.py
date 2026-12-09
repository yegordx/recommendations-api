"""
SearchUpdate: called after a user performs a search query.
1. Embeds the search query via OpenAI.
2. Finds the closest ClusterTag via pgvector cosine distance.
3. Updates UserInterestProfile for that cluster using the same EMA logic
   as user_update, but with SEARCH_WEIGHT (weaker than Like, stronger than View).
"""
import numpy as np
from db import get_conn
from fyp.decay import PROFILE_WEIGHTS
from embeddings import embed

SEARCH_WEIGHT = 1.5      # explicit intent, but passive — between View(1.0) and Click(2.0)
SHORT_TERM_ALPHA = 0.3
LONG_TERM_ALPHA = 0.05
ACTUALITY_BUMP = 0.3
ACTUALITY_MAX = 1.0


async def handle(user_id: int, query: str) -> None:
    query_embedding = await embed(query)
    query_vec = np.array(query_embedding, dtype=np.float32)

    with get_conn() as conn:
        with conn.cursor() as cur:
            cur.execute(
                """
                SELECT "Id" FROM "ClusterTags"
                WHERE "TagEmbedding" IS NOT NULL
                ORDER BY "TagEmbedding" <=> %s
                LIMIT 1
                """,
                (query_embedding,),
            )
            cluster_row = cur.fetchone()
            if cluster_row is None:
                return

            cluster_tag_id = cluster_row["Id"]

            cur.execute(
                f"""
                SELECT "Id", "ShortTermEmbedding", "LongTermEmbedding",
                       {PROFILE_WEIGHTS}
                FROM "UserInterestProfiles"
                WHERE "UserId" = %s AND "ClusterTagId" = %s
                """,
                (user_id, cluster_tag_id),
            )
            profile = cur.fetchone()

            if profile is None:
                cur.execute(
                    """
                    INSERT INTO "UserInterestProfiles"
                        ("UserId", "ClusterTagId", "ShortTermEmbedding", "LongTermEmbedding",
                         "ShortTermWeight", "LongTermWeight", "ActualityScore",
                         "LastInteractionAt", "UpdatedAt")
                    VALUES (%s, %s, %s, %s, %s, %s, %s, NOW(), NOW())
                    """,
                    (user_id, cluster_tag_id,
                     query_vec, query_vec,
                     SEARCH_WEIGHT, SEARCH_WEIGHT * LONG_TERM_ALPHA,
                     ACTUALITY_BUMP),
                )
                return

            prev_st = np.array(profile["ShortTermEmbedding"], dtype=np.float32) \
                if profile["ShortTermEmbedding"] is not None else query_vec
            prev_lt = np.array(profile["LongTermEmbedding"], dtype=np.float32) \
                if profile["LongTermEmbedding"] is not None else query_vec

            new_st = SHORT_TERM_ALPHA * query_vec + (1 - SHORT_TERM_ALPHA) * prev_st
            new_lt = LONG_TERM_ALPHA * query_vec + (1 - LONG_TERM_ALPHA) * prev_lt

            new_st_weight = max(0.0, profile["ShortTermWeight"] + SEARCH_WEIGHT)
            new_lt_weight = max(0.0, profile["LongTermWeight"] + SEARCH_WEIGHT * LONG_TERM_ALPHA)

            actuality = profile["ActualityScore"]
            actuality = min(ACTUALITY_MAX, actuality + ACTUALITY_BUMP * (1 - actuality))

            cur.execute(
                """
                UPDATE "UserInterestProfiles"
                SET "ShortTermEmbedding" = %s,
                    "LongTermEmbedding"  = %s,
                    "ShortTermWeight"    = %s,
                    "LongTermWeight"     = %s,
                    "ActualityScore"     = %s,
                    "LastInteractionAt"  = NOW(),
                    "UpdatedAt"          = NOW()
                WHERE "Id" = %s
                """,
                (new_st, new_lt,
                 new_st_weight, new_lt_weight,
                 actuality,
                 profile["Id"]),
            )
