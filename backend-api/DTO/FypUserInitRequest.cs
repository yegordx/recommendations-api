namespace BackendApi.DTOs;

public class FypUserInitRequest
{
    public int UserId { get; set; }
    public List<int> KeyTagIds { get; set; } = new();
}