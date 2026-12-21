using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;

var builder = WebApplication.CreateBuilder(args);
// Contrôleurs de l'API et Swagger pour tester les routes
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Options lues dans appsettings.json
builder.Services.Configure<ServiceInfoOptions>(builder.Configuration.GetSection(ServiceInfoOptions.Section));
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));
builder.Services.Configure<TableauDeBordOptions>(builder.Configuration.GetSection(TableauDeBordOptions.Section));
// Base PostgreSQL du service des ventes
builder.Services.AddDbContext<SalesDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("SalesDb")));
// Injection de dépendances : un service par requête HTTP
builder.Services.AddScoped<IVenteService, VenteService>();
builder.Services.AddScoped<IStatistiqueService, StatistiqueService>();
builder.Services.AddScoped<SalesDbInitializer>();

var app = builder.Build();
// Au démarrage on applique les migrations et on ajoute les données de démo
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<SalesDbInitializer>().Initialiser();
}
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
