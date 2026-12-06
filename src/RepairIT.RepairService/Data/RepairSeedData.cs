using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

// Clients et réparations de démonstration insérés au premier démarrage
public static class RepairSeedData
{
    public static List<Client> Clients()
    {
        return new List<Client>
        {
            CreerClient("Petit", "Julie", "0612345678", "julie.petit@mail.fr", "12 rue de la Paix, 75002 Paris"),
            CreerClient("Moreau", "Karim", "0623456789", "karim.moreau@mail.fr", "5 avenue Jean Jaurès, 69007 Lyon"),
            CreerClient("Laurent", "Sophie", "0634567890", "sophie.laurent@mail.fr", "8 boulevard Victor Hugo, 06000 Nice"),
            CreerClient("Garcia", "Nicolas", "0645678901", "nicolas.garcia@mail.fr", "21 rue Nationale, 59000 Lille")
        };
    }

    // Les identifiants d'ordinateur et d'utilisateur correspondent aux données de démo des autres services
    public static List<Reparation> Reparations(List<Client> clients)
    {
        var maintenant = DateTime.UtcNow;
        return new List<Reparation>
        {
            CreerReparation(clients[0].Id, 7, 2, TypeReparation.ChangementBatterie, "La batterie ne tient plus la charge", maintenant.AddDays(-2)),
            CreerReparation(clients[1].Id, 3, 3, TypeReparation.SuppressionVirus, "Fenêtres publicitaires au démarrage", maintenant.AddDays(-1)),
            CreerReparation(clients[2].Id, 1, 2, TypeReparation.Diagnostic, "L'ordinateur ne s'allume plus", maintenant)
        };
    }

    private static Client CreerClient(string nom, string prenom, string telephone, string email, string adresse)
    {
        return new Client
        {
            Nom = nom,
            Prenom = prenom,
            Telephone = telephone,
            Email = email,
            AdressePostale = adresse
        };
    }

    private static Reparation CreerReparation(int clientId, int ordinateurId, int utilisateurId, TypeReparation type, string description, DateTime dateDepot)
    {
        return new Reparation
        {
            ClientId = clientId,
            OrdinateurId = ordinateurId,
            UtilisateurId = utilisateurId,
            Type = type,
            Description = description,
            Statut = StatutReparation.EnAttente,
            DateDepot = dateDepot
        };
    }
}
