using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace UploaderIA;

public class FileProcessor
{
    readonly ILogger<FileProcessor> _logger;
    readonly IFileUploader _uploader;
    readonly AppSettings _settings;
    readonly HashSet<string> _allowed = new(StringComparer.OrdinalIgnoreCase) { ".xml", ".txt", ".zip", ".rar" };

    public FileProcessor(ILogger<FileProcessor> logger, IFileUploader uploader, IOptions<AppSettings> opts)
    {
        _logger = logger;
        _uploader = uploader;
        _settings = opts.Value;
    }

    public async Task ProcessAsync(string path)
    {
        if (!File.Exists(path)) return;

        var ext = Path.GetExtension(path);
        if (string.IsNullOrEmpty(ext) || !_allowed.Contains(ext))
        {
            _logger.LogWarning("Arquivo com extensão inválida: {file}", path);
            MoveToFolder(path, _settings.ErrorFolder);
            return;
        }

        _logger.LogInformation("Enviando arquivo: {file}", path);
        try
        {
            var ok = await _uploader.UploadAsync(path, ext);
            if (ok)
            {
                _logger.LogInformation("Upload bem-sucedido: {file}", path);
                MoveToFolder(path, _settings.ProcessedFolder);
            }
            else
            {
                _logger.LogWarning("Upload falhou (servidor retornou erro): {file}", path);
                MoveToFolder(path, _settings.ErrorFolder);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro no upload do arquivo {file}", path);
            MoveToFolder(path, _settings.ErrorFolder);
        }
    }

    void MoveToFolder(string source, string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            var dest = Path.Combine(folder, Path.GetFileName(source));
            if (File.Exists(dest)) dest = Path.Combine(folder, Path.GetFileNameWithoutExtension(source) + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(source));
            File.Move(source, dest);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao mover arquivo {file} para {folder}", source, folder);
        }
    }
}
