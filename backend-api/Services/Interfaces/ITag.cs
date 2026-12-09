using Pgvector;

namespace BackendApi.Services.Interfaces;

public interface ITag
{
    int Id { get; set; }
    string Name { get; set; }
    Vector? TagEmbedding { get; set; }
}