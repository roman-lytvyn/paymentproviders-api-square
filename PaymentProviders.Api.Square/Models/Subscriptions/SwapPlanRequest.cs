using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a call to the SwapPlan endpoint.</summary>
public class SwapPlanRequest
{
    /// <summary>The ID of the new subscription plan variation. This field is required.</summary>
    [JsonProperty("new_plan_variation_id")]
    public string? NewPlanVariationId { get; set; }

    /// <summary>A list of PhaseInputs, to pass phase-specific information used in the swap.</summary>
    [JsonProperty("phases")]
    public List<PhaseInput>? Phases { get; set; }
}
