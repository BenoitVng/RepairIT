namespace RepairIT.Shared.Dtos;

// Ordinateur du classement des meilleures ventes
public class TopProduit
{
    public int OrdinateurId { get; set; }
    public int NombreVentes { get; set; }
    public decimal Montant { get; set; }
}
