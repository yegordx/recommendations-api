namespace BackendApi.DTOs;

public class FypSearchUpdateRequest
{
    public int UserId { get; set; }
    public string Query { get; set; } = string.Empty;
}
