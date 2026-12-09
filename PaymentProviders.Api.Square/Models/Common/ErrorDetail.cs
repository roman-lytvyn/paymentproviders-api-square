using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an error encountered during a request to the Connect API. See Handling errors for more information.</summary>
public class ErrorDetail
{
    /// <summary>The high-level category for the error. See ErrorCategory for possible values</summary>
    /// <seealso cref="ErrorCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }

    /// <summary>The specific code of the error. See ErrorCode for possible values</summary>
    /// <seealso cref="ErrorCode"/>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>A human-readable description of the error for debugging purposes.</summary>
    [JsonProperty("detail")]
    public string? Detail { get; set; }

    /// <summary>The name of the field provided in the original request (if any) that the error pertains to.</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }
}
