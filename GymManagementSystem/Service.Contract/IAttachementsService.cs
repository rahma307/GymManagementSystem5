namespace GymManagementSystem.Service.Contract
{
    public interface IAttachementsService
    {
        Task<string?> UploadAsyn(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);

        bool Delete(string fileName, string folderName);

        (Stream stream, string contentType)? GetFile(string fileName, string folderName);
}
}

