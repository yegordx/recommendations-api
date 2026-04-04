namespace BackendApi.Services.Interfaces;

public interface ITag
{
    int Id { get; set; }
    string Name { get; set; }
    string? TagEmbedding { get; set; }
}