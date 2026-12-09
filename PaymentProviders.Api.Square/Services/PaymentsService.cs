using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class PaymentsService
{
    private readonly SquareTransport _transport;

    internal PaymentsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListPayments. Retrieves a list of payments taken by the account making the request. Results are eventually consistent, and new payments or changes to payments might take several seconds to appear. The maximum results per page is 100.</summary>
    public Task<SquareResponse<ListPaymentsResponse>> ListAsync(PaymentsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreatePayment. Creates a payment using the provided source. You can use this endpoint to charge a card (credit/debit card or Square gift card) or record a payment that the seller received outside of Square (cash payment from a buyer or a payment that an external entity processed on behalf of the seller). The endpoint creates a <c>Payment</c> object and returns it in the response.</summary>
    public Task<SquareResponse<CreatePaymentResponse>> CreateAsync(CreatePaymentRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelPaymentByIdempotencyKey. Cancels (voids) a payment identified by the idempotency key that is specified in the request. Use this method when the status of a <c>CreatePayment</c> request is unknown (for example, after you send a <c>CreatePayment</c> request, a network error occurs and you do not get a response). In this case, you can direct Square to cancel the payment using this endpoint. In the request, you provide the same idempotency key that you provided in your <c>CreatePayment</c> request that you want to cancel. After canceling the payment, you can submit your <c>CreatePayment</c> request again. Note that if no payment with the specified idempotency key is found, no action is taken and the endpoint returns successfully.</summary>
    public Task<SquareResponse<CancelPaymentByIdempotencyKeyResponse>> CancelByIdempotencyKeyAsync(CancelPaymentByIdempotencyKeyRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.CancelByIdempotencyKey(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetPayment. Retrieves details for a specific payment.</summary>
    public Task<SquareResponse<GetPaymentResponse>> GetAsync(string paymentId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Get(paymentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdatePayment. Updates a payment with the APPROVED status. You can update the <c>amount_money</c> and <c>tip_money</c> using this endpoint.</summary>
    public Task<SquareResponse<UpdatePaymentResponse>> UpdateAsync(string paymentId, UpdatePaymentRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Update(paymentId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelPayment. Cancels (voids) a payment. You can use this endpoint to cancel a payment with the APPROVED <c>status</c>.</summary>
    public Task<SquareResponse<CancelPaymentResponse>> CancelAsync(string paymentId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Cancel(paymentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CompletePayment. Completes (captures) a payment. By default, payments are set to complete immediately after they are created. You can use this endpoint to complete a payment with the APPROVED <c>status</c>.</summary>
    public Task<SquareResponse<CompletePaymentResponse>> CompleteAsync(string paymentId, CompletePaymentRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.PaymentsApi.Complete(paymentId, request, _transport.Headers(requestOptions), cancellationToken));
}
