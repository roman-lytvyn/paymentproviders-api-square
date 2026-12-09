using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>UpdateInvoice</c> request.</summary>
public class UpdateInvoiceRequest
{
    /// <summary>The invoice fields to add, change, or clear. Fields can be cleared using null values or the <c>remove</c> field (for individual payment requests or reminders). The current invoice <c>version</c> is also required. For more information, including requirements, limitations, and more examples, see Update an Invoice.</summary>
    [JsonProperty("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>A unique string that identifies the <c>UpdateInvoice</c> request. If you do not provide <c>idempotency_key</c> (or provide an empty string as the value), the endpoint treats each request as independent. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The list of fields to clear. Although this field is currently supported, we recommend using null values or the <c>remove</c> field when possible. For examples, see Update an Invoice.</summary>
    [JsonProperty("fields_to_clear")]
    public List<string>? FieldsToClear { get; set; }
}
