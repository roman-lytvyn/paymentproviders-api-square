using System.Security.Cryptography;
using System.Text;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Webhooks;

namespace PaymentProviders.Api.Square.UnitTests;

public class WebhookTests
{
	private const string Key = "test-signature-key";
	private const string Url = "https://example.com/square/events";
	private const string Body = """{"merchant_id":"m_1","type":"payment.updated","event_id":"evt_1","data":{"type":"payment","id":"pay_1","object":{}}}""";

	private readonly SquareWebhookVerifier _verifier = new(Key, Url);

	private static string Sign(string url, string body)
	{
		using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Key));
		return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(url + body)));
	}

	[Test]
	public void AcceptsAGenuineWebhook() => Assert.That(_verifier.Verify(Sign(Url, Body), Body), Is.True);

	[Test]
	public void RejectsAChangedBody() =>
		Assert.That(_verifier.Verify(Sign(Url, Body), Body.Replace("pay_1", "pay_2")), Is.False);

	[Test]
	public void RejectsASignatureForAnotherAddress() =>
		Assert.That(_verifier.Verify(Sign("https://example.com/other", Body), Body), Is.False);

	[TestCase(null)]
	[TestCase("")]
	[TestCase("AAAA")]
	public void RejectsAMissingSignature(string? signature) => Assert.That(_verifier.Verify(signature, Body), Is.False);

	[Test]
	public void ReadsTheEvent()
	{
		var notification = SquareWebhookVerifier.Parse(Body);

		Assert.That(notification.Type, Is.EqualTo(SquareEventType.PaymentUpdated));
		Assert.That(notification.Data!.Id, Is.EqualTo("pay_1"));
	}

	[Test]
	public void ReadsThePaymentOfAnEvent()
	{
		var evt = SquareWebhookVerifier.Parse("""{"type":"payment.updated","data":{"type":"payment","id":"pay_1","object":{"payment":{"id":"pay_1","status":"COMPLETED"}}}}""");

		Assert.That(evt.Data!.Payment!.Id, Is.EqualTo("pay_1"));
		Assert.That(evt.Data.Payment.Status, Is.EqualTo(PaymentStatus.Completed));
		Assert.That(evt.Data.Refund, Is.Null);
	}
}
