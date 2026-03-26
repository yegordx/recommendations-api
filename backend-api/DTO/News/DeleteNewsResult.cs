namespace BackendApi.DTOs.News;

public class DeleteNewsResult
{
    public bool IsSuccess { get; set; }
    public bool IsNotFound { get; set; }
    public bool IsForbidden { get; set; }
}