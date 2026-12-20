using GymManagementSystem.Service.Contract;

namespace GymManagementSystem.Services
{
    public class AttachementsService : IAttachementsService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedExtensions = [".jpg", ".png", ".jpeg"];
        private readonly ILogger<AttachementsService> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AttachementsService(ILogger<AttachementsService> logger, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }


        public async Task<string?> UploadAsyn(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead)
                return null!;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"rejected upload bec file too large: {fileStream.Length}");
                return null!;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"rejected upload bec file extentison is invaild: {extension}");
                return null!;
            }

            var folderFullPath = Path.Combine(_webHostEnvironment.ContentRootPath, folderName);
            Directory.CreateDirectory(folderFullPath);

            var storedFileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(folderFullPath, storedFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception)
            {
                _logger.LogWarning($"Failed to upload file:{storedFileName}");
                return null!;

            }



        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                var folderPath = Path.Combine(_webHostEnvironment.ContentRootPath, folderName);
                var filePath = Path.Combine(folderPath, Path.GetFileName(fileName));

                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to remove file from server");
                return false;
            }
        }



        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            var folderPath = Path.Combine(_webHostEnvironment.ContentRootPath, folderName);
            var filePath = Path.Combine(folderPath, Path.GetFileName(fileName));

            if (!File.Exists(filePath))
                return null;

            var extension = Path.GetExtension(fileName);
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);
        }
    }
}
