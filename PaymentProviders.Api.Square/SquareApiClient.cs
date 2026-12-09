using System.Net.Http.Headers;
using PaymentProviders.Api.Core;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square;

/// <summary>
/// Entry point of the Square API. Each resource is a property with its operations; every call returns a
/// <see cref="SquareResponse{T}"/> and never throws for API errors. Create it once and share it.
/// </summary>
public sealed partial class SquareApiClient
{
	/// <summary>Creates the client.</summary>
	/// <param name="settings">Access token, environment and client options.</param>
	/// <param name="logger">Receives every request and response, including the access token.</param>
	/// <param name="innerHandler">Handler that performs the requests; a new <see cref="HttpClientHandler"/> when omitted.</param>
	public SquareApiClient(SquareApiSettings settings, IApiLogger? logger = null, HttpMessageHandler? innerHandler = null)
	{
		if (settings == null)
			throw new ArgumentNullException(nameof(settings));
		if (string.IsNullOrWhiteSpace(settings.AccessToken))
			throw new ArgumentException("AccessToken is required.", nameof(settings));

		var transportHandler = innerHandler ?? new HttpClientHandler();
		var handler = logger != null ? new HttpLoggingHandler(logger, transportHandler) : transportHandler;
		var httpClient = new HttpClient(handler)
		{
			BaseAddress = new Uri(settings.Environment == SquareEnvironment.Production
				? "https://connect.squareup.com"
				: "https://connect.squareupsandbox.com")
		};
		httpClient.DefaultRequestHeaders.UserAgent.Add(new System.Net.Http.Headers.ProductInfoHeaderValue("PaymentProviders.Api.Square", typeof(SquareApiClient).Assembly.GetName().Version?.ToString(3)));
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.AccessToken);
		if (settings.Timeout != null)
			httpClient.Timeout = settings.Timeout.Value;

		CreateServices(new SquareTransport(settings, _ => httpClient));
	}

	/// <summary>Creates a client for the sandbox, or for production when asked.</summary>
	public static SquareApiClient Create(string accessToken, SquareEnvironment environment = SquareEnvironment.Sandbox) =>
		new(new SquareApiSettings { AccessToken = accessToken, Environment = environment });
}
