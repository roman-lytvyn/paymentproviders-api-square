using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateTerminalActionRequest
{
    /// <summary>A unique string that identifies this <c>CreateAction</c> request. Keys can be any valid string but must be unique for every <c>CreateAction</c> request. See Idempotency keys for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The Action to create.</summary>
    [JsonProperty("action")]
    public TerminalAction? Action { get; set; }
}
