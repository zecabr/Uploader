namespace UploaderIA;

public class AppSettings
{
    public string WatchFolder { get; set; } = "C:\\EstudoIA\\watch";
    public string ProcessedFolder { get; set; } = "C:\\EstudoIA\\processed";
    public string ErrorFolder { get; set; } = "C:\\EstudoIA\\error";
    public string ApiUrl { get; set; } = "https://example.com/api/upload";
    public string? ApiKey { get; set; }
    public int ScanIntervalMs { get; set; } = 15000;
}
