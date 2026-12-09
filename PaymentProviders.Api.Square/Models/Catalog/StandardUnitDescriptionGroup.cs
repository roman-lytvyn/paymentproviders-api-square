using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Group of standard measurement units.</summary>
public class StandardUnitDescriptionGroup
{
    /// <summary>List of standard (non-custom) measurement units in this description group.</summary>
    [JsonProperty("standard_unit_descriptions")]
    public List<StandardUnitDescription>? StandardUnitDescriptions { get; set; }

    /// <summary>IETF language tag.</summary>
    [JsonProperty("language_code")]
    public string? LanguageCode { get; set; }
}
