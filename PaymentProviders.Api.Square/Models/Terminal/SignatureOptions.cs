using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SignatureOptions
{
    /// <summary>The title text to display in the signature capture flow on the Terminal.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The body text to display in the signature capture flow on the Terminal.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }

    /// <summary>An image representation of the collected signature.</summary>
    [JsonProperty("signature")]
    public List<SignatureImage>? Signature { get; set; }
}
