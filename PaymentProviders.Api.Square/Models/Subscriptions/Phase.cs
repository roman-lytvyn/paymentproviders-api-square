using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a phase, which can override subscription phases as defined by plan_id</summary>
public class Phase
{
    /// <summary>id of subscription phase</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>index of phase in total subscription plan</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>id of order to be used in billing</summary>
    [JsonProperty("order_template_id")]
    public string? OrderTemplateId { get; set; }

    /// <summary>the uid from the plan's phase in catalog</summary>
    [JsonProperty("plan_phase_uid")]
    public string? PlanPhaseUid { get; set; }
}
