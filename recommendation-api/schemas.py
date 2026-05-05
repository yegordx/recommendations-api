from pydantic import BaseModel, ConfigDict
from pydantic.alias_generators import to_camel


class _CamelModel(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)


class UserInitRequest(_CamelModel):
    user_id: int
    key_tag_ids: list[int]


class ProcessPostRequest(_CamelModel):
    post_id: int


class UserUpdateRequest(_CamelModel):
    user_id: int
    interaction_id: int


class SearchUpdateRequest(_CamelModel):
    user_id: int
    query: str
