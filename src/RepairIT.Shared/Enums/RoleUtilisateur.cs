using System.Text.Json.Serialization;

namespace RepairIT.Shared.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
// Les deux rôles prévus par le sujet
public enum RoleUtilisateur
{
    Gestionnaire,
    Administrateur
}
