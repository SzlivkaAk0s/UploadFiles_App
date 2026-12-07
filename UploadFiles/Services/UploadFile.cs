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

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _fileStoreContext.Files.FindAsync(id);
                if (file is null)
                {
                    return new { Message = "Sikertelen lekérés." };
                }
                return file;
            }
            catch (Exception e)
            {
                return new { Message = e.Message };
            }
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
                        Id = Guid.NewGuid(),
                        FileData = _streamContext.ToArray(),
                        FileName = formFile.FileName,
                        ContenType = formFile.ContentType,
                        RegTime = DateTime.Now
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
