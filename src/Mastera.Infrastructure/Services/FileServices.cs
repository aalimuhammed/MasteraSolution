using Mastera.Application.Abstraction;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Mastera.Infrastructure.Services
{
    internal class FileServices : IFileServices
    {
        private readonly IWebHostEnvironment _environment;
        public FileServices(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
        public void DeleteFile(string folderName, string fileName)
        {
            if (string.IsNullOrWhiteSpace(folderName) || string.IsNullOrWhiteSpace(fileName))
                return;
            try
            {
                var filePath = Path.Combine(_environment.WebRootPath, folderName, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("An Error Occurred when deleting a file", ex.InnerException);
            }
        }

        public IEnumerable<string> GetAllFiles(string folderName)
        {
            if (string.IsNullOrWhiteSpace(folderName))
                return Enumerable.Empty<string>();

            try
            {
                var folderPath = Path.Combine(_environment.WebRootPath, folderName);

                if (!Directory.Exists(folderPath))
                    return Enumerable.Empty<string>();

                var files = Directory.GetFiles(folderPath)
                                     .Select(Path.GetFileName);

                return files!;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while reading files from the folder.", ex);
            }
        }

        public async Task<string> SaveAttachmentAsync
            (IFormFile attachment, string folderName, CancellationToken cancellationToken)
        {
            if (attachment == null || attachment.Length == 0)
                throw new Exception("Attachment is required and must not be empty.");

            var uploadsPath = Path.Combine(_environment.WebRootPath, folderName);
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(attachment.FileName);
            var filePath = Path.Combine(uploadsPath, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await attachment.CopyToAsync(stream, cancellationToken);
                }

                if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
                    throw new Exception("File upload failed. Attachment was not saved properly.");

                return fileName;
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while uploading the attachment.", ex);
            }
        }
    }
}