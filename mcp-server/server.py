"""
MCP server for news-recommender API.
Provides tools for two agents:
- Data Generator: register users, create posts, send interactions
- Recommendation Evaluator: fetch FYP, get user interactions, evaluate quality
"""
import httpx
from mcp.server.fastmcp import FastMCP

BASE_URL = "http://localhost:5241"

mcp = FastMCP("news-recommender")

# token store: email -> token
_tokens: dict[str, str] = {}


def _auth_header(token: str) -> dict:
    return {"Authorization": f"Bearer {token}"}


# ─── Auth ─────────────────────────────────────────────────────────────────────

@mcp.tool()
def get_key_tags() -> list[dict]:
    """Get all KeyTags (broad interest categories). Use their IDs in register_user."""
    r = httpx.get(f"{BASE_URL}/api/tags/keys")
    r.raise_for_status()
    return r.json()


@mcp.tool()
def register_user(name: str, email: str, password: str, key_tag_ids: list[int]) -> dict:
    """
    Register a new user and store their token internally.
    key_tag_ids: list of KeyTag IDs representing this user's interests.
    Returns: { token, userId, name, email }
    """
    r = httpx.post(f"{BASE_URL}/api/auth/register", json={
        "name": name,
        "email": email,
        "password": password,
        "keyTagIds": key_tag_ids,
    })
    r.raise_for_status()
    data = r.json()
    _tokens[email] = data["token"]
    return data


@mcp.tool()
def login_user(email: str, password: str) -> dict:
    """Login an existing user and store their token. Returns: { token, userId, name, email }"""
    r = httpx.post(f"{BASE_URL}/api/auth/login", json={"email": email, "password": password})
    r.raise_for_status()
    data = r.json()
    _tokens[email] = data["token"]
    return data


# ─── Posts ────────────────────────────────────────────────────────────────────

@mcp.tool()
def create_post(author_email: str, body: str) -> dict:
    """
    Create a post as the given user.
    author_email: email of the registered user (must be registered first).
    body: post text content.
    Returns: PostResponse with id, body, ownerId, ownerName, createdAt, clusterTags.
    """
    token = _tokens.get(author_email)
    if not token:
        raise ValueError(f"No token for {author_email}. Call register_user or login_user first.")
    r = httpx.post(f"{BASE_URL}/api/posts", json={"body": body}, headers=_auth_header(token))
    r.raise_for_status()
    return r.json()


@mcp.tool()
def get_posts(page: int = 1, page_size: int = 20) -> list[dict]:
    """
    Get paginated list of all posts (public, no auth needed).
    Returns list of PostResponse objects.
    """
    r = httpx.get(f"{BASE_URL}/api/posts", params={"page": page, "pageSize": page_size})
    r.raise_for_status()
    return r.json()


# ─── Interactions ─────────────────────────────────────────────────────────────

@mcp.tool()
def send_interaction(
    user_email: str,
    post_id: int,
    interaction_type: int,
    view_duration_seconds: float | None = None,
) -> dict:
    """
    Send an interaction from a user to a post.
    interaction_type: 1=View, 2=Click, 3=Like, 4=Dislike, 5=Save
    view_duration_seconds: only for View (type=1), in seconds.
    Returns: InteractionResponse
    """
    token = _tokens.get(user_email)
    if not token:
        raise ValueError(f"No token for {user_email}. Call register_user or login_user first.")
    payload: dict = {"postId": post_id, "interactionType": interaction_type}
    if view_duration_seconds is not None:
        payload["viewDurationSeconds"] = view_duration_seconds
    r = httpx.post(f"{BASE_URL}/api/interactions", json=payload, headers=_auth_header(token))
    r.raise_for_status()
    return r.json()


@mcp.tool()
def get_my_interactions(user_email: str) -> list[dict]:
    """
    Get all interactions of a specific user.
    Returns list of InteractionResponse objects.
    """
    token = _tokens.get(user_email)
    if not token:
        raise ValueError(f"No token for {user_email}. Call register_user or login_user first.")
    r = httpx.get(f"{BASE_URL}/api/interactions/my", headers=_auth_header(token))
    r.raise_for_status()
    return r.json()


# ─── Tags ─────────────────────────────────────────────────────────────────────

@mcp.tool()
def get_cluster_tags(key_tag_id: int | None = None) -> list[dict]:
    """
    Get ClusterTags (mid-level topics).
    key_tag_id: optional filter by parent KeyTag.
    Returns list of { id, name, keyTagId }.
    """
    params = {}
    if key_tag_id is not None:
        params["keyTagId"] = key_tag_id
    r = httpx.get(f"{BASE_URL}/api/tags/clusters", params=params)
    r.raise_for_status()
    return r.json()


# ─── Recommendations ──────────────────────────────────────────────────────────

@mcp.tool()
def get_recommendations(user_email: str, count: int = 20) -> list[dict]:
    """
    Get personalized FYP recommendations for a user.
    Returns list of PostResponse ordered by relevance + freshness.
    For new users with no interaction history returns trending posts.
    """
    token = _tokens.get(user_email)
    if not token:
        raise ValueError(f"No token for {user_email}. Call register_user or login_user first.")
    r = httpx.get(
        f"{BASE_URL}/api/recommendations/fyp",
        params={"count": count},
        headers=_auth_header(token),
        timeout=30.0,
    )
    r.raise_for_status()
    return r.json()


if __name__ == "__main__":
    mcp.run(transport="stdio")
