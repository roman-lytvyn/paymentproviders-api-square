using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>CreateInvoice</c> request.</summary>
public class CreateInvoiceRequest
{
    /// <summary>The invoice to create.</summary>
    [JsonProperty("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>A unique string that identifies the <c>CreateInvoice</c> request. If you do not provide <c>idempotency_key</c> (or provide an empty string as the value), the endpoint treats each request as independent. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
