using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrievePaymentLinkResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The payment link that is retrieved.</summary>
    [JsonProperty("payment_link")]
    public PaymentLink? PaymentLink { get; set; }
}
