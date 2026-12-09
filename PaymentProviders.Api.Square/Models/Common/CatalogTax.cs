using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A tax applicable to an item.</summary>
public class CatalogTax
{
    /// <summary>The tax's name. This is a searchable attribute for use in applicable query filters, and its value length is of Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Whether the tax is calculated based on a payment's subtotal or total. See TaxCalculationPhase for possible values</summary>
    /// <seealso cref="TaxCalculationPhase"/>
    [JsonProperty("calculation_phase")]
    public string? CalculationPhase { get; set; }

    /// <summary>Whether the tax is <c>ADDITIVE</c> or <c>INCLUSIVE</c>. See TaxInclusionType for possible values</summary>
    /// <seealso cref="TaxInclusionType"/>
    [JsonProperty("inclusion_type")]
    public string? InclusionType { get; set; }

    /// <summary>The percentage of the tax in decimal form, using a <c>'.'</c> as the decimal separator and without a <c>'%'</c> sign. A value of <c>7.5</c> corresponds to 7.5%. For a location-specific tax rate, contact the tax authority of the location or a tax consultant.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>If <c>true</c>, the fee applies to custom amounts entered into the Square Point of Sale app that are not associated with a particular <c>CatalogItem</c>.</summary>
    [JsonProperty("applies_to_custom_amounts")]
    public bool? AppliesToCustomAmounts { get; set; }

    /// <summary>A Boolean flag to indicate whether the tax is displayed as enabled (<c>true</c>) in the Square Point of Sale app or not (<c>false</c>).</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>The ID of a <c>CatalogProductSet</c> object. If set, the tax is applicable to all products in the product set.</summary>
    [JsonProperty("applies_to_product_set_id")]
    public string? AppliesToProductSetId { get; set; }
}
