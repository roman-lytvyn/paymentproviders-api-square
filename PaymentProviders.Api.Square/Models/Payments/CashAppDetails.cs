using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about <c>WALLET</c> type payments with the <c>brand</c> of <c>CASH_APP</c>.</summary>
public class CashAppDetails
{
    /// <summary>The name of the Cash App account holder.</summary>
    [JsonProperty("buyer_full_name")]
    public string? BuyerFullName { get; set; }

    /// <summary>The country of the Cash App account holder, in ISO 3166-1-alpha-2 format. For possible values, see Country.</summary>
    [JsonProperty("buyer_country_code")]
    public string? BuyerCountryCode { get; set; }

    /// <summary>$Cashtag of the Cash App account holder.</summary>
    [JsonProperty("buyer_cashtag")]
    public string? BuyerCashtag { get; set; }
}
