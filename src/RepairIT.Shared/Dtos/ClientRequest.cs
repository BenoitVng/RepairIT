using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

// Données envoyées pour ajouter ou modifier un client
public class ClientRequest
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(50)]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Le téléphone n'est pas valide.")]
    [StringLength(20)]
    public string Telephone { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse postale est obligatoire.")]
    [StringLength(250)]
    public string AdressePostale { get; set; } = string.Empty;
}
