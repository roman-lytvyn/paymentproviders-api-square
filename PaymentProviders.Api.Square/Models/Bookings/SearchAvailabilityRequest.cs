using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchAvailabilityRequest
{
    /// <summary>Query conditions used to filter buyer-accessible booking availabilities.</summary>
    [JsonProperty("query")]
    public SearchAvailabilityQuery? Query { get; set; }
}
