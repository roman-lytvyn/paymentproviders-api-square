using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a DeleteCustomerCustomAttribute response. Either an empty object <c>{}</c> (for a successful deletion) or <c>errors</c> is present in the response.</summary>
public class DeleteCustomerCustomAttributeResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
