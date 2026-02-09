using Mastera.Application.Abstraction;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mastera.Infrastructure.Services
{
    internal class FileServices : IFileServices
    {
        public void DeleteFile(string folderName, string fileName)
        {
            throw new NotImplementedException();
        }

        public Task<string> SaveAttachmentAsync(IFormFile attachment, string folderName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
