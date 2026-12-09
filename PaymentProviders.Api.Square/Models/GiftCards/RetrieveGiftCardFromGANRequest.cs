using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to retrieve gift cards by their GANs.</summary>
public class RetrieveGiftCardFromGANRequest
{
    /// <summary>The gift card account number (GAN) of the gift card to retrieve. The maximum length of a GAN is 255 digits to account for third-party GANs that have been imported. Square-issued gift cards have 16-digit GANs.</summary>
    [JsonProperty("gan")]
    public string? Gan { get; set; }
}
