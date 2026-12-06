using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TypeReparation
{
    Diagnostic,
    ReinstallationWindows,
    NettoyageComplet,
    ChangementEcran,
    ChangementSsd,
    ChangementRam,
    ChangementBatterie,
    SuppressionVirus,
    RecuperationDonnees
}
