using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class InvoicesService
{
	/// <summary>Uploads a file and attaches it to an invoice. GIF, JPEG, PNG, TIFF, BMP or PDF.</summary>
	public Task<SquareResponse<CreateInvoiceAttachmentResponse>> CreateAttachmentAsync(string invoiceId, CreateInvoiceAttachmentRequest request, SquareFile file, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));
		if (file == null)
			throw new ArgumentNullException(nameof(file));

		return _transport.UploadAsync<CreateInvoiceAttachmentResponse>(HttpMethod.Post, $"v2/invoices/{Uri.EscapeDataString(invoiceId)}/attachments", request, file, requestOptions, cancellationToken);
	}
}
