using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to update a <c>BreakType</c>.</summary>
public class UpdateBreakTypeRequest
{
    /// <summary>The updated <c>BreakType</c>.</summary>
    [JsonProperty("break_type")]
    public BreakType? BreakType { get; set; }
}
