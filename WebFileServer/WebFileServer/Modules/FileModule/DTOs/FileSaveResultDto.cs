namespace WebFileServer.Modules.FileModule.DTOs
{
    public class FileSaveResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? FileName { get; set; }

        public FileSaveResultDto Ok(string fileName)
        {
            return new FileSaveResultDto
            {
                Success = true,
                FileName = fileName,
                Message = "OPERATION_COMPLETED_SUCCESSFULLY"
            };
        }

        public FileSaveResultDto Fail(string message)
        {
            return new FileSaveResultDto
            {
                Success = false,
                Message = message,
            };
        }
    }
}
