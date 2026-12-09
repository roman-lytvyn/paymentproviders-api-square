using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response object returned by <c>GetBankAccount</c>.</summary>
public class GetBankAccountResponse
{
    /// <summary>The requested <c>BankAccount</c> object.</summary>
    [JsonProperty("bank_account")]
    public BankAccount? BankAccount { get; set; }

    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
