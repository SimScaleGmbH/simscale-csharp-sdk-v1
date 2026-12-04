using System.Text.Json;
using System.Text.Json.Serialization;
using SimScale.Sdk.V1.Models;

namespace SimScale.Sdk.V1.Models.SimulationModels;

public class UnconstrainedOptionalFunction : OneOf_CartesianComponentPartialVectorFunctionX, OneOf_CartesianComponentPartialVectorFunctionY, OneOf_CartesianComponentPartialVectorFunctionZ, OneOf_PartialVectorFunctionX, OneOf_PartialVectorFunctionY, OneOf_PartialVectorFunctionZ, OneOf_CylindricalComponentPartialVectorFunctionRadial, OneOf_CylindricalComponentPartialVectorFunctionTangential, OneOf_CylindricalComponentPartialVectorFunctionAxial
{
    /// <summary>Schema name: UnconstrainedOptionalFunction</summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = "UNCONSTRAINED";

}
