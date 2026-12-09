using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a bank account. For more information about linking a bank account to a Square account, see Bank Accounts API.</summary>
public class BankAccount
{
    /// <summary>The unique, Square-issued identifier for the bank account.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The last few digits of the account number.</summary>
    [JsonProperty("account_number_suffix")]
    public string? AccountNumberSuffix { get; set; }

    /// <summary>The ISO 3166 Alpha-2 country code where the bank account is based. See Country for possible values</summary>
    /// <seealso cref="Country"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The 3-character ISO 4217 currency code indicating the operating currency of the bank account. For example, the currency code for US dollars is <c>USD</c>. See Currency for possible values</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The financial purpose of the associated bank account. See BankAccountType for possible values</summary>
    /// <seealso cref="BankAccountType"/>
    [JsonProperty("account_type")]
    public string? AccountType { get; set; }

    /// <summary>Name of the account holder. This name must match the name on the targeted bank account record.</summary>
    [JsonProperty("holder_name")]
    public string? HolderName { get; set; }

    /// <summary>Primary identifier for the bank. For more information, see Bank Accounts API.</summary>
    [JsonProperty("primary_bank_identification_number")]
    public string? PrimaryBankIdentificationNumber { get; set; }

    /// <summary>Secondary identifier for the bank. For more information, see Bank Accounts API.</summary>
    [JsonProperty("secondary_bank_identification_number")]
    public string? SecondaryBankIdentificationNumber { get; set; }

    /// <summary>Reference identifier that will be displayed to UK bank account owners when collecting direct debit authorization. Only required for UK bank accounts.</summary>
    [JsonProperty("debit_mandate_reference_id")]
    public string? DebitMandateReferenceId { get; set; }

    /// <summary>Client-provided identifier for linking the banking account to an entity in a third-party system (for example, a bank account number or a user identifier).</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The location to which the bank account belongs.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Read-only. The current verification status of this BankAccount object. See BankAccountStatus for possible values</summary>
    /// <seealso cref="BankAccountStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Indicates whether it is possible for Square to send money to this bank account.</summary>
    [JsonProperty("creditable")]
    public bool? Creditable { get; set; }

    /// <summary>Indicates whether it is possible for Square to take money from this bank account.</summary>
    [JsonProperty("debitable")]
    public bool? Debitable { get; set; }

    /// <summary>A Square-assigned, unique identifier for the bank account based on the account information. The account fingerprint can be used to compare account entries and determine if the they represent the same real-world bank account.</summary>
    [JsonProperty("fingerprint")]
    public string? Fingerprint { get; set; }

    /// <summary>The current version of the <c>BankAccount</c>.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>Read only. Name of actual financial institution. For example "Bank of America".</summary>
    [JsonProperty("bank_name")]
    public string? BankName { get; set; }

    /// <summary>The ID of the customer who owns the bank account</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }
}
