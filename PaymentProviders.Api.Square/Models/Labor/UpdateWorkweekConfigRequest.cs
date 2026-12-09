using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to update a <c>WorkweekConfig</c> object.</summary>
public class UpdateWorkweekConfigRequest
{
    /// <summary>The updated <c>WorkweekConfig</c> object.</summary>
    [JsonProperty("workweek_config")]
    public WorkweekConfig? WorkweekConfig { get; set; }
}
