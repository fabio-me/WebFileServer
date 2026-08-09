namespace WebFileServer.Modules.FileModule.DTOs
{
    public class GetFileDto
    {
        public string? Name { get; set; }
        public byte[]? Data { get; set; }
        public string? Extension { get; set; }
        public string? ContentType { get; set; }
    }
}
