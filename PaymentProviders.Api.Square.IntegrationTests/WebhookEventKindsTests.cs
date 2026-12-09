using System.Reflection;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Webhooks;

namespace PaymentProviders.Api.Square.IntegrationTests;

/// <summary>
/// One real delivery for every event type Square offers: the test event of a subscription is sent for each type to the
/// test address, and the delivery is checked for its signature and for being read into the typed event. Skipped when no
/// inbox is configured, see <see cref="WebhookInbox"/>.
/// </summary>
public class WebhookEventKindsTests : TestsBase
{
	private static readonly TimeSpan Delivery = TimeSpan.FromMinutes(5);

	/// <summary>The typed property of an event's data for each key its object can hold.</summary>
	private static readonly (string Key, Func<SquareEventData, object?> Property)[] Typed =
	{
		("payment", data => data.Payment),
		("refund", data => data.Refund),
		("customer", data => data.Customer),
		("invoice", data => data.Invoice),
		("subscription", data => data.Subscription),
		("payout", data => data.Payout),
		("card", data => data.Card),
		("gift_card", data => data.GiftCard),
	};

	public static IEnumerable<string> All { get; } = typeof(SquareEventType)
		.GetFields(BindingFlags.Public | BindingFlags.Static)
		.Where(field => field.IsLiteral)
		.Select(field => (string)field.GetRawConstantValue()!)
		.OrderBy(type => type, StringComparer.Ordinal)
		.ToList();

	private WebhookInbox? _inbox;
	private string? _subscription;
	private string? _signatureKey;
	private readonly HashSet<string> _sent = new();
	private readonly Dictionary<string, string> _refused = new();

	[OneTimeSetUp]
	public async Task SendEveryEvent()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		var webhooks = Client.WebhookSubscriptions;
		_inbox = await WebhookInbox.ConnectAsync("square");

		foreach (var left in Json(await webhooks.ListAsync()).SelectTokens("subscriptions[*]").ToList())
			if (WebhookInbox.IsAbandoned((string?)left["notification_url"], "square"))
				await webhooks.DeleteAsync((string)left["id"]!);

		var created = Json(await webhooks.CreateAsync(Body<CreateWebhookSubscriptionRequest>(new
		{
			idempotency_key = Key(),
			subscription = new { name = Unique("integration-tests"), notification_url = _inbox.Url, event_types = All.ToArray() }
		})));
		_subscription = (string)created.SelectToken("subscription.id")!;
		_signatureKey = (string)created.SelectToken("subscription.signature_key")!;

		foreach (var type in All)
		{
			var response = await webhooks.TestAsync(_subscription, Body<TestWebhookSubscriptionRequest>(new { event_type = type }));
			if (response.IsSuccess)
				_sent.Add(type);
			else
				_refused[type] = Describe(response);
		}
	}

	[OneTimeTearDown]
	public async Task Close()
	{
		if (_subscription != null)
			await Client.WebhookSubscriptions.DeleteAsync(_subscription);
		if (_inbox != null)
			await _inbox.DisposeAsync();
	}

	[TestCaseSource(nameof(All))]
	public async Task EventType_IsDeliveredSignedAndTyped(string type)
	{
		Assert.That(_refused.TryGetValue(type, out var refusal), Is.False, refusal);
		Assert.That(_sent, Does.Contain(type));

		var delivery = await _inbox!.WaitForAsync(candidate => (string?)JObject.Parse(candidate.Text)["type"] == type, Delivery, type);

		var verifier = new SquareWebhookVerifier(_signatureKey!, _inbox.Url);
		var signature = delivery.Header("x-square-hmacsha256-signature");
		Assert.That(verifier.Verify(signature, delivery.Text), Is.True, "The signature was not accepted.");

		var parsed = SquareWebhookVerifier.Parse(delivery.Text);
		Assert.That(parsed.Type, Is.EqualTo(type));
		Assert.That(parsed.EventId, Is.Not.Null);
		Assert.That(parsed.MerchantId, Is.Not.Null);
		Assert.That(parsed.Data, Is.Not.Null, "The event holds no data.");
		Assert.That(parsed.Data!.Type, Is.Not.Null);

		// Events about a deleted entity, and some others, carry only the type and ID of the entity.
		var node = JObject.Parse(delivery.Text).SelectToken("data.object") as JObject;
		if (node == null)
		{
			Assert.That(parsed.Data.Id, Is.Not.Null, "The event names no entity.");
			Assert.That(parsed.Data.Object, Is.Null);
			TestContext.Out.WriteLine($"{type}: data.type={parsed.Data.Type}, no object");
			return;
		}

		Assert.That(parsed.Data.Object, Is.Not.Null);
		foreach (var (key, property) in Typed)
			if (node[key] is JObject)
				Assert.That(property(parsed.Data), Is.Not.Null, $"The {key} of {type} was not read into its typed property.");
		TestContext.Out.WriteLine($"{type}: data.type={parsed.Data.Type}, keys={string.Join(",", node.Properties().Select(p => p.Name))}");
	}
}
