using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response object returned by CreateBankAccount.</summary>
public class CreateBankAccountResponse
{
    /// <summary>The 'BankAccount' that was created.</summary>
    [JsonProperty("bank_account")]
    public BankAccount? BankAccount { get; set; }

    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
