using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Details for Felica payments.</summary>
public class FelicaDetails
{
    /// <summary>The terminal id for a Felica payment.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    /// <summary>The masked card number for a Felica payment.</summary>
    [JsonProperty("felica_masked_card_number")]
    public string? FelicaMaskedCardNumber { get; set; }

    /// <summary>The Felica sub-brand of the payment. See FelicaBrand for possible values</summary>
    /// <seealso cref="FelicaDetailsFelicaBrand"/>
    [JsonProperty("felica_brand")]
    public string? FelicaBrand { get; set; }
}
