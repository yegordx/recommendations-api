"""
Rebuilds UserInterestProfiles from scratch by replaying all interactions
through user_update. Run this after post embeddings have been seeded.
"""
import asyncio
import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from db import get_conn
from fyp import user_update


def main() -> None:
    with get_conn() as conn:
        with conn.cursor() as cur:
            cur.execute('DELETE FROM "UserInterestProfiles"')
            print("Cleared UserInterestProfiles.")

            cur.execute("""
                SELECT i."Id", i."UserId", i."InteractionType"
                FROM "Interactions" i
                JOIN "Posts" p ON p."Id" = i."PostId"
                WHERE p."PostEmbedding" IS NOT NULL
                ORDER BY i."CreatedAt"
            """)
            interactions = cur.fetchall()

    print(f"Replaying {len(interactions)} interactions...")
    for row in interactions:
        user_update.handle(row["UserId"], row["Id"])
        print(f"  ✓ interaction {row['Id']} (user {row['UserId']}, type {row['InteractionType']})")

    with get_conn() as conn:
        with conn.cursor() as cur:
            cur.execute('SELECT COUNT(*) FROM "UserInterestProfiles"')
            count = cur.fetchone()["count"]

    print(f"Done. UserInterestProfiles rows: {count}")


if __name__ == "__main__":
    main()
