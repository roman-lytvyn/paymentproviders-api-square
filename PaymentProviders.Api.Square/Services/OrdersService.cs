using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class OrdersService
{
    private readonly SquareTransport _transport;

    internal OrdersService(SquareTransport transport) => _transport = transport;

    /// <summary>CreateOrder. Creates a new order that can include information about products for purchase and settings to apply to the purchase. To pay for a created order, see Pay for Orders. You can modify open orders using the UpdateOrder endpoint.</summary>
    public Task<SquareResponse<CreateOrderResponse>> CreateAsync(CreateOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BatchRetrieveOrders. Retrieves a set of orders by their IDs. If a given order ID does not exist, the ID is ignored instead of generating an error.</summary>
    public Task<SquareResponse<BatchRetrieveOrdersResponse>> BatchRetrieveAsync(BatchRetrieveOrdersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.BatchRetrieve(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CalculateOrder. Enables applications to preview order pricing without creating an order.</summary>
    public Task<SquareResponse<CalculateOrderResponse>> CalculateAsync(CalculateOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Calculate(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CloneOrder. Creates a new order, in the <c>DRAFT</c> state, by duplicating an existing order. The newly created order has only the core fields (such as line items, taxes, and discounts) copied from the original order.</summary>
    public Task<SquareResponse<CloneOrderResponse>> CloneAsync(CloneOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Clone(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchOrders. Search all orders for one or more locations. Orders include all sales, returns, and exchanges regardless of how or when they entered the Square ecosystem (such as Point of Sale, Invoices, and Connect APIs). <c>SearchOrders</c> requests need to specify which locations to search and define a SearchOrdersQuery object that controls how to sort or filter the results. Your <c>SearchOrdersQuery</c> can: Set filter criteria. Set the sort order. Determine whether to return results as complete <c>Order</c> objects or as OrderEntry objects. Note that details for orders processed with Square Point of Sale while in offline mode might not be transmitted to Square for up to 72 hours. Offline orders have a <c>created_at</c> value that reflects the time the order was transmitted to Square and created server-side, not the time the order was created on the Point of Sale device.</summary>
    public Task<SquareResponse<SearchOrdersResponse>> SearchAsync(SearchOrdersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Search(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveOrder. Retrieves an Order by ID.</summary>
    public Task<SquareResponse<RetrieveOrderResponse>> RetrieveAsync(string orderId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Retrieve(orderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateOrder. Updates an open order by adding, replacing, or deleting fields. Orders with a <c>COMPLETED</c> or <c>CANCELED</c> state cannot be updated. An <c>UpdateOrder</c> request requires the following: - The <c>order_id</c> in the endpoint path, identifying the order to update. - The latest <c>version</c> of the order to update. - The sparse order containing only the fields to update and the version to which the update is being applied. - If deleting fields, the dot notation paths identifying the fields to clear. To pay for an order, see Pay for Orders.</summary>
    public Task<SquareResponse<UpdateOrderResponse>> UpdateAsync(string orderId, UpdateOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Update(orderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>PayOrder. Pay for an order using one or more approved payments or settle an order with a total of <c>0</c>. The total of the <c>payment_ids</c> listed in the request must be equal to the order total. Orders with a total amount of <c>0</c> can be marked as paid by specifying an empty array of <c>payment_ids</c> in the request. To be used with <c>PayOrder</c>, a payment must: - Reference the order by specifying the <c>order_id</c> when creating the payment. Any approved payments that reference the same <c>order_id</c> not specified in the <c>payment_ids</c> is canceled. - Be approved with delayed capture. Using a delayed capture payment with <c>PayOrder</c> completes the approved payment.</summary>
    public Task<SquareResponse<PayOrderResponse>> PayAsync(string orderId, PayOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.OrdersApi.Pay(orderId, request, _transport.Headers(requestOptions), cancellationToken));
}
