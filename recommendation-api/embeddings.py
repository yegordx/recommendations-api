import numpy as np
from openai import AsyncOpenAI
from config import settings

_client = AsyncOpenAI(api_key=settings.openai_api_key)


async def embed(text: str) -> np.ndarray:
    response = await _client.embeddings.create(
        model=settings.openai_embedding_model,
        input=text,
    )
    return np.array(response.data[0].embedding, dtype=np.float32)
