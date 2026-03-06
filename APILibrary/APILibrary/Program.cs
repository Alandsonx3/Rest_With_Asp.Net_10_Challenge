using APILibrary.Configuration;
using APILibrary.Domain.Repositories;
using APILibrary.Domain.Repositories.ImplementationRepository;
using APILibrary.Services;
using APILibrary.Services.ImplementationService;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddDatabaseConfig(builder.Configuration);
builder.Services.AddEvolveConfig(builder.Configuration, builder.Environment);


builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
