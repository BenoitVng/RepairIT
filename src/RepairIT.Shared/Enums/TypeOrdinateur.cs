using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
// Type de machine, envoyé en texte dans le JSON
public enum TypeOrdinateur
{
    Portable,
    Fixe,
    AllInOne,
    Serveur
}
