using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Response object returned by ListBankAccounts.</summary>
public class ListBankAccountsResponse
{
    /// <summary>List of BankAccounts associated with this account.</summary>
    [JsonProperty("bank_accounts")]
    public List<BankAccount>? BankAccounts { get; set; }

    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>When a response is truncated, it includes a cursor that you can use in a subsequent request to fetch next set of bank accounts. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
