using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>ACH-specific details about <c>BANK_ACCOUNT</c> type payments with the <c>transfer_type</c> of <c>ACH</c>.</summary>
public class ACHDetails
{
    /// <summary>The routing number for the bank account.</summary>
    [JsonProperty("routing_number")]
    public string? RoutingNumber { get; set; }

    /// <summary>The last few digits of the bank account number.</summary>
    [JsonProperty("account_number_suffix")]
    public string? AccountNumberSuffix { get; set; }

    /// <summary>The type of the bank account performing the transfer. The account type can be <c>CHECKING</c>, <c>SAVINGS</c>, or <c>UNKNOWN</c>.</summary>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }
}
