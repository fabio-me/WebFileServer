using WebFileServer.Modules.FileModule.DTOs;

namespace WebFileServer.Modules.FileModule.Interfaces
{
    public interface IFileService
    {
        Task<FileSaveResultDto> Upload(IFormFile file, string key, string group);
        Task<GetFileDto?> Get(string projectName, string group, string fileName);


        // new
        Task<FileSaveResultDto> UploadCompressedImg(
        GetFileDto file,
        string projectName,
        int quality = 80,
        float scaleReductionLevel = 125);

        Task<GetFileDto?> GetCompressedImg(
            string projectName,
            string fileName,
            int quality = 80,
            float scaleReductionLevel = 125);
    }
}
