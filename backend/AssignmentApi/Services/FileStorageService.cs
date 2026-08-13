using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AssignmentApi.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _storagePath;
        private readonly long _maxFileSizeBytes;
        private readonly string[] _allowedExtensions = { ".pdf", ".doc", ".docx" };
        private readonly string[] _allowedContentTypes = 
        {
            "application/pdf",
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
        };

        public FileStorageService()
        {
            // Store files in a "uploads" directory relative to the application
            _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            _maxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

            // Ensure directory exists
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public async Task<string> StoreFileAsync(string originalFileName, byte[] fileData, string contentType)
        {
            // Validate file size
            if (!IsFileSizeValid(fileData.Length))
            {
                throw new InvalidOperationException("File size cannot exceed 10 MB.");
            }

            // Validate file type
            if (!IsAllowedFileType(originalFileName))
            {
                throw new InvalidOperationException("Only PDF and DOCX files are allowed.");
            }

            // Validate content type
            if (!_allowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Invalid file content type.");
            }

            // Generate unique filename
            var extension = Path.GetExtension(originalFileName);
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(_storagePath, storedFileName);

            // Write file
            await File.WriteAllBytesAsync(fullPath, fileData);

            return storedFileName;
        }

        public async Task<byte[]> GetFileAsync(string storedFileName)
        {
            var fullPath = Path.Combine(_storagePath, storedFileName);
            
            if (!File.Exists(fullPath))
            {
                throw new FileNotFoundException("File not found.");
            }

            return await File.ReadAllBytesAsync(fullPath);
        }

        public Task<bool> DeleteFileAsync(string storedFileName)
        {
            var fullPath = Path.Combine(_storagePath, storedFileName);
            
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                return Task.FromResult(true);
            }

            return Task.FromResult(false);
        }

        public string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                _ => "application/octet-stream"
            };
        }

        public bool IsAllowedFileType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }

        public bool IsFileSizeValid(long fileSize)
        {
            return fileSize <= _maxFileSizeBytes;
        }
    }
}
