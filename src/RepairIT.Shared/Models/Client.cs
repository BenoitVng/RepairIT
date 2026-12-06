namespace RepairIT.Shared.Models;

// Client qui dépose un ordinateur en réparation
public class Client
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AdressePostale { get; set; } = string.Empty;
}
