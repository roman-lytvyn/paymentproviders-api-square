using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateMerchantSettingsResponse
{
    /// <summary>Any errors that occurred when updating the merchant settings.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated merchant settings.</summary>
    [JsonProperty("merchant_settings")]
    public CheckoutMerchantSettings? MerchantSettings { get; set; }
}
