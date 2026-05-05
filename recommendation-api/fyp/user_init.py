"""
UserInit: called after registration with user's selected KeyTagIds.
Creates a UserInterestProfile row for every ClusterTag under the selected KeyTags.
Profiles start with null embeddings — they get filled in on first interactions.
"""
import numpy as np
from db import get_conn


def handle(user_id: int, key_tag_ids: list[int]) -> None:
    with get_conn() as conn:
        with conn.cursor() as cur:
            # fetch all cluster tags belonging to the selected key tags
            cur.execute(
                """
                SELECT "Id" FROM "ClusterTags"
                WHERE "KeyTagId" = ANY(%s)
                """,
                (key_tag_ids,),
            )
            cluster_tag_ids = [row["Id"] for row in cur.fetchall()]

            if not cluster_tag_ids:
                return

            # insert profiles, skip if already exists (idempotent)
            for ct_id in cluster_tag_ids:
                cur.execute(
                    """
                    INSERT INTO "UserInterestProfiles"
                        ("UserId", "ClusterTagId", "ShortTermWeight", "LongTermWeight",
                         "ActualityScore", "UpdatedAt")
                    VALUES (%s, %s, 0.0, 0.0, 0.0, NOW())
                    ON CONFLICT ("UserId", "ClusterTagId") DO NOTHING
                    """,
                    (user_id, ct_id),
                )
