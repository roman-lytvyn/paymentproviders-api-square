using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Webhooks;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class WebhooksTests : TestsBase
{
	private static async Task<(string Id, string SignatureKey)> SubscribeAsync(string url)
	{
		var subscription = Json(await Client.WebhookSubscriptions.CreateAsync(Body<CreateWebhookSubscriptionRequest>(new
		{
			idempotency_key = Key(),
			subscription = new { name = Unique("integration-tests"), notification_url = url, event_types = new[] { SquareEventType.CustomerCreated } }
		})));
		return ((string)subscription.SelectToken("subscription.id")!, (string)subscription.SelectToken("subscription.signature_key")!);
	}

	[Test]
	public async Task Subscription_IsCreatedReadChangedRekeyedAndDeleted()
	{
		var webhooks = Client.WebhookSubscriptions;
		var (id, _) = await SubscribeAsync("https://example.com/square/events");
		try
		{
			Ok(await webhooks.ListEventTypesAsync());
			Ok(await webhooks.ListAsync());
			Ok(await webhooks.RetrieveAsync(id));
			Ok(await webhooks.UpdateAsync(id, Body<UpdateWebhookSubscriptionRequest>(new { subscription = new { enabled = false } })));
			Ok(await webhooks.UpdateSignatureKeyAsync(id, Body<UpdateWebhookSubscriptionSignatureKeyRequest>(new { idempotency_key = Key() })));
		}
		finally
		{
			Ok(await webhooks.DeleteAsync(id));
		}
	}

	/// <summary>Real sandbox deliveries; skipped when no inbox is configured, see <see cref="WebhookInbox"/>.</summary>
	[Test]
	public async Task Events_AreDeliveredSigned()
	{
		if (!WebhookInbox.IsConfigured)
			Assert.Ignore("Set WEBHOOK_INBOX_URL and WEBHOOK_INBOX_TOKEN to receive real deliveries.");

		var webhooks = Client.WebhookSubscriptions;
		await using var inbox = await WebhookInbox.ConnectAsync("square");

		var existing = Json(await webhooks.ListAsync()).SelectTokens("subscriptions[*]").ToList();
		foreach (var left in existing.Where(s => WebhookInbox.IsAbandoned((string?)s["notification_url"], "square")))
			await webhooks.DeleteAsync((string)left["id"]!);

		var (id, signatureKey) = await SubscribeAsync(inbox.Url);
		try
		{
			var verifier = new SquareWebhookVerifier(signatureKey, inbox.Url);
			void AssertSigned(WebhookDelivery delivery)
			{
				var signature = delivery.Header("x-square-hmacsha256-signature");
				Assert.That(verifier.Verify(signature, delivery.Text), Is.True, "The signature of a real delivery was not accepted.");
				Assert.That(verifier.Verify(signature, delivery.Text + " "), Is.False);
			}

			Ok(await webhooks.TestAsync(id, Body<TestWebhookSubscriptionRequest>(new { event_type = SquareEventType.CustomerCreated })));
			var test = await inbox.WaitForAsync(_ => true, TimeSpan.FromMinutes(3), "the test event");
			AssertSigned(test);

			var customer = await Sandbox.CreateCustomerAsync();
			var real = await inbox.WaitForAsync(candidate => candidate.Text.Contains(customer), TimeSpan.FromMinutes(3), "customer.created");
			AssertSigned(real);
			var parsed = SquareWebhookVerifier.Parse(real.Text);
			Assert.That(parsed.Type, Is.EqualTo(SquareEventType.CustomerCreated));
		}
		finally
		{
			Ok(await webhooks.DeleteAsync(id));
		}
	}
}
