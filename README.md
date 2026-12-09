# News Recommender — backend

The server side of a personalised news feed: users write short posts, read, like, save and search, and every user gets a "For You" feed built from what they actually engage with.

Three services share one PostgreSQL database:

- **backend-api** — ASP.NET Core 8 REST API: accounts and JWT, posts, interactions, tags, search, analytics; the only service the app talks to.
- **recommendation-api** — Python FastAPI "FYP engine": embeds posts with OpenAI, keeps a per-user interest profile and assembles the feed with pgvector.
- **database** — PostgreSQL 16 with the `pgvector` extension.

The mobile client lives in a separate repository: [RecommendationsMobileApp](https://github.com/yegordx/RecommendationsMobileApp).

## Architecture

```mermaid
flowchart LR
    App["Mobile app<br/>(Expo)"] -->|"REST + JWT"| API["backend-api<br/>ASP.NET Core 8"]
    API -->|"EF Core"| DB[("PostgreSQL 16<br/>+ pgvector")]
    API -->|"post created, interaction, search<br/>(fire-and-forget)"| FYP["recommendation-api<br/>FastAPI"]
    API -->|"GET /fyp"| FYP
    FYP -->|"embeddings"| OAI["OpenAI<br/>text-embedding-3-small"]
    FYP -->|"vectors, profiles,<br/>ANN search"| DB
    Job["TrendingScoreJob<br/>every 10 min"] --> DB
```

The backend stores raw facts — who did what with which post. The engine turns them into vectors and profiles, and the backend asks it for the ordered list of post ids when the app opens the feed.

## How the feed is built

**Tags in three levels.** `RawTag` (what the author typed) → `ClusterTag` (a topic such as *AI* or *Football*, with its own embedding) → `KeyTag` (a broad category such as *Technology*). So "ChatGPT" and "neural networks" end up in the same topic.

**When a post is created** the engine embeds its text and links it to the nearest `ClusterTag` by cosine distance.

**When a user interacts** the engine updates that user's profile for the post's topic. Each action has a weight:

| View | Click | Search | Like | Save | Dislike |
|---|---|---|---|---|---|
| +1 | +2 | +1.5 | +4 | +5 | −4 |

A profile row per (user, topic) holds two moving averages of the embeddings of posts the user engaged with: a fast **short-term** one (α = 0.3) and a slow **long-term** one (α = 0.05), plus their weights and an **actuality** score. They point to *where inside a topic* the user's interest lies, not to the topic itself.

Actuality and the short-term weight fade with time since the user's last action in the topic, `× e^(−days / 7)`. The fade is applied whenever a profile is read, so a user back after a month gets a feed led by long-term interests.

**When the app asks for the feed** (`GET /api/recommendations/fyp`):

1. For each of the user's topics: `search_vector = actuality × short_term + (1 − actuality) × long_term`.
2. Feed slots are shared between topics in proportion to `long_term_weight + actuality × short_term_weight`.
3. A separate pgvector nearest-neighbour search runs per topic, skipping posts the user has already seen. Topics are never merged into one vector, so several interests stay separate.
4. Candidates are ranked by `0.7 × relevance + 0.3 × freshness` (freshness `e^(−age_h / 24)`).
5. Up to two **exploration** slots come from trending posts, so the feed does not close into a bubble.
6. Topics are interleaved round-robin.

**Trending.** A background job in the backend recomputes `Σ weight × e^(−age_h / 12)` for recent posts every 10 minutes. New users with no profile get the trending feed; on sign-up they pick broad categories, which seeds their first profile.

## Quick start

You need Docker and an OpenAI API key; Python 3.12 for the optional demo-data scripts.

```bash
cp .env.example .env            # set OPENAI_API_KEY, JWT_KEY (32+ characters) and ADMIN_EMAIL
docker compose up -d --build    # backend-api :5241; postgres and the engine on this machine only
                                # the backend applies EF Core migrations on start

# optional: demo data — categories, topics, users (password: password123), posts, interactions
docker compose exec -T postgres psql -U postgres -d news_recommender < database/seed.sql
docker compose exec -T postgres psql -U postgres -d news_recommender < database/seed_ua.sql   # Ukrainian names

# embed seeded topics and posts, then rebuild profiles from seeded interactions
cd recommendation-api
pip install -r requirements.txt
python seed_embeddings.py
python rebuild_profiles.py
```

The two scripts read `DATABASE_URL` and `OPENAI_API_KEY` from the environment or from `recommendation-api/.env`.

Swagger UI is at `http://localhost:5241/swagger` when the backend runs in Development mode (`cd backend-api && dotnet run`).

## Configuration

`.env` at the repository root (see [.env.example](.env.example)):

| Variable | Purpose |
|---|---|
| `POSTGRES_DB`, `POSTGRES_USER`, `POSTGRES_PASSWORD`, `POSTGRES_PORT` | database |
| `OPENAI_API_KEY` | embeddings for posts, topics and search queries |
| `JWT_KEY` | signing key for access tokens, at least 32 characters |
| `ADMIN_EMAIL` | the account that may add categories and topics; it gets the `admin` role at login |

PostgreSQL and the engine are published on `127.0.0.1` only; the backend on `:5241` is open to the local network so a phone can reach it.

## API

Authenticated endpoints need `Authorization: Bearer <token>`.

| Method | Path | Auth | What it does |
|---|---|---|---|
| `POST` | `/api/auth/register` | — | `{ name, email, password, keyTagIds? }` → token |
| `POST` | `/api/auth/login` | — | `{ email, password }` → token |
| `GET` | `/api/posts?page=&pageSize=&ownerId=` | — | latest posts, optionally of one author |
| `GET` | `/api/posts/{id}` | — | one post |
| `GET` | `/api/posts/search?q=` | — | text search |
| `POST` | `/api/posts` | ✓ | create a post |
| `DELETE` | `/api/posts/{id}` | ✓ | delete your own post |
| `POST` | `/api/posts/search/track` | ✓ | record a search as an interest signal |
| `POST` | `/api/interactions` | ✓ | `{ postId, interactionType, viewDurationSeconds? }` — 1 View, 2 Click, 3 Like, 4 Dislike, 5 Save |
| `GET` | `/api/interactions/my` | ✓ | your interactions |
| `GET` | `/api/recommendations/fyp?count=20` | ✓ | your feed |
| `GET` | `/api/analytics/my` | ✓ | your activity by type, top topics, activity by day |
| `GET` | `/api/tags/keys` | — | broad categories |
| `GET` | `/api/tags/clusters?keyTagId=` | — | topics |
| `GET` | `/api/tags/raw/search?q=` | — | tag suggestions |
| `POST` | `/api/tags/keys`, `/api/tags/clusters` | admin | add a category / topic |
| `GET` | `/health` | — | liveness |

Every post comes with `likeCount` — the number of users who liked it.

The engine (`:8000`) is internal: `/fyp/post/process`, `/fyp/user/init`, `/fyp/user/update`, `/fyp/search/update`, `GET /fyp`.

## Project layout

```
backend-api/           ASP.NET Core 8 API
  Controllers/         REST endpoints
  Services/            business logic
  BackgroundJobs/      trending score job
  Migrations/          EF Core migrations
recommendation-api/    FastAPI FYP engine
  fyp/                 process_post, user_init, user_update, search_update, get_fyp
  seed_embeddings.py   one-off: embed topics and posts
  rebuild_profiles.py  one-off: replay all interactions into profiles
database/              init script (pgvector) and demo seeds
mcp-server/            MCP tools to generate test users, posts and interactions with an AI agent
description.txt        full design of the recommender (in Russian)
```

## Tech stack

C# / .NET 8, ASP.NET Core, Entity Framework Core + Npgsql + pgvector, BCrypt, JWT; Python 3.12, FastAPI, psycopg2, NumPy, OpenAI `text-embedding-3-small`; PostgreSQL 16 + pgvector; Docker Compose.

## Status

A working prototype for local use, without automated tests. The engine has no authentication of its own: keep it off the network, as `docker-compose.yml` does.
