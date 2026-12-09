using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about BANK_ACCOUNT type payments.</summary>
public class BankAccountPaymentDetails
{
    /// <summary>The name of the bank associated with the bank account.</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The type of the bank transfer. The type can be <c>ACH</c> or <c>UNKNOWN</c>.</summary>
    [JsonProperty("transfer_type")]
    public string? TransferType { get; set; }

    /// <summary>The ownership type of the bank account performing the transfer. The type can be <c>INDIVIDUAL</c>, <c>COMPANY</c>, or <c>ACCOUNT_TYPE_UNKNOWN</c>.</summary>
    [JsonProperty("account_ownership_type")]
    public string? AccountOwnershipType { get; set; }

    /// <summary>Uniquely identifies the bank account for this seller and can be used to determine if payments are from the same bank account.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    /// <summary>The two-letter ISO code representing the country the bank account is located in.</summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The statement description as sent to the bank.</summary>
    [JsonProperty("statement_description")]
    public string? StatementDescription { get; set; }

    /// <summary>ACH-specific information about the transfer. The information is only populated if the <c>transfer_type</c> is <c>ACH</c>.</summary>
    [JsonProperty("ach_details")]
    public ACHDetails? AchDetails { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
