using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
// État de l'ordinateur, envoyé en texte dans le JSON
public enum EtatOrdinateur
{
    Neuf,
    Reconditionne,
    Occasion
}
