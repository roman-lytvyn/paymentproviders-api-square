using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The parameters of a <c>Timecard</c> search query, which includes filter and sort options.</summary>
public class TimecardQuery
{
    /// <summary>Query filter options.</summary>
    [JsonProperty("filter")]
    public TimecardFilter? Filter { get; set; }

    /// <summary>Sort order details.</summary>
    [JsonProperty("sort")]
    public TimecardSort? Sort { get; set; }
}
