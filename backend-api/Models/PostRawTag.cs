namespace BackendApi.Models;

public class PostRawTag
{
    public int PostId { get; set; }
    public Post Post { get; set; } = null!;

    public int RawTagId { get; set; }
    public RawTag RawTag { get; set; } = null!;
}