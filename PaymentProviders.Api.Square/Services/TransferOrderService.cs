using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class TransferOrderService
{
    private readonly SquareTransport _transport;

    internal TransferOrderService(SquareTransport transport) => _transport = transport;

    /// <summary>CreateTransferOrder. Creates a new transfer order in DRAFT status. A transfer order represents the intent to move CatalogItemVariations from one Location to another. The source and destination locations must be different and must belong to your Square account. In DRAFT status, you can: - Add or remove items - Modify quantities - Update shipping information - Delete the entire order via DeleteTransferOrder The request requires source_location_id and destination_location_id. Inventory levels are not affected until the order is started via StartTransferOrder. Common integration points: - Sync with warehouse management systems - Automate regular stock transfers - Initialize transfers from inventory optimization systems Creates a transfer_order.created webhook event.</summary>
    public Task<SquareResponse<CreateTransferOrderResponse>> CreateAsync(CreateTransferOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchTransferOrders. Searches for transfer orders using filters. Returns a paginated list of matching TransferOrders sorted by creation date. Common search scenarios: - Find orders for a source Location - Find orders for a destination Location - Find orders in a particular TransferOrderStatus</summary>
    public Task<SquareResponse<SearchTransferOrdersResponse>> SearchAsync(SearchTransferOrdersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Search(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveTransferOrder. Retrieves a specific TransferOrder by ID. Returns the complete order details including: - Basic information (status, dates, notes) - Line items with ordered and received quantities - Source and destination Locations - Tracking information (if available)</summary>
    public Task<SquareResponse<RetrieveTransferOrderResponse>> RetrieveAsync(string transferOrderId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Retrieve(transferOrderId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateTransferOrder. Updates an existing transfer order. This endpoint supports sparse updates, allowing you to modify specific fields without affecting others. Creates a transfer_order.updated webhook event.</summary>
    public Task<SquareResponse<UpdateTransferOrderResponse>> UpdateAsync(string transferOrderId, UpdateTransferOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Update(transferOrderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteTransferOrder. Deletes a transfer order in DRAFT status. Only draft orders can be deleted. Once an order is started via StartTransferOrder, it can no longer be deleted. Creates a transfer_order.deleted webhook event.</summary>
    public Task<SquareResponse<DeleteTransferOrderResponse>> DeleteAsync(string transferOrderId, TransferOrderDeleteOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Delete(transferOrderId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CancelTransferOrder. Cancels a transfer order in STARTED or PARTIALLY_RECEIVED status. Any unreceived quantities will no longer be receivable and will be immediately returned to the source Location's inventory. Common reasons for cancellation: - Items no longer needed at destination - Source location needs the inventory - Order created in error Creates a transfer_order.updated webhook event.</summary>
    public Task<SquareResponse<CancelTransferOrderResponse>> CancelAsync(string transferOrderId, CancelTransferOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Cancel(transferOrderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ReceiveTransferOrder. Records receipt of CatalogItemVariations for a transfer order. This endpoint supports partial receiving - you can receive items in multiple batches. For each line item, you can specify: - Quantity received in good condition (added to destination inventory with InventoryState of IN_STOCK) - Quantity damaged during transit/handling (added to destination inventory with InventoryState of WASTE) - Quantity canceled (returned to source location's inventory) The order must be in STARTED or PARTIALLY_RECEIVED status. Received quantities are added to the destination Location's inventory according to their condition. Canceled quantities are immediately returned to the source Location's inventory. When all items are either received, damaged, or canceled, the order moves to COMPLETED status. Creates a transfer_order.updated webhook event.</summary>
    public Task<SquareResponse<ReceiveTransferOrderResponse>> ReceiveAsync(string transferOrderId, ReceiveTransferOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Receive(transferOrderId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>StartTransferOrder. Changes a DRAFT transfer order to STARTED status. This decrements inventory at the source Location and marks it as in-transit. The order must be in DRAFT status and have all required fields populated. Once started, the order can no longer be deleted, but it can be canceled via CancelTransferOrder. Creates a transfer_order.updated webhook event.</summary>
    public Task<SquareResponse<StartTransferOrderResponse>> StartAsync(string transferOrderId, StartTransferOrderRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TransferOrderApi.Start(transferOrderId, request, _transport.Headers(requestOptions), cancellationToken));
}
