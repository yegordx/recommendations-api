"""
UserUpdate: called after every interaction.
1. Loads the interaction + post embedding.
2. Updates UserInterestProfile for the post's cluster:
   - ShortTermEmbedding via EMA (alpha=0.3)
   - LongTermEmbedding via EMA (alpha=0.05)
   - ShortTermWeight / LongTermWeight adjusted by interaction weight
   - ActualityScore reset toward 1.0
"""
import math
import numpy as np
from db import get_conn
from fyp.decay import PROFILE_WEIGHTS

# interaction type values match the C# InteractionType enum
INTERACTION_WEIGHTS = {
    1: 1.0,   # View
    2: 2.0,   # Click
    3: 4.0,   # Like
    4: -4.0,  # Dislike
    5: 5.0,   # Save
}

SHORT_TERM_ALPHA = 0.3
LONG_TERM_ALPHA = 0.05
ACTUALITY_BUMP = 0.3   # how much ActualityScore rises per positive interaction
ACTUALITY_MAX = 1.0


def handle(user_id: int, interaction_id: int) -> None:
    with get_conn() as conn:
        with conn.cursor() as cur:
            # load interaction + post embedding + cluster
            cur.execute(
                """
                SELECT
                    i."InteractionType",
                    p."PostEmbedding",
                    pct."ClusterTagId"
                FROM "Interactions" i
                JOIN "Posts" p ON p."Id" = i."PostId"
                LEFT JOIN "PostClusterTags" pct ON pct."PostId" = p."Id"
                WHERE i."Id" = %s
                """,
                (interaction_id,),
            )
            row = cur.fetchone()

            if row is None or row["PostEmbedding"] is None or row["ClusterTagId"] is None:
                return

            interaction_type = row["InteractionType"]
            post_vec = np.array(row["PostEmbedding"], dtype=np.float32)
            cluster_tag_id = row["ClusterTagId"]
            weight = INTERACTION_WEIGHTS.get(interaction_type, 0.0)

            if weight == 0.0:
                return

            # load existing profile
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
                # create profile on the fly if user didn't select this cluster at init
                cur.execute(
                    """
                    INSERT INTO "UserInterestProfiles"
                        ("UserId", "ClusterTagId", "ShortTermEmbedding", "LongTermEmbedding",
                         "ShortTermWeight", "LongTermWeight", "ActualityScore",
                         "LastInteractionAt", "UpdatedAt")
                    VALUES (%s, %s, %s, %s, %s, %s, %s, NOW(), NOW())
                    """,
                    (user_id, cluster_tag_id,
                     post_vec, post_vec,
                     max(weight, 0.0), max(weight, 0.0),
                     ACTUALITY_BUMP),
                )
                return

            # EMA update for embeddings
            prev_st = np.array(profile["ShortTermEmbedding"], dtype=np.float32) \
                if profile["ShortTermEmbedding"] is not None else post_vec
            prev_lt = np.array(profile["LongTermEmbedding"], dtype=np.float32) \
                if profile["LongTermEmbedding"] is not None else post_vec

            new_st = SHORT_TERM_ALPHA * post_vec + (1 - SHORT_TERM_ALPHA) * prev_st
            new_lt = LONG_TERM_ALPHA * post_vec + (1 - LONG_TERM_ALPHA) * prev_lt

            # weight update (cumulative, floor at 0)
            new_st_weight = max(0.0, profile["ShortTermWeight"] + weight)
            new_lt_weight = max(0.0, profile["LongTermWeight"] + weight * LONG_TERM_ALPHA)

            # actuality score: bump up on positive interaction, damp on negative
            actuality = profile["ActualityScore"]
            if weight > 0:
                actuality = min(ACTUALITY_MAX, actuality + ACTUALITY_BUMP * (1 - actuality))
            else:
                actuality = max(0.0, actuality - ACTUALITY_BUMP)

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

