using System.Net.Http.Headers;

namespace PaymentProviders.Api.Square.Transport;

internal sealed partial class SquareTransport
{
	/// <summary>Sends a file together with the JSON that describes it.</summary>
	public Task<SquareResponse<T>> UploadAsync<T>(HttpMethod method, string path, object request, SquareFile file,
		SquareRequestOptions? requestOptions, CancellationToken cancellationToken)
	{
		var part = new StreamContent(file.Content);
		part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType ?? MediaType(file.FileName));
		var form = new MultipartFormDataContent
		{
			{ Json(request), "request" },
			{ part, "image_file", file.FileName }
		};

		var message = new HttpRequestMessage(method, path) { Content = form };
		return SendRequestAsync<T>("default", message, requestOptions, cancellationToken);
	}

	private static string MediaType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
	{
		".jpg" or ".jpeg" => "image/jpeg",
		".png" => "image/png",
		".gif" => "image/gif",
		".bmp" => "image/bmp",
		".tif" or ".tiff" => "image/tiff",
		".heic" => "image/heic",
		".heif" => "image/heif",
		".pdf" => "application/pdf",
		_ => "application/octet-stream"
	};
}
