from pydantic_settings import BaseSettings


class Settings(BaseSettings):
    database_url: str = "postgresql://postgres:postgres@localhost:5432/news_recommender"
    openai_api_key: str
    openai_embedding_model: str = "text-embedding-3-small"
    embedding_dim: int = 1536  # text-embedding-3-small dimension

    class Config:
        env_file = ".env"


settings = Settings()
