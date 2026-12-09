using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query used to search for buyer-accessible availabilities of bookings.</summary>
public class SearchAvailabilityQuery
{
    /// <summary>The query filter to search for buyer-accessible availabilities of existing bookings.</summary>
    [JsonProperty("filter")]
    public SearchAvailabilityFilter? Filter { get; set; }
}
