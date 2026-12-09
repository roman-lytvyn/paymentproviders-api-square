using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square;

/// <summary>The errors Square returned.</summary>
public class SquareError
{
	public List<ErrorDetail> Errors { get; set; } = new();

	public override string ToString() =>
		string.Join("; ", Errors.Select(error => $"{error.Code} {error.Field} {error.Detail}".Trim()));
}
