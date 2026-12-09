using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class DisputesService
{
	/// <summary>Uploads a file to use as evidence in a dispute challenge. HEIC, HEIF, JPEG, PDF, PNG or TIFF.</summary>
	public Task<SquareResponse<CreateDisputeEvidenceFileResponse>> CreateEvidenceFileAsync(string disputeId, CreateDisputeEvidenceFileRequest request, SquareFile file, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		return _transport.UploadAsync<CreateDisputeEvidenceFileResponse>(HttpMethod.Post, $"v2/disputes/{Uri.EscapeDataString(disputeId)}/evidence-files", request, file, requestOptions, cancellationToken);
	}
}
