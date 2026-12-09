using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateDeviceCodeRequest
{
    /// <summary>A unique string that identifies this CreateDeviceCode request. Keys can be any valid string but must be unique for every CreateDeviceCode request. See Idempotency keys for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The device code to create.</summary>
    [JsonProperty("device_code")]
    public DeviceCode? DeviceCode { get; set; }
}
