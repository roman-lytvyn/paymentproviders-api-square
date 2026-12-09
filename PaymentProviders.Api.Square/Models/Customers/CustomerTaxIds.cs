using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the tax ID associated with a customer profile. The corresponding <c>tax_ids</c> field is available only for customers of sellers in EU countries or the United Kingdom. For more information, see Customer tax IDs.</summary>
public class CustomerTaxIds
{
    /// <summary>The EU VAT identification number for the customer. For example, <c>IE3426675K</c>. The ID can contain alphanumeric characters only.</summary>
    [JsonProperty("eu_vat")]
    public string? EuVat { get; set; }
}
