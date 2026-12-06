using Microsoft.EntityFrameworkCore;
using RepairIT.UserService.Configuration;
using RepairIT.UserService.Data;
using RepairIT.UserService.Services;

var builder = WebApplication.CreateBuilder(args);
// Contrôleurs de l'API et Swagger pour tester les routes
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Options lues dans la section Database de appsettings.json
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection(DatabaseOptions.Section));
// Base PostgreSQL des utilisateurs, séparée de celle du catalogue
builder.Services.AddDbContext<UserDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("UserDb")));
// Injection de dépendances : un service par requête HTTP
builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();
builder.Services.AddScoped<UserDbInitializer>();

var app = builder.Build();
// Au démarrage on applique les migrations et on ajoute les données de démo
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<UserDbInitializer>().Initialiser();
}
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
