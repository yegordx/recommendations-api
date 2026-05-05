# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

A news recommender system with three services:

- **`backend-api/`** — ASP.NET Core 8 Web API (C#, .NET 8)
- **`database/`** — PostgreSQL 16 with `pgvector` extension, managed via Docker Compose
- **`recommendation-api/`** — Python FastAPI recommendation engine (OpenAI embeddings + pgvector ANN search)
- **`mobile-app/`** — React Native + Expo mobile client (in progress)

## Commands

### Full stack (Docker)

```bash
cp .env.example .env   # first time only — fill in JWT_KEY and OPENAI_API_KEY
docker compose up -d   # starts postgres, recommendation-api (8000), backend-api (8080→5241)
```

### Backend API (local dev)

```bash
cd backend-api
dotnet run           # runs on http://localhost:5241, Swagger at /swagger
dotnet build
dotnet test          # no tests yet
```

### Recommendation API (local dev)

```bash
cd recommendation-api
pip install -r requirements.txt
uvicorn main:app --reload --port 8000
```

### Entity Framework Migrations

```bash
cd backend-api
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

## Architecture

### Backend API

The API is a minimal ASP.NET Core 8 app with no test project yet. Entry point is [backend-api/Program.cs](backend-api/Program.cs).

**Service registration pattern**: interfaces in `backend-api/ Services/Interfaces/` (note the leading space in the directory name), implementations in `backend-api/ Services/`. All services are registered as `Scoped` in `Program.cs`.

**Auth flow**: `POST /api/auth/register` and `POST /api/auth/login` both return a JWT. Passwords are hashed with BCrypt. JWT settings (issuer, audience, key, expiry) live in `appsettings.json` under `JwtSettings`.

**FYP Engine integration**: `IFypEngineClient` makes real HTTP calls to the Python recommendation API. All calls from PostService/InteractionService are fire-and-forget (no await at call site).

### API Contract

All endpoints are at `http://localhost:5241` (local) or `http://<wifi-ip>:5241` (from phone).
Authenticated endpoints require `Authorization: Bearer <token>` header.

**Auth** (no auth required):
- `POST /api/auth/register` → body: `{ name, email, password, keyTagIds?: int[] }` → `{ token, userId, name, email }`
- `POST /api/auth/login` → body: `{ email, password }` → `{ token, userId, name, email }`

**Posts**:
- `GET /api/posts?page=1&pageSize=20` → `PostResponse[]` (public)
- `GET /api/posts/{id}` → `PostResponse` (public)
- `POST /api/posts` → body: `{ body: string }` → `PostResponse` (auth)
- `DELETE /api/posts/{id}` → 204/403/404 (auth, owner only)

**Interactions** (auth):
- `POST /api/interactions` → body: `{ postId, interactionType, viewDurationSeconds? }` → `InteractionResponse`
  - interactionType: 1=View, 2=Click, 3=Like, 4=Dislike, 5=Save
- `GET /api/interactions/my` → `InteractionResponse[]`

**Tags** (public read, auth write):
- `GET /api/tags/keys` → `{ id, name }[]`
- `GET /api/tags/clusters?keyTagId=` → `{ id, name, keyTagId }[]`

**Recommendations** (auth):
- `GET /api/recommendations/fyp?count=20` → `PostResponse[]`

**PostResponse shape**: `{ id, body, ownerId, ownerName, createdAt, clusterTags: { id, name }[] }`

### Tag Taxonomy (three-level hierarchy)

```
KeyTag (broad category, e.g. "Sports")
  └── ClusterTag (mid-level, e.g. "Football") — holds tag embedding
        └── RawTag (specific extracted tag) — optionally linked to a ClusterTag
```

- `KeyTag` and `ClusterTag` both implement `ITag`.
- `Post` links to tags via join tables `PostRawTag` and `PostClusterTag`.
- `UserInterestProfile` links a `User` to a `ClusterTag` with short-term and long-term embeddings and an actuality score — this is the personalization state per user per cluster.

### Database

PostgreSQL 16 + `pgvector` extension (enabled via `database/init/01-init.sql`). EF Core migrations are in `backend-api/Migrations/`.

Connection string defaults to `localhost:5432`, database `news_recommender`, user/password `postgres/postgres` (matches `.env.example`).

## Recommendation System Design

The full design is documented in `description.txt`. Key points for implementation:

**UserInterestProfile** stores one row per (User, ClusterTag). `ShortTermEmbedding` and `LongTermEmbedding` are computed as exponential moving averages of `PostEmbedding` values from posts the user interacted with — not derived from `ClusterTag.TagEmbedding`. They capture which direction *within* a cluster the user's interests point.

**Search vector per cluster** (used for pgvector retrieval):
```
cluster_vector = ActualityScore * ShortTermEmbedding + (1 - ActualityScore) * LongTermEmbedding
```
`ActualityScore` decays over time (half-life ~7 days) — recent users get ShortTerm-dominated search, inactive users fall back to LongTerm.

**Slot allocation** for N recommendations is proportional to `combined_weight`:
```
combined_weight = LongTermWeight + ActualityScore * ShortTermWeight
```
Each active cluster gets slots proportional to its weight. Search runs **per cluster separately** — never sum all cluster vectors into one, as that loses multi-topic structure.

**Feed assembly**: per-cluster pgvector ANN search → proportional slot allocation → score by `0.7 * relevance + 0.3 * freshness` → add 1-2 exploration posts from `PostTrendingScore` → round-robin ordering across clusters.

**Trending system**: background job every 10 min computes `TrendingScore = Σ(interaction_weight × exp(-age_hours / 12))`, stored in `PostTrendingScore`. Used for exploration slots and cold-start users (no profile yet).
