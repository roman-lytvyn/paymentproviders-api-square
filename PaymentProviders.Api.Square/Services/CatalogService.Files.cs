using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CatalogService
{
	/// <summary>Uploads an image file to be represented by a catalog image object. JPEG, PJPEG, PNG or GIF of at most 15MB.</summary>
	public Task<SquareResponse<CreateCatalogImageResponse>> CreateImageAsync(CreateCatalogImageRequest request, SquareFile file, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		return _transport.UploadAsync<CreateCatalogImageResponse>(HttpMethod.Post, "v2/catalog/images", request, file, requestOptions, cancellationToken);
	}

	/// <summary>Uploads a new image file to replace the existing one of a catalog image. JPEG, PJPEG, PNG or GIF of at most 15MB.</summary>
	public Task<SquareResponse<UpdateCatalogImageResponse>> UpdateImageAsync(string imageId, UpdateCatalogImageRequest request, SquareFile file, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		return _transport.UploadAsync<UpdateCatalogImageResponse>(HttpMethod.Put, $"v2/catalog/images/{Uri.EscapeDataString(imageId)}", request, file, requestOptions, cancellationToken);
	}
}
