using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateOrderRequest
{
    /// <summary>The order to create. If this field is set, the only other top-level field that can be set is the <c>idempotency_key</c>.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>A value you specify that uniquely identifies this order among orders you have created. If you are unsure whether a particular order was created successfully, you can try it again with the same idempotency key without worrying about creating duplicate orders. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
