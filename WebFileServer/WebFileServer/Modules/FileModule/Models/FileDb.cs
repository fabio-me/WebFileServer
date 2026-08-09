namespace WebFileServer.Modules.FileModule.Models
{
    public class FileDb
    {
        public long Id { get; set; }
        public string? ProjectName { get; set; }
        public string? Group { get; set; }

        public string? Name { get; set; }
        public long Size { get; set; }
        public DateTime? CreatedAt { get; set; }

        // add data de craicao

        // CreatedAt 

        /* vai se feita mais duas cópias e lugares diferente 
         sever como checkBox no painel admin futuro
         */
        public bool HasBackup { get; set; }
    }
}
