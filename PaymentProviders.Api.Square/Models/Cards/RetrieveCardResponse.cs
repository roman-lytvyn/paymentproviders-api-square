using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the RetrieveCard endpoint. Note: if there are errors processing the request, the card field will not be present.</summary>
public class RetrieveCardResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved card.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }
}
