using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the CreateCard endpoint. Note: if there are errors processing the request, the card field will not be present.</summary>
public class CreateCardResponse
{
    /// <summary>Errors resulting from the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The card created by the request.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }
}
