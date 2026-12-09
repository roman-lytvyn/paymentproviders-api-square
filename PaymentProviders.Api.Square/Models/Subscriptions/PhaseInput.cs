using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the arguments used to construct a new phase.</summary>
public class PhaseInput
{
    /// <summary>index of phase in total subscription plan</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>id of order to be used in billing</summary>
    [JsonProperty("order_template_id")]
    public string? OrderTemplateId { get; set; }
}
