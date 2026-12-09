using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class RefundsService
{
    private readonly SquareTransport _transport;

    internal RefundsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListPaymentRefunds. Retrieves a list of refunds for the account making the request. Results are eventually consistent, and new refunds or changes to refunds might take several seconds to appear. The maximum results per page is 100.</summary>
    public Task<SquareResponse<ListPaymentRefundsResponse>> ListAsync(RefundsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RefundPayment. Refunds a payment. You can refund the entire payment amount or a portion of it. You can use this endpoint to refund a card payment or record a refund of a cash or external payment. For more information, see Refund Payment.</summary>
    public Task<SquareResponse<RefundPaymentResponse>> RefundPaymentAsync(RefundPaymentRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.RefundPayment(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetPaymentRefund. Retrieves a specific refund using the <c>refund_id</c>.</summary>
    public Task<SquareResponse<GetPaymentRefundResponse>> GetAsync(string refundId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.RefundsApi.Get(refundId, _transport.Headers(requestOptions), cancellationToken));
}
