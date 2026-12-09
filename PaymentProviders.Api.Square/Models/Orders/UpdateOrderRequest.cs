using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in requests to the UpdateOrder endpoint.</summary>
public class UpdateOrderRequest
{
    /// <summary>The sparse order containing only the fields to update and the version to which the update is being applied.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>The dot notation paths fields to clear. For example, <c>line_items[uid].note</c>. For more information, see Deleting fields.</summary>
    [JsonProperty("fields_to_clear")]
    public List<string>? FieldsToClear { get; set; }

    /// <summary>A value you specify that uniquely identifies this update request. If you are unsure whether a particular update was applied to an order successfully, you can reattempt it with the same idempotency key without worrying about creating duplicate updates to the order. The latest order version is returned. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
