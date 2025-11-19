using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace UploaderIA;

public class FileUploader : IFileUploader
{
    readonly HttpClient _client;
    readonly ILogger<FileUploader> _logger;
    readonly AppSettings _settings;

    public FileUploader(HttpClient client, ILogger<FileUploader> logger, IOptions<AppSettings> opts)
    {
        _client = client;
        _logger = logger;
        _settings = opts.Value;
        _client.Timeout = TimeSpan.FromMinutes(5);
    }

    public async Task<bool> UploadAsync(string filePath, string extension)
    {
        if (!string.IsNullOrEmpty(_settings.ApiKey))
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

        using var content = new MultipartFormDataContent();
        using var fs = File.OpenRead(filePath);
        var fileContent = new StreamContent(fs);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", Path.GetFileName(filePath));

        content.Add(new StringContent(extension), "extension");

        var resp = await _client.PostAsync(_settings.ApiUrl, content);
        _logger.LogInformation("API response: {status}", resp.StatusCode);
        return resp.IsSuccessStatusCode;
    }
}
