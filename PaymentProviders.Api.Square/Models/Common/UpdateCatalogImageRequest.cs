using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateCatalogImageRequest
{
    /// <summary>A unique string that identifies this UpdateCatalogImage request. Keys can be any valid string but must be unique for every UpdateCatalogImage request. See Idempotency keys for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
