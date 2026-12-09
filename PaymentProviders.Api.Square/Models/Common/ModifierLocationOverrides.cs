using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Location-specific overrides for specified properties of a <c>CatalogModifier</c> object.</summary>
public class ModifierLocationOverrides
{
    /// <summary>The ID of the <c>Location</c> object representing the location. This can include a deactivated location.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The overridden price at the specified location. If this is unspecified, the modifier price is not overridden. The modifier becomes free of charge at the specified location, when this <c>price_money</c> field is set to 0.</summary>
    [JsonProperty("price_money")]
    public Money? PriceMoney { get; set; }

    /// <summary>Indicates whether the modifier is sold out at the specified location or not. As an example, for cheese (modifier) burger (item), when the modifier is sold out, it is the cheese, but not the burger, that is sold out. The seller can manually set this sold out status. Attempts by an application to set this attribute are ignored.</summary>
    [JsonProperty("sold_out")]
    public bool? SoldOut { get; set; }
}
