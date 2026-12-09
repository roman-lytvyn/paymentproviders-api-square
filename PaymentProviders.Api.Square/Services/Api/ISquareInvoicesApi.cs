using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareInvoicesApi
{
    [Get("/v2/invoices")]
    Task<ApiResponse<ListInvoicesResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoices")]
    Task<ApiResponse<CreateInvoiceResponse>> Create([Body] CreateInvoiceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoices/search")]
    Task<ApiResponse<SearchInvoicesResponse>> Search([Body] SearchInvoicesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/invoices/{invoiceId}")]
    Task<ApiResponse<GetInvoiceResponse>> Get(string invoiceId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/invoices/{invoiceId}")]
    Task<ApiResponse<UpdateInvoiceResponse>> Update(string invoiceId, [Body] UpdateInvoiceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoices/{invoiceId}")]
    Task<ApiResponse<DeleteInvoiceResponse>> Delete(string invoiceId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/invoices/{invoiceId}/attachments/{attachmentId}")]
    Task<ApiResponse<DeleteInvoiceAttachmentResponse>> DeleteAttachment(string invoiceId, string attachmentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoices/{invoiceId}/cancel")]
    Task<ApiResponse<CancelInvoiceResponse>> Cancel(string invoiceId, [Body] CancelInvoiceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/invoices/{invoiceId}/publish")]
    Task<ApiResponse<PublishInvoiceResponse>> Publish(string invoiceId, [Body] PublishInvoiceRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
