using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkDeleteBookingCustomAttributes response, which contains a map of responses that each corresponds to an individual delete request.</summary>
public class BulkDeleteBookingCustomAttributesResponse
{
    /// <summary>A map of responses that correspond to individual delete requests. Each response has the same ID as the corresponding request and contains <c>booking_id</c> and <c>errors</c> field.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BookingCustomAttributeDeleteResponse>? Values { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
