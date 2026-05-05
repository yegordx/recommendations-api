from fastapi import FastAPI, HTTPException
from schemas import UserInitRequest, ProcessPostRequest, UserUpdateRequest, SearchUpdateRequest
from fyp import user_init, process_post, user_update, get_fyp, search_update

app = FastAPI(title="FYP Recommendation Engine")


@app.get("/health")
def health():
    return {"status": "ok"}


@app.post("/fyp/user/init", status_code=204)
def fyp_user_init(request: UserInitRequest):
    user_init.handle(request.user_id, request.key_tag_ids)


@app.post("/fyp/post/process", status_code=204)
async def fyp_process_post(request: ProcessPostRequest):
    await process_post.handle(request.post_id)


@app.post("/fyp/user/update", status_code=204)
def fyp_user_update(request: UserUpdateRequest):
    user_update.handle(request.user_id, request.interaction_id)


@app.post("/fyp/search/update", status_code=204)
async def fyp_search_update(request: SearchUpdateRequest):
    await search_update.handle(request.user_id, request.query)


@app.get("/fyp", response_model=list[int])
def fyp_get(user_id: int, count: int = 20, exclude: str = ""):
    exclude_ids = [int(x) for x in exclude.split(",") if x.strip()] if exclude else []
    return get_fyp.handle(user_id, count, exclude_ids)
