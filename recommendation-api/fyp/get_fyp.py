"""
GetFyp: returns ordered list of post IDs for user's feed.

Algorithm:
1. Load user's active profiles (ActualityScore > 0 or has embeddings).
2. For each cluster compute search_vector = ActualityScore * ST + (1 - ActualityScore) * LT.
3. Allocate feed slots proportionally by combined_weight.
4. Per-cluster pgvector ANN search, excluding already-seen posts.
5. Score candidates: 0.7 * relevance + 0.3 * freshness.
6. Fill remaining slots from trending (exploration).
7. Round-robin interleave across clusters.
"""
import math
import random
import numpy as np
from datetime import datetime, timezone
from db import get_conn
from fyp.decay import PROFILE_WEIGHTS

FRESHNESS_HALF_LIFE_HOURS = 24.0
RELEVANCE_WEIGHT = 0.7
FRESHNESS_WEIGHT = 0.3
EXPLORATION_SLOTS = 2


def handle(user_id: int, count: int, exclude_ids: list[int] | None = None) -> list[int]:
    with get_conn() as conn:
        with conn.cursor() as cur:
            # load active profiles
            cur.execute(
                f"""
                SELECT "ClusterTagId",
                       "ShortTermEmbedding", "LongTermEmbedding",
                       {PROFILE_WEIGHTS}
                FROM "UserInterestProfiles"
                WHERE "UserId" = %s
                  AND ("ShortTermEmbedding" IS NOT NULL OR "LongTermEmbedding" IS NOT NULL)
                """,
                (user_id,),
            )
            profiles = cur.fetchall()

            # the user's own posts never go into their feed
            cur.execute('SELECT "Id" FROM "Posts" WHERE "OwnerId" = %s', (user_id,))
            own_ids = {row["Id"] for row in cur.fetchall()}

            # cold start: return trending
            if not profiles:
                return _get_trending(cur, count, exclude=own_ids | set(exclude_ids or []))

            # already-seen post ids (interacted with + explicitly excluded by caller + own posts)
            cur.execute(
                'SELECT DISTINCT "PostId" FROM "Interactions" WHERE "UserId" = %s',
                (user_id,),
            )
            seen_ids = {row["PostId"] for row in cur.fetchall()} | own_ids
            if exclude_ids:
                seen_ids |= set(exclude_ids)

            # clusters the user has explicitly disliked (net dislike signal in interaction history)
            cur.execute(
                """
                SELECT DISTINCT pct."ClusterTagId"
                FROM "Interactions" i
                JOIN "PostClusterTags" pct ON pct."PostId" = i."PostId"
                WHERE i."UserId" = %s AND i."InteractionType" = 4
                """,
                (user_id,),
            )
            disliked_cluster_ids = {row["ClusterTagId"] for row in cur.fetchall()}

            # posts that touch ANY disliked cluster — exclude everywhere (ANN + exploration)
            if disliked_cluster_ids:
                cur.execute(
                    """
                    SELECT DISTINCT "PostId" FROM "PostClusterTags"
                    WHERE "ClusterTagId" = ANY(%s)
                    """,
                    (list(disliked_cluster_ids),),
                )
                seen_ids |= {row["PostId"] for row in cur.fetchall()}

            # compute per-cluster search vectors and weights
            clusters = []
            total_weight = 0.0
            for p in profiles:
                st = np.array(p["ShortTermEmbedding"], dtype=np.float32) \
                    if p["ShortTermEmbedding"] is not None else None
                lt = np.array(p["LongTermEmbedding"], dtype=np.float32) \
                    if p["LongTermEmbedding"] is not None else None

                if st is None and lt is None:
                    continue

                a = p["ActualityScore"]
                if st is not None and lt is not None:
                    search_vec = a * st + (1 - a) * lt
                else:
                    search_vec = st if st is not None else lt

                combined_weight = p["LongTermWeight"] + a * p["ShortTermWeight"]
                if combined_weight <= 0:
                    continue  # disliked cluster — skip entirely

                clusters.append({
                    "cluster_tag_id": p["ClusterTagId"],
                    "search_vec": search_vec,
                    "weight": combined_weight,
                    "actuality": a,
                })
                total_weight += combined_weight

            if not clusters:
                return _get_trending(cur, count, exclude=set(exclude_ids) if exclude_ids else None)

            # allocate slots (leave EXPLORATION_SLOTS for trending)
            main_slots = max(1, count - EXPLORATION_SLOTS)
            per_cluster: list[tuple[dict, int]] = []
            for c in clusters:
                slots = max(1, round(main_slots * c["weight"] / total_weight))
                per_cluster.append((c, slots))

            # per-cluster ANN search
            cluster_posts: list[list[dict]] = []
            now = datetime.now(timezone.utc)
            for c, slots in per_cluster:
                fetch = slots * 3  # over-fetch to allow scoring + dedup
                cur.execute(
                    """
                    SELECT p."Id", p."CreatedAt",
                           (p."PostEmbedding" <=> %s) AS distance
                    FROM "Posts" p
                    JOIN "PostClusterTags" pct ON pct."PostId" = p."Id"
                    WHERE pct."ClusterTagId" = %s
                      AND p."PostEmbedding" IS NOT NULL
                      AND p."Id" != ALL(%s)
                    ORDER BY p."PostEmbedding" <=> %s
                    LIMIT %s
                    """,
                    (c["search_vec"], c["cluster_tag_id"],
                     list(seen_ids), c["search_vec"], fetch),
                )
                rows = cur.fetchall()

                scored = []
                for row in rows:
                    age_hours = (now - row["CreatedAt"].replace(tzinfo=timezone.utc)).total_seconds() / 3600
                    freshness = math.exp(-age_hours / FRESHNESS_HALF_LIFE_HOURS)
                    relevance = 1.0 - float(row["distance"])  # cosine distance → similarity
                    score = RELEVANCE_WEIGHT * relevance + FRESHNESS_WEIGHT * freshness
                    score *= random.uniform(0.95, 1.05)  # small jitter for scoring variety
                    scored.append({"id": row["Id"], "score": score})

                scored.sort(key=lambda x: x["score"], reverse=True)
                cluster_posts.append([s["id"] for s in scored[:slots]])

            # round-robin interleave
            result: list[int] = []
            while len(result) < main_slots and any(cluster_posts):
                for bucket in cluster_posts:
                    if bucket and len(result) < main_slots:
                        result.append(bucket.pop(0))

            # exploration slots from trending
            trending = _get_trending(cur, EXPLORATION_SLOTS, exclude=set(result) | seen_ids)
            result.extend(trending)

            # shuffle for feed variety on each request
            random.shuffle(result)

            return result[:count]


def _get_trending(cur, count: int, exclude: set[int] | None = None) -> list[int]:
    exclude_ids = list(exclude) if exclude else []
    cur.execute(
        """
        SELECT "PostId" FROM "PostTrendingScores"
        WHERE "PostId" != ALL(%s)
        ORDER BY "Score" DESC
        LIMIT %s
        """,
        (exclude_ids, count),
    )
    return [row["PostId"] for row in cur.fetchall()]
