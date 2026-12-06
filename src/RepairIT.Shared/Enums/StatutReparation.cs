using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

// Étapes possibles d'une réparation, de la prise en charge à la livraison
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StatutReparation
{
    EnAttente,
    Diagnostic,
    EnCours,
    Termine,
    Livre,
    Annule
}
