namespace WebFileServer.Modules.FileModule.DTOs
{
    public class FileDbDeleteResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }

        public FileDbDeleteResultDto Ok()
        {
            return new FileDbDeleteResultDto
            {
                Success = true,
                Message = "FILE_DELETE_SUCCESS"
            };
        }

        public FileDbDeleteResultDto Fail(string message)
        {
            return new FileDbDeleteResultDto
            {
                Success = false,
                Message = message
            };
        }
    }
}
