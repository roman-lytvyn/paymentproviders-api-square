using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to update a <c>Timecard</c> object.</summary>
public class UpdateTimecardRequest
{
    /// <summary>The updated <c>Timecard</c> object.</summary>
    [JsonProperty("timecard")]
    public Timecard? Timecard { get; set; }
}
