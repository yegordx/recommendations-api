namespace BackendApi.DTOs.News;

public class UpdateNewsResult
{
    public bool IsSuccess { get; set; }
    public bool IsNotFound { get; set; }
    public bool IsForbidden { get; set; }
    public NewsResponse? News { get; set; }
}