using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a BulkDeleteBookingCustomAttributes request.</summary>
public class BulkDeleteBookingCustomAttributesRequest
{
    /// <summary>A map containing 1 to 25 individual Delete requests. For each request, provide an arbitrary ID that is unique for this <c>BulkDeleteBookingCustomAttributes</c> request and the information needed to delete a custom attribute.</summary>
    [JsonProperty("values")]
    public Dictionary<string, BookingCustomAttributeDeleteRequest>? Values { get; set; }
}
