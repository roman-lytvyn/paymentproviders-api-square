using System.Net;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public abstract class TestsBase
{
	private static SquareApiClient? _client;

	private static readonly JsonSerializerSettings Strict = new()
	{
		MissingMemberHandling = MissingMemberHandling.Error,
		MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
		DateParseHandling = DateParseHandling.None,
		NullValueHandling = NullValueHandling.Ignore
	};

	/// <summary>A sandbox client with the configured access token.</summary>
	protected internal static SquareApiClient Client
	{
		get
		{
			var token = SquareTestConfig.AccessToken;
			if (token == null)
				Assert.Ignore("Set SQUARE_ACCESS_TOKEN (or put it into key.txt) to a sandbox access token to run the integration tests.");
			return _client ??= new SquareApiClient(new SquareApiSettings { AccessToken = token!, Environment = SquareEnvironment.Sandbox },
				innerHandler: new EndpointRecorder());
		}
	}

	/// <summary>
	/// A request written the way Square's JSON has it. A name the request type does not know fails the test.
	/// </summary>
	protected internal static T Body<T>(object json) =>
		JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(json), Strict)!;

	protected internal static T Ok<T>(T response) where T : SquareResponse
	{
		Assert.That(response.IsSuccess, Is.True, Describe(response));
		return response;
	}

	/// <summary>The value at a JSON path of a successful answer, such as <c>customer.id</c>.</summary>
	protected internal static string Get<T>(SquareResponse<T> response, string path)
	{
		var value = (string?)Json(response).SelectToken(path);
		Assert.That(value, Is.Not.Null, $"The answer holds no {path}.");
		return value!;
	}

	protected internal static JObject Json<T>(SquareResponse<T> response) => JObject.FromObject(Ok(response).Value!);

	/// <summary>Fails the test unless Square refused the call with this status.</summary>
	protected internal static void Refused(SquareResponse response, params HttpStatusCode[] statuses)
	{
		Assert.That(statuses, Does.Contain(response.StatusCode), Describe(response));
		Assert.That(response.Error, Is.Not.Null);
	}

	/// <summary>A value no other run has used.</summary>
	protected internal static string Unique(string prefix) => $"{prefix}-{Guid.NewGuid().ToString("N")[..12]}";

	/// <summary>An idempotency key.</summary>
	protected internal static string Key() => Guid.NewGuid().ToString();

	protected internal static string Email() => $"jane.doe+{Guid.NewGuid():N}@example.com";

	protected internal static object Usd(long cents) => new { amount = cents, currency = Currency.Usd };

	protected internal static SquareFile Png() => new(new MemoryStream(Convert.FromBase64String(
		"iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==")), "pixel.png", "image/png");

	/// <summary>
	/// What Square said about a call, for failure messages. Addresses of the webhook inbox and email addresses are
	/// removed, because the messages end up in the job log.
	/// </summary>
	protected internal static string Describe(SquareResponse response)
	{
		if (response.Error == null)
			return $"{(int)response.StatusCode} (no error)";
		return Regex.Replace($"{(int)response.StatusCode} {response.Error}", @"https?://\S+|[^\s@]+@[^\s@]+", "***");
	}

	/// <summary>The call succeeds when the thing it names exists, and is refused as unknown when it does not.</summary>
	protected internal static void Found(SquareResponse response, bool exists)
	{
		if (Describe(response).Contains("not onboarded"))
			return;
		if (exists)
			Ok(response);
		else
			Refused(response, HttpStatusCode.NotFound, HttpStatusCode.BadRequest);
	}

	/// <summary>
	/// For calls whose outcome depends on what the sandbox account has or on timing: Square carried the request out or
	/// refused it for a reason of its own, and the report shows which.
	/// </summary>
	protected internal static void Answered(SquareResponse response)
	{
		TestContext.Out.WriteLine(Describe(response));
		if (!response.IsSuccess && !Describe(response).Contains("not onboarded"))
			Refused(response, HttpStatusCode.BadRequest, HttpStatusCode.Forbidden, HttpStatusCode.NotFound, HttpStatusCode.Conflict);
	}

	/// <summary>Waits for something Square does a moment after the call that causes it.</summary>
	protected internal static async Task Settled(Func<Task<bool>> done, string what)
	{
		for (var attempt = 0; attempt < 45; attempt++)
		{
			if (await done())
				return;
			await Task.Delay(TimeSpan.FromSeconds(2));
		}

		Assert.Fail($"Waited for {what} in vain.");
	}
}
