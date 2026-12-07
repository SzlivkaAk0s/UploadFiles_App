using UploadFiles.Models;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Services
{
    public class UploadFile : IUploadFile
    {
        private readonly FileStoreContext _fileStoreContext;

        public UploadFile(FileStoreContext fileStoreContext)
        {
            _fileStoreContext = fileStoreContext;
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<object> UploadAsync(IFormFile formFile)
        {
            throw new NotImplementedException();
        }
    }
}
