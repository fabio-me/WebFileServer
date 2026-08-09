using Microsoft.AspNetCore.Mvc;
using WebFileServer.Modules.FileModule.DTOs;
using WebFileServer.Modules.FileModule.Interfaces;

namespace WebFileServer.Controllers
{
    public class ApiController : Controller
    {
        public readonly IConfiguration _configuration;
        public readonly IFileService _fileService;

        public ApiController(IConfiguration configuration, IFileService fileService)
        {
            _configuration = configuration;
            _fileService = fileService;
        }

        [HttpPost]
        public async Task<IActionResult> Upload(
            IFormFile file,
            string project_name,
            string group,
            string api_key_server)
        {
            //return Ok("abc");

            // adicionar white liste com os ips aultorizados

            if (file == null || file.Length == 0)
                return BadRequest("Arquivo inválido");

            // HTTP ERROR 401
            if (api_key_server != _configuration["api-key-server"])
                return Unauthorized();

            //string key = "f9093a0557c7a280e278916a27f04f37";
            //string group = "test";
            FileSaveResultDto fileSaveResult = await _fileService.Upload(file, project_name, group);

            if (!fileSaveResult.Success)
                return BadRequest(fileSaveResult.Message);

            return Json(fileSaveResult);
        }

        public async Task<IActionResult> Get(
            string projectName,
            string group,
            string fileName,
            int q = 0,
            float r = 125)
        {
            GetFileDto? file = null;

            if (q > 0 && q < 100)
            {
                GetFileDto? fileCompressed = await _fileService.GetCompressedImg(projectName, fileName, q, r);

                if (fileCompressed == null)
                {
                    GetFileDto? fileOriginal = await _fileService.Get(projectName, group, fileName);

                    FileSaveResultDto fileSaveResult = await _fileService
                        .UploadCompressedImg(fileOriginal, projectName, q, r);

                    file = await _fileService.GetCompressedImg(projectName, fileName, q, r);
                }
                else
                {
                    file = fileCompressed;
                }
            }
            else
            {
                file = await _fileService.Get(
                    projectName,
                    group,
                    fileName);
            }



            if (file == null || file.Data == null)
                return NotFound();

            Response.Headers["Content-Disposition"] =
                $"inline; filename=\"{file.Name}{file.Extension}\"";

            return File(
                file.Data,
                file.ContentType ?? "application/octet-stream");
        }

    }
}
