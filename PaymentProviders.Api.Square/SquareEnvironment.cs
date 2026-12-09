namespace PaymentProviders.Api.Square;

/// <summary>Square environment an access token belongs to.</summary>
public enum SquareEnvironment
{
	/// <summary>Test data, <c>connect.squareupsandbox.com</c>.</summary>
	Sandbox,

	/// <summary>Real payments, <c>connect.squareup.com</c>.</summary>
	Production
}
