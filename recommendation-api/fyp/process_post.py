"""
ProcessPost: called after a post is created.
1. Fetches post body from DB.
2. Computes embedding via OpenAI.
3. Saves PostEmbedding to Posts table.
4. Finds the best-matching ClusterTag via cosine similarity (pgvector).
5. Creates PostClusterTag link.
"""
import numpy as np
from db import get_conn
from embeddings import embed


async def handle(post_id: int) -> None:
    # fetch post body synchronously first
    with get_conn() as conn:
        with conn.cursor() as cur:
            cur.execute(
                'SELECT "Body" FROM "Posts" WHERE "Id" = %s',
                (post_id,),
            )
            row = cur.fetchone()

    if row is None:
        return

    # embed outside the db connection so async call doesn't block the pool
    post_embedding = await embed(row["Body"])

    with get_conn() as conn:
        with conn.cursor() as cur:
            # save embedding to post
            cur.execute(
                'UPDATE "Posts" SET "PostEmbedding" = %s WHERE "Id" = %s',
                (post_embedding, post_id),
            )

            # find closest cluster tag by cosine distance
            cur.execute(
                """
                SELECT "Id" FROM "ClusterTags"
                WHERE "TagEmbedding" IS NOT NULL
                ORDER BY "TagEmbedding" <=> %s
                LIMIT 1
                """,
                (post_embedding,),
            )
            cluster_row = cur.fetchone()
            if cluster_row is None:
                return

            cluster_tag_id = cluster_row["Id"]

            cur.execute(
                """
                INSERT INTO "PostClusterTags" ("PostId", "ClusterTagId")
                VALUES (%s, %s)
                ON CONFLICT DO NOTHING
                """,
                (post_id, cluster_tag_id),
            )
