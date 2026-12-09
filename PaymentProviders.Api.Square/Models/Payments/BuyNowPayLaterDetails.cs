using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about a Buy Now Pay Later payment type.</summary>
public class BuyNowPayLaterDetails
{
    /// <summary>The brand used for the Buy Now Pay Later payment. The brand can be <c>AFTERPAY</c>, <c>CLEARPAY</c> or <c>UNKNOWN</c>.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Details about an Afterpay payment. These details are only populated if the <c>brand</c> is <c>AFTERPAY</c>.</summary>
    [JsonProperty("afterpay_details")]
    public AfterpayDetails? AfterpayDetails { get; set; }

    /// <summary>Details about a Clearpay payment. These details are only populated if the <c>brand</c> is <c>CLEARPAY</c>.</summary>
    [JsonProperty("clearpay_details")]
    public ClearpayDetails? ClearpayDetails { get; set; }

    /// <summary>Information about errors encountered during the payment.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
