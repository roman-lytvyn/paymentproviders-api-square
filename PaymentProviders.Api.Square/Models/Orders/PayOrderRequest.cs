using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in requests to the PayOrder endpoint.</summary>
public class PayOrderRequest
{
    /// <summary>A value you specify that uniquely identifies this request among requests you have sent. If you are unsure whether a particular payment request was completed successfully, you can reattempt it with the same idempotency key without worrying about duplicate payments. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The version of the order being paid. If not supplied, the latest version will be paid.</summary>
    [JsonProperty("order_version")]
    public long? OrderVersion { get; set; }

    /// <summary>The IDs of the payments to collect. The payment total must match the order total.</summary>
    [JsonProperty("payment_ids")]
    public List<string>? PaymentIds { get; set; }
}
