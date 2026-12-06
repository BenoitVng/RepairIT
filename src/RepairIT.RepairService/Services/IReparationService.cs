using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

// Interface utilisée par le contrôleur, simulée avec Moq dans les tests
public interface IReparationService
{
    Task<List<Reparation>> ListerAsync(bool archivees);
    Task<Reparation?> TrouverParIdAsync(int id);
    Task<Reparation?> EnregistrerAsync(ReparationRequest request);
    Task<Reparation?> CloturerAsync(int id, ClotureRequest request);
    Task<Reparation?> ArchiverAsync(int id);
}
