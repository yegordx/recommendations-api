"""
One-time script to:
1. Generate and save embeddings for all ClusterTags that have NULL TagEmbedding.
2. Call process_post for all posts that have NULL PostEmbedding.
"""
import asyncio
import sys
import os

sys.path.insert(0, os.path.dirname(__file__))

from db import get_conn
from embeddings import embed
from fyp import process_post


async def seed_cluster_tag_embeddings() -> None:
    with get_conn() as conn:
        with conn.cursor() as cur:
            cur.execute('SELECT "Id", "Name" FROM "ClusterTags" WHERE "TagEmbedding" IS NULL')
            tags = cur.fetchall()

    if not tags:
        print("All ClusterTags already have embeddings.")
        return

    print(f"Embedding {len(tags)} ClusterTags...")
    for tag in tags:
        embedding = await embed(tag["Name"])
        with get_conn() as conn:
            with conn.cursor() as cur:
                cur.execute(
                    'UPDATE "ClusterTags" SET "TagEmbedding" = %s WHERE "Id" = %s',
                    (embedding, tag["Id"]),
                )
        print(f"  ✓ ClusterTag {tag['Id']}: {tag['Name']}")


async def backfill_post_embeddings() -> None:
    with get_conn() as conn:
        with conn.cursor() as cur:
            cur.execute('SELECT "Id" FROM "Posts" WHERE "PostEmbedding" IS NULL')
            posts = cur.fetchall()

    if not posts:
        print("All posts already have embeddings.")
        return

    print(f"Processing {len(posts)} posts...")
    for post in posts:
        await process_post.handle(post["Id"])
        print(f"  ✓ Post {post['Id']}")


async def main() -> None:
    await seed_cluster_tag_embeddings()
    await backfill_post_embeddings()
    print("Done.")


if __name__ == "__main__":
    asyncio.run(main())
