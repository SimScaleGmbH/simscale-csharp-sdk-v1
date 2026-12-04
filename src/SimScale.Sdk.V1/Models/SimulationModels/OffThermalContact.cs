using System.Text.Json;
using System.Text.Json.Serialization;
using SimScale.Sdk.V1.Models;

namespace SimScale.Sdk.V1.Models.SimulationModels;

public class OffThermalContact : OneOf_MarcBondedContactConnectionThermalContact, OneOf_MarcTouchingContactConnectionThermalContact, OneOf_MarcBondedAndTouchingContactConnectionThermalContact
{
    /// <summary>Schema name: OffThermalContact</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "OFF";

}
