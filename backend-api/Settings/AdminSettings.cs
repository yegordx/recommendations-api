namespace BackendApi.Settings;

/// <summary>Accounts that may edit the shared taxonomy (key tags and cluster tags).</summary>
public class AdminSettings
{
    public List<string> Emails { get; set; } = new();
}
