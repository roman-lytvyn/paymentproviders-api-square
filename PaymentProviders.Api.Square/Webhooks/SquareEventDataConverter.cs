using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Webhooks;

/// <summary>
/// Reads the <c>data</c> part of a webhook event. The raw object is always kept in <see cref="SquareEventData.Object"/>, and
/// the entity found under its key (<c>payment</c>, <c>refund</c>, ...) is also put into the matching typed property.
/// An entity that does not fit the model leaves its property empty.
/// </summary>
internal sealed class SquareEventDataConverter : JsonConverter<SquareEventData>
{
	public override bool CanWrite => false;

	public override SquareEventData? ReadJson(JsonReader reader, Type objectType, SquareEventData? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var body = JObject.Load(reader);
		var result = new SquareEventData
		{
			Type = body.Value<string>("type"),
			Id = body.Value<string>("id"),
		};

		if (body["object"] is not JObject node)
			return result;

		result.Object = node.ToObject<Dictionary<string, dynamic>>();
		result.Payment = Read<Payment>(node, "payment");
		result.Refund = Read<PaymentRefund>(node, "refund");
		result.Customer = Read<Customer>(node, "customer");
		result.Invoice = Read<Invoice>(node, "invoice");
		result.Subscription = Read<Subscription>(node, "subscription");
		result.Payout = Read<Payout>(node, "payout");
		result.Card = Read<Card>(node, "card");
		result.GiftCard = Read<GiftCard>(node, "gift_card");
		return result;
	}

	private static T? Read<T>(JObject node, string key) where T : class
	{
		if (node[key] is not JObject entity)
			return null;

		try
		{
			return entity.ToObject<T>(JsonSerializer.Create(SquareTransport.JsonSettings));
		}
		catch (JsonException)
		{
			return null;
		}
	}

	public override void WriteJson(JsonWriter writer, SquareEventData? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
