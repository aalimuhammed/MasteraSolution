using Microsoft.AspNetCore.Http;

namespace Mastera.Application.Abstraction
{
    public interface IFileServices
    {
        Task<string> SaveAttachmentAsync(IFormFile attachment, string folderName, CancellationToken cancellationToken);
        void DeleteFile(string folderName, string fileName);
        IEnumerable<string> GetAllFiles(string folderName);
    }
}