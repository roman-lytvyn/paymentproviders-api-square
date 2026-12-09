using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeletePaymentLinkResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The ID of the link that is deleted.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the order that is canceled. When a payment link is deleted, Square updates the the <c>state</c> (of the order that the checkout link created) to CANCELED.</summary>
    [JsonProperty("cancelled_order_id")]
    public string? CancelledOrderId { get; set; }
}
