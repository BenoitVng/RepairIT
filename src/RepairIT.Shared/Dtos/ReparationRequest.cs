using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

// Données envoyées pour enregistrer une réparation, la date et le statut sont fixés par le service
public class ReparationRequest
{
    public TypeReparation Type { get; set; }

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'ordinateur est obligatoire.")]
    public int OrdinateurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'utilisateur est obligatoire.")]
    public int UtilisateurId { get; set; }
}
