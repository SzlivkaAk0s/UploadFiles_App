using UploadFiles.Models;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Services
{
    public class UploadFile : IUploadFile
    {
        private readonly FileStoreContext _fileStoreContext;
        private readonly MemoryStream _streamContext;

        public UploadFile(FileStoreContext fileStoreContext, MemoryStream streamContext)
        {
            _fileStoreContext = fileStoreContext;
            _streamContext = streamContext;
        }

        public Task<object> DownloadAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                if (formFile != null || formFile.Length != 0)
                {
                    await formFile.CopyToAsync(_streamContext);

                    var file = new UploadFiles.Models.File
                    {
                        FileData = _streamContext.ToArray(),
                        FileName = formFile.FileName,
                        ContenType = formFile.ContentType
                    };

                    await _fileStoreContext.AddAsync(file);
                    await _fileStoreContext.SaveChangesAsync();

                    return new { Message = "Sikeres feltöltés" };
                }

                return new { Message = "Sikertelen feltöltés" };
            }
            catch (Exception e)
            {
                return new { Message = e.Message };
            }
        }
    }
}
