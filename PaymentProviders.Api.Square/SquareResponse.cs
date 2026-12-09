using System.Net;

namespace PaymentProviders.Api.Square;

/// <summary>The outcome of one Square call. API errors are returned here, not thrown.</summary>
public partial class SquareResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Square returned, when the call failed.</summary>
	public SquareError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
