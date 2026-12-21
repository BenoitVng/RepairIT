namespace RepairIT.Shared.Dtos;

// Chiffres globaux sur toutes les ventes
public class StatistiquesVentes
{
    public int NombreVentes { get; set; }
    public decimal ChiffreAffaires { get; set; }
    public decimal MontantMoyen { get; set; }
    public decimal MontantMin { get; set; }
    public decimal MontantMax { get; set; }
}
