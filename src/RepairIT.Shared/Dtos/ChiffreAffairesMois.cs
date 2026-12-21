namespace RepairIT.Shared.Dtos;

// Chiffre d'affaires d'un mois
public class ChiffreAffairesMois
{
    public int Annee { get; set; }
    public int Mois { get; set; }
    public int NombreVentes { get; set; }
    public decimal Montant { get; set; }
}
