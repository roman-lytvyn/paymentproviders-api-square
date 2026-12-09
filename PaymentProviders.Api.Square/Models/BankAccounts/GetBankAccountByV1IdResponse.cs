using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response object returned by GetBankAccountByV1Id.</summary>
public class GetBankAccountByV1IdResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>BankAccount</c> object.</summary>
    [JsonProperty("bank_account")]
    public BankAccount? BankAccount { get; set; }
}
