using System.Threading.Tasks;

namespace AssignmentApi.Services
{
    public interface IFileStorageService
    {
        Task<string> StoreFileAsync(string originalFileName, byte[] fileData, string contentType);
        Task<byte[]> GetFileAsync(string storedFileName);
        Task<bool> DeleteFileAsync(string storedFileName);
        string GetContentType(string fileName);
        bool IsAllowedFileType(string fileName);
        bool IsFileSizeValid(long fileSize);
    }
}
