using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreatePaymentLinkResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The created payment link.</summary>
    [JsonProperty("payment_link")]
    public PaymentLink? PaymentLink { get; set; }

    /// <summary>The list of related objects.</summary>
    [JsonProperty("related_resources")]
    public PaymentLinkRelatedResources? RelatedResources { get; set; }
}
