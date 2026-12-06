using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.RepairService.Tests.Outils;

// Méthodes communes aux tests : base en mémoire et requêtes prêtes à l'emploi
public static class ContexteDeTest
{
    // Chaque test a sa propre base en mémoire grâce au nom unique
    public static RepairDbContext CreerContexte()
    {
        var options = new DbContextOptionsBuilder<RepairDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new RepairDbContext(options);
    }

    public static ClientRequest CreerClientRequest(string nom = "Durand", string email = "paul.durand@mail.fr")
    {
        return new ClientRequest
        {
            Nom = nom,
            Prenom = "Paul",
            Telephone = "0656789012",
            Email = email,
            AdressePostale = "3 place Bellecour, 69002 Lyon"
        };
    }

    public static ReparationRequest CreerReparationRequest(int clientId)
    {
        return new ReparationRequest
        {
            Type = TypeReparation.ChangementSsd,
            Description = "Disque trop lent",
            ClientId = clientId,
            OrdinateurId = 5,
            UtilisateurId = 2
        };
    }
}
