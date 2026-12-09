using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains a <c>GiftCardActivity</c> that was created. The response might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class CreateGiftCardActivityResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The gift card activity that was created.</summary>
    [JsonProperty("gift_card_activity")]
    public GiftCardActivity? GiftCardActivity { get; set; }
}
