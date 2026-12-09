using Newtonsoft.Json;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.Webhooks;

/// <summary>Data associated with an event.</summary>
[JsonConverter(typeof(SquareEventDataConverter))]
public class SquareEventData
{
	/// <summary>Name of the affected object's type.</summary>
	[JsonProperty("type")]
	public string? Type { get; internal set; }

	/// <summary>ID of the affected object.</summary>
	[JsonProperty("id")]
	public string? Id { get; internal set; }

	/// <summary>The affected object as received.</summary>
	[JsonProperty("object")]
	public Dictionary<string, dynamic>? Object { get; internal set; }

	/// <summary>Set for <c>payment.*</c> events.</summary>
	[JsonIgnore]
	public Payment? Payment { get; internal set; }

	/// <summary>Set for <c>refund.*</c> events.</summary>
	[JsonIgnore]
	public PaymentRefund? Refund { get; internal set; }

	/// <summary>Set for <c>customer.*</c> events.</summary>
	[JsonIgnore]
	public Customer? Customer { get; internal set; }

	/// <summary>Set for <c>invoice.*</c> events.</summary>
	[JsonIgnore]
	public Invoice? Invoice { get; internal set; }

	/// <summary>Set for <c>subscription.*</c> events.</summary>
	[JsonIgnore]
	public Subscription? Subscription { get; internal set; }

	/// <summary>Set for <c>payout.*</c> events.</summary>
	[JsonIgnore]
	public Payout? Payout { get; internal set; }

	/// <summary>Set for <c>card.*</c> events.</summary>
	[JsonIgnore]
	public Card? Card { get; internal set; }

	/// <summary>Set for <c>gift_card.*</c> events.</summary>
	[JsonIgnore]
	public GiftCard? GiftCard { get; internal set; }
}
