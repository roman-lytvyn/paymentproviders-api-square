using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the details of a tender with <c>type</c> <c>BANK_ACCOUNT</c>. See BankAccountPaymentDetails for more exposed details of a bank account payment.</summary>
public class TenderBankAccountDetails
{
    /// <summary>The bank account payment's current state. See TenderBankAccountPaymentDetailsStatus for possible values. See TenderBankAccountDetailsStatus for possible values</summary>
    /// <seealso cref="TenderBankAccountDetailsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
