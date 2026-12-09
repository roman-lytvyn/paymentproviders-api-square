using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the tax IDs for an invoice recipient. The country of the seller account determines whether the corresponding <c>tax_ids</c> field is available for the customer. For more information, see Invoice recipient tax IDs.</summary>
public class InvoiceRecipientTaxIds
{
    /// <summary>The EU VAT identification number for the invoice recipient. For example, <c>IE3426675K</c>.</summary>
    [JsonProperty("eu_vat")]
    public string? EuVat { get; set; }
}
