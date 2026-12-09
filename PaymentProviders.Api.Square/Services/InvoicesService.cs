using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class InvoicesService
{
    private readonly SquareTransport _transport;

    internal InvoicesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListInvoices. Returns a list of invoices for a given location. The response is paginated. If truncated, the response includes a <c>cursor</c> that you use in a subsequent request to retrieve the next set of invoices.</summary>
    public Task<SquareResponse<ListInvoicesResponse>> ListAsync(string locationId, InvoicesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.List(SquareQuery.From(options?.ToQuery()).Add("location_id", locationId).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateInvoice. Creates a draft invoice for an order created using the Orders API. A draft invoice remains in your account and no action is taken. You must publish the invoice before Square can process it (send it to the customer's email address or charge the customer’s card on file).</summary>
    public Task<SquareResponse<CreateInvoiceResponse>> CreateAsync(CreateInvoiceRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchInvoices. Searches for invoices from a location specified in the filter. You can optionally specify customers in the filter for whom to retrieve invoices. In the current implementation, you can only specify one location and optionally one customer. The response is paginated. If truncated, the response includes a <c>cursor</c> that you use in a subsequent request to retrieve the next set of invoices.</summary>
    public Task<SquareResponse<SearchInvoicesResponse>> SearchAsync(SearchInvoicesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Search(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetInvoice. Retrieves an invoice by invoice ID.</summary>
    public Task<SquareResponse<GetInvoiceResponse>> GetAsync(string invoiceId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Get(invoiceId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateInvoice. Updates an invoice. This endpoint supports sparse updates, so you only need to specify the fields you want to change along with the required <c>version</c> field. Some restrictions apply to updating invoices. For example, you cannot change the <c>order_id</c> or <c>location_id</c> field.</summary>
    public Task<SquareResponse<UpdateInvoiceResponse>> UpdateAsync(string invoiceId, UpdateInvoiceRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Update(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteInvoice. Deletes the specified invoice. When an invoice is deleted, the associated order status changes to CANCELED. You can only delete a draft invoice (you cannot delete a published invoice, including one that is scheduled for processing).</summary>
    public Task<SquareResponse<DeleteInvoiceResponse>> DeleteAsync(string invoiceId, InvoicesDeleteOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Delete(invoiceId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteInvoiceAttachment. Removes an attachment from an invoice and permanently deletes the file. Attachments can be removed only from invoices in the <c>DRAFT</c>, <c>SCHEDULED</c>, <c>UNPAID</c>, or <c>PARTIALLY_PAID</c> state.</summary>
    public Task<SquareResponse<DeleteInvoiceAttachmentResponse>> DeleteAttachmentAsync(string invoiceId, string attachmentId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.DeleteAttachment(invoiceId, attachmentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelInvoice. Cancels an invoice. The seller cannot collect payments for the canceled invoice. You cannot cancel an invoice in the <c>DRAFT</c> state or in a terminal state: <c>PAID</c>, <c>REFUNDED</c>, <c>CANCELED</c>, or <c>FAILED</c>.</summary>
    public Task<SquareResponse<CancelInvoiceResponse>> CancelAsync(string invoiceId, CancelInvoiceRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Cancel(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>PublishInvoice. Publishes the specified draft invoice. After an invoice is published, Square follows up based on the invoice configuration. For example, Square sends the invoice to the customer's email address, charges the customer's card on file, or does nothing. Square also makes the invoice available on a Square-hosted invoice page. The invoice <c>status</c> also changes from <c>DRAFT</c> to a status based on the invoice configuration. For example, the status changes to <c>UNPAID</c> if Square emails the invoice or <c>PARTIALLY_PAID</c> if Square charges a card on file for a portion of the invoice amount. In addition to the required <c>ORDERS_WRITE</c> and <c>INVOICES_WRITE</c> permissions, <c>CUSTOMERS_READ</c> and <c>PAYMENTS_WRITE</c> are required when publishing invoices configured for card-on-file payments.</summary>
    public Task<SquareResponse<PublishInvoiceResponse>> PublishAsync(string invoiceId, PublishInvoiceRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InvoicesApi.Publish(invoiceId, request, _transport.Headers(requestOptions), cancellationToken));
}
