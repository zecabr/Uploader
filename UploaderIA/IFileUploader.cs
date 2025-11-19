namespace UploaderIA;

public interface IFileUploader
{
    Task<bool> UploadAsync(string filePath, string extension);
}
