using Microsoft.EntityFrameworkCore;
using WebFileServer.Modules.FileModule.Models;

namespace WebFileServer.Repositories.Contexts
{
    public class DbContextMariaDb : DbContext
    {
        private readonly IConfiguration _configuration;

        public DbContextMariaDb(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration["Repositories:DbContextMariaDb:ConnectionString"];

                var serverVersion = new MySqlServerVersion(new Version(8, 0, 29));

                // Configurar o provedor do MySQL
                optionsBuilder.UseMySql(connectionString, serverVersion)
                    //.LogTo(Console.WriteLine, LogLevel.Information) // Log para depuração
                    //.EnableSensitiveDataLogging() // Log de dados sensíveis (apenas para desenvolvimento)
                    .EnableDetailedErrors(); // Erros detalhados (apenas para desenvolvimento)
            }
        }

        public DbSet<FileDb> FileDb { get; set; }
    }
}
