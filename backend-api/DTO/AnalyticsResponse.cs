namespace BackendApi.DTOs;

public class AnalyticsResponse
{
    public Dictionary<string, int> InteractionsByType { get; set; } = new();
    public List<TopicCount> TopTopics { get; set; } = new();
    public List<DailyActivity> DailyActivity { get; set; } = new();
}

public class TopicCount
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DailyActivity
{
    public string Date { get; set; } = string.Empty;
    public int Views { get; set; }
    public int Likes { get; set; }
    public int Dislikes { get; set; }
    public int Saves { get; set; }
}
