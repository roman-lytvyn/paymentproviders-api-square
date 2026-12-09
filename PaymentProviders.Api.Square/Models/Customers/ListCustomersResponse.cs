using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the <c>ListCustomers</c> endpoint. Either <c>errors</c> or <c>customers</c> is present in a given response (never both).</summary>
public class ListCustomersResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The customer profiles associated with the Square account or an empty object (<c>{}</c>) if none are found. Only customer profiles with public information (<c>given_name</c>, <c>family_name</c>, <c>company_name</c>, <c>email_address</c>, or <c>phone_number</c>) are included in the response.</summary>
    [JsonProperty("customers")]
    public List<Customer>? Customers { get; set; }

    /// <summary>A pagination cursor to retrieve the next set of results for the original query. A cursor is only present if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The total count of customers associated with the Square account. Only customer profiles with public information (<c>given_name</c>, <c>family_name</c>, <c>company_name</c>, <c>email_address</c>, or <c>phone_number</c>) are counted. This field is present only if <c>count</c> is set to <c>true</c> in the request.</summary>
    [JsonProperty("count")]
    public long? Count { get; set; }
}
