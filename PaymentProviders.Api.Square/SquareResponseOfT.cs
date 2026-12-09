namespace PaymentProviders.Api.Square;

/// <summary>The outcome of a Square call that answers with a body.</summary>
public class SquareResponse<T> : SquareResponse
{
	/// <summary>The parsed body of a successful call; empty when Square answered without one.</summary>
	public T? Value { get; set; }
}
