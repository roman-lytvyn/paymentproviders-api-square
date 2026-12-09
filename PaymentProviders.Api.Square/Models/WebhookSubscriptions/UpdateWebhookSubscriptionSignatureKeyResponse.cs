using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the UpdateWebhookSubscriptionSignatureKey endpoint. Note: If there are errors processing the request, the Subscription is not present.</summary>
public class UpdateWebhookSubscriptionSignatureKeyResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The new Square-generated signature key used to validate the origin of the webhook event.</summary>
    [JsonProperty("signature_key")]
    public string? SignatureKey { get; set; }
}
