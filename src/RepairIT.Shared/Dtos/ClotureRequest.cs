using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

// Montant facturé au client au moment de la clôture
public class ClotureRequest
{
    [Range(0, 100000, ErrorMessage = "Le montant doit être positif.")]
    public decimal Montant { get; set; }
}
