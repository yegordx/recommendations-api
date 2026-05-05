namespace BackendApi.DTOs;

public class ClusterTagResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int KeyTagId { get; set; }
    public string KeyTagName { get; set; } = string.Empty;
}
