using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SignatureImage
{
    /// <summary>The mime/type of the image data. Use <c>image/png;base64</c> for png.</summary>
    [JsonProperty("image_type")]
    public string? ImageType { get; set; }

    /// <summary>The base64 representation of the image.</summary>
    [JsonProperty("data")]
    public string? Data { get; set; }
}
