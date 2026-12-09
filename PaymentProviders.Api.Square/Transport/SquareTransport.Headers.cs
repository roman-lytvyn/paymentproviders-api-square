using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.Transport;

internal sealed partial class SquareTransport
{
	public IDictionary<string, string> Headers(SquareRequestOptions? requestOptions)
	{
		var headers = new Dictionary<string, string> { ["Square-Version"] = requestOptions?.ApiVersion ?? _settings.ApiVersion };
		if (requestOptions?.Authorization != null)
			headers["Authorization"] = requestOptions.Authorization;
		return headers;
	}

	private static SquareError ParseError(string? body, HttpStatusCode status)
	{
		if (ReadObject(body)?["errors"] is JArray errors)
		{
			try
			{
				return new SquareError { Errors = errors.ToObject<List<ErrorDetail>>(JsonSerializer.Create(JsonSettings))! };
			}
			catch (JsonException)
			{
				// Errors of another shape are reported as text.
			}
		}

		return Unreadable(string.IsNullOrWhiteSpace(body) ? status.ToString() : body!);
	}

	private static SquareError Unreadable(string message) =>
		new() { Errors = new List<ErrorDetail> { new() { Detail = message } } };
}
