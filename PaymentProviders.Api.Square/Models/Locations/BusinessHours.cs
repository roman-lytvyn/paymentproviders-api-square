using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The hours of operation for a location.</summary>
public class BusinessHours
{
    /// <summary>The list of time periods during which the business is open. There can be at most 10 periods per day.</summary>
    [JsonProperty("periods")]
    public List<BusinessHoursPeriod>? Periods { get; set; }
}
