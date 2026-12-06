using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.UserService.Services;

// Interface utilisée par le contrôleur, simulée avec Moq dans les tests
public interface IUtilisateurService
{
    Task<List<Utilisateur>> ListerAsync();
    Task<Utilisateur?> TrouverParIdAsync(int id);
    Task<Utilisateur?> CreerAsync(UtilisateurRequest request);
}
