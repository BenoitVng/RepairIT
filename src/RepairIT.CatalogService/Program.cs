using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Configuration;
using RepairIT.CatalogService.Data;
using RepairIT.CatalogService.Services;

var builder = WebApplication.CreateBuilder(args);
// Contrôleurs de l'API et Swagger pour tester les routes
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Options lues dans la section Database de appsettings.json
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));
// Base PostgreSQL du catalogue, la chaîne de connexion est dans appsettings.json
builder.Services.AddDbContext<CatalogDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("CatalogDb")));
// Injection de dépendances : un service par requête HTTP
builder.Services.AddScoped<IOrdinateurService, OrdinateurService>();
builder.Services.AddScoped<CatalogDbInitializer>();

var app = builder.Build();
// Au démarrage on applique les migrations et on ajoute les données de démo
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<CatalogDbInitializer>().Initialiser();
}
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
