using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

// Interface utilisée par le contrôleur, simulée avec Moq dans les tests
public interface IClientService
{
    Task<List<Client>> ListerAsync();
    Task<Client?> TrouverParIdAsync(int id);
    Task<Client> AjouterAsync(ClientRequest request);
    Task<Client?> ModifierAsync(int id, ClientRequest request);
    Task<string> ExporterCsvAsync();
}
