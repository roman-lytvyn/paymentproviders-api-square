using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents filter and sort criteria for the <c>query</c> field in a SearchScheduledShifts request.</summary>
public class ScheduledShiftQuery
{
    /// <summary>Filtering options for the query.</summary>
    [JsonProperty("filter")]
    public ScheduledShiftFilter? Filter { get; set; }

    /// <summary>Sorting options for the query.</summary>
    [JsonProperty("sort")]
    public ScheduledShiftSort? Sort { get; set; }
}
