using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdatePaymentLinkResponse
{
    /// <summary>Any errors that occurred when updating the payment link.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated payment link.</summary>
    [JsonProperty("payment_link")]
    public PaymentLink? PaymentLink { get; set; }
}
