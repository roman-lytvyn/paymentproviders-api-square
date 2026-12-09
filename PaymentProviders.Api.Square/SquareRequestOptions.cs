namespace PaymentProviders.Api.Square;

/// <summary>Headers of a single call.</summary>
public class SquareRequestOptions
{
	/// <summary>
	/// <c>Authorization</c> sent instead of the access token of the client. <c>OAuth.RevokeTokenAsync</c> takes
	/// <c>Client APPLICATION_SECRET</c>; calls made for a seller take <c>Bearer ACCESS_TOKEN</c> of that seller.
	/// </summary>
	public string? Authorization { get; set; }

	/// <summary><c>Square-Version</c> sent instead of the one of the client.</summary>
	public string? ApiVersion { get; set; }
}
