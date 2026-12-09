namespace PaymentProviders.Api.Square;

/// <summary>Connection settings of a <see cref="SquareApiClient"/>.</summary>
public class SquareApiSettings
{
	/// <summary>Personal or OAuth access token.</summary>
	public string AccessToken { get; set; } = null!;

	public SquareEnvironment Environment { get; set; } = SquareEnvironment.Sandbox;

	/// <summary>Version of the Square API, sent as <c>Square-Version</c>.</summary>
	public string ApiVersion { get; set; } = "2026-11-18";

	/// <summary>How long to wait for an answer. When not set, the <see cref="System.Net.Http.HttpClient"/> default of 100 seconds applies.</summary>
	public TimeSpan? Timeout { get; set; }
}
