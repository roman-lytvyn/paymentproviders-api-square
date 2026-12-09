using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A filter to select resources based on an exact field value. For any given value, the value can only be in one property. Depending on the field, either all properties can be set or only a subset will be available. Refer to the documentation of the field.</summary>
public class FilterValue
{
    /// <summary>A list of terms that must be present on the field of the resource.</summary>
    [JsonProperty("all")]
    public List<string>? All { get; set; }

    /// <summary>A list of terms where at least one of them must be present on the field of the resource.</summary>
    [JsonProperty("any")]
    public List<string>? Any { get; set; }

    /// <summary>A list of terms that must not be present on the field the resource</summary>
    [JsonProperty("none")]
    public List<string>? None { get; set; }
}
