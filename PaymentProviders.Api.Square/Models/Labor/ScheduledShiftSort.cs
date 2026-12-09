using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines sort criteria for a SearchScheduledShifts request.</summary>
public class ScheduledShiftSort
{
    /// <summary>The field to sort on. The default value is <c>START_AT</c>. See ScheduledShiftSortField for possible values</summary>
    /// <seealso cref="ScheduledShiftSortField"/>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The order in which results are returned. The default value is <c>ASC</c>. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
