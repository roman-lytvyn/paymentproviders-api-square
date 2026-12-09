using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the details of a tender with <c>type</c> <c>SQUARE_ACCOUNT</c>.</summary>
public class TenderSquareAccountDetails
{
    /// <summary>The Square Account payment's current state (such as <c>AUTHORIZED</c> or <c>CAPTURED</c>). See TenderSquareAccountDetailsStatus for possible values. See Status for possible values</summary>
    /// <seealso cref="TenderSquareAccountDetailsStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
