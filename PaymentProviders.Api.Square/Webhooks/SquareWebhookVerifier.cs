using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Webhooks;

/// <summary>
/// Checks that a webhook comes from Square: <c>x-square-hmacsha256-signature</c> is the Base64 HMAC-SHA256 of the
/// notification URL followed by the raw body, keyed with the signature key of the webhook subscription.
/// </summary>
public class SquareWebhookVerifier
{
	private readonly byte[] _key;
	private readonly string _notificationUrl;

	/// <param name="signatureKey">The signature key of the webhook subscription.</param>
	/// <param name="notificationUrl">The notification URL exactly as defined for the webhook subscription.</param>
	public SquareWebhookVerifier(string signatureKey, string notificationUrl)
	{
		if (string.IsNullOrWhiteSpace(signatureKey))
			throw new ArgumentException("Signature key is required.", nameof(signatureKey));
		if (string.IsNullOrWhiteSpace(notificationUrl))
			throw new ArgumentException("Notification URL is required.", nameof(notificationUrl));

		_key = Encoding.UTF8.GetBytes(signatureKey);
		_notificationUrl = notificationUrl;
	}

	/// <param name="signature">Value of the <c>x-square-hmacsha256-signature</c> header.</param>
	/// <param name="body">The request body exactly as received.</param>
	public bool Verify(string? signature, string? body)
	{
		if (string.IsNullOrEmpty(signature) || string.IsNullOrEmpty(body))
			return false;

		using var hmac = new HMACSHA256(_key);
		var expected = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(_notificationUrl + body)));
		return FixedTimeEquals(signature!, expected);
	}

	/// <summary>Reads the event of a verified webhook.</summary>
	public static SquareEvent Parse(string body) =>
		JsonConvert.DeserializeObject<SquareEvent>(body, SquareTransport.JsonSettings)
		?? throw new ArgumentException("The body holds no event.", nameof(body));

	private static bool FixedTimeEquals(string left, string right)
	{
		if (left.Length != right.Length)
			return false;

		var difference = 0;
		for (var i = 0; i < left.Length; i++)
			difference |= left[i] ^ right[i];
		return difference == 0;
	}
}
