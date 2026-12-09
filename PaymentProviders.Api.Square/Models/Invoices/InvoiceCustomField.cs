using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An additional seller-defined and customer-facing field to include on the invoice. For more information, see Custom fields. Adding custom fields to an invoice requires an Invoices Plus subscription.</summary>
public class InvoiceCustomField
{
    /// <summary>The label or title of the custom field. This field is required for a custom field.</summary>
    [JsonProperty("label")]
    public string? Label { get; set; }

    /// <summary>The text of the custom field. If omitted, only the label is rendered.</summary>
    [JsonProperty("value")]
    public string? Value { get; set; }

    /// <summary>The location of the custom field on the invoice. This field is required for a custom field. See InvoiceCustomFieldPlacement for possible values</summary>
    /// <seealso cref="InvoiceCustomFieldPlacement"/>
    [JsonProperty("placement")]
    public string? Placement { get; set; }
}
