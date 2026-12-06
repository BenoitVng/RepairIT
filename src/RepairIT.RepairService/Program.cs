using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Configuration;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Services;

var builder = WebApplication.CreateBuilder(args);
// Contrôleurs de l'API et Swagger pour tester les routes
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Options lues dans appsettings.json
builder.Services.Configure<ServiceInfoOptions>(builder.Configuration.GetSection(ServiceInfoOptions.Section));
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));
// Base PostgreSQL du service réparation, avec les clients et les réparations
builder.Services.AddDbContext<RepairDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("RepairDb")));
// Injection de dépendances : un service par requête HTTP
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IReparationService, ReparationService>();
builder.Services.AddScoped<RepairDbInitializer>();

var app = builder.Build();
// Au démarrage on applique les migrations et on ajoute les données de démo
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<RepairDbInitializer>().Initialiser();
}
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
