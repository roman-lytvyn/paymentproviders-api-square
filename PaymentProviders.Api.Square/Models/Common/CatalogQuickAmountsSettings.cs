using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A parent Catalog Object model represents a set of Quick Amounts and the settings control the amounts.</summary>
public class CatalogQuickAmountsSettings
{
    /// <summary>Represents the option seller currently uses on Quick Amounts. See CatalogQuickAmountsSettingsOption for possible values</summary>
    /// <seealso cref="CatalogQuickAmountsSettingsOption"/>
    [JsonProperty("option")]
    public string? Option { get; set; }

    /// <summary>Represents location's eligibility for auto amounts The boolean should be consistent with whether there are AUTO amounts in the <c>amounts</c>.</summary>
    [JsonProperty("eligible_for_auto_amounts")]
    public bool? EligibleForAutoAmounts { get; set; }

    /// <summary>Represents a set of Quick Amounts at this location.</summary>
    [JsonProperty("amounts")]
    public List<CatalogQuickAmount>? Amounts { get; set; }
}
