using APILibrary.Domain.Context;
using Microsoft.EntityFrameworkCore;

namespace APILibrary.Configuration
{
    public static class DatabaseConfig
    {
        public static IServiceCollection AddDatabaseConfig(this IServiceCollection service, IConfiguration configuration)
        {
            var connectionString = configuration["SQLServerConnection:SQLServerConnectionString"];

            if (string.IsNullOrEmpty(connectionString))
                throw new ArgumentNullException("Não foi possível fazer a conexão com o banco de dados SQL Server");

            service.AddDbContext<SQLContext>(options => options.UseSqlServer(connectionString));

            return service;
        }
    }
}
