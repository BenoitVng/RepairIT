using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

// Interface utilisée par le contrôleur, simulée avec Moq dans les tests
public interface IVenteService
{
    Task<List<Vente>> ListerAsync();
    Task<Vente?> TrouverParIdAsync(int id);
    Task<Vente> EnregistrerAsync(VenteRequest request);
}
