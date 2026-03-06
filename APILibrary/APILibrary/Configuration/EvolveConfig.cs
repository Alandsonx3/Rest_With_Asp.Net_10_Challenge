using EvolveDb;
using Microsoft.Data.SqlClient;

namespace APILibrary.Configuration
{
    public static class EvolveConfig
    {
        public static IServiceCollection AddEvolveConfig(this IServiceCollection service, IConfiguration configuration, IWebHostEnvironment environment)
        {
            if(environment.IsDevelopment())
            {
                var connectionString = configuration["SQLServerConnection:SQLServerConnectionString"];
                if(string.IsNullOrEmpty(connectionString)) throw new ArgumentException("Evolve connection string isn't configured.");

                try
                {
                    using var evolveConnection = new SqlConnection(connectionString);
                    var evolve = new Evolve(evolveConnection, msg => Console.WriteLine(msg))
                    {
                        Locations = new List<string> { "db/migrations", "db/dataset" },
                        IsEraseDisabled = true
                    };
                    evolve.Migrate();
                }
                catch (Exception ex)
                {
                    throw new ArgumentException("Um erro ocorreu ao fazer a versão do banco de dados, mensagem: " + ex);
                }
            }
            return service;
        } 
    }
}
