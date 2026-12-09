using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveMerchantSettingsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The merchant settings.</summary>
    [JsonProperty("merchant_settings")]
    public CheckoutMerchantSettings? MerchantSettings { get; set; }
}
