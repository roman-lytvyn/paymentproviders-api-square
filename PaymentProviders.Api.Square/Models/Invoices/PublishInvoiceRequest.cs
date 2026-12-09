using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>PublishInvoice</c> request.</summary>
public class PublishInvoiceRequest
{
    /// <summary>The version of the invoice to publish. This must match the current version of the invoice; otherwise, the request is rejected.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>A unique string that identifies the <c>PublishInvoice</c> request. If you do not provide <c>idempotency_key</c> (or provide an empty string as the value), the endpoint treats each request as independent. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
