namespace Infrastructure.Configuration;

public class DrivinApiOptions
{
    public const string SectionName = "DrivinApi";
    
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}

