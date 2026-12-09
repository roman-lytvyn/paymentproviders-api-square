using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class InventoryService
{
    private readonly SquareTransport _transport;

    internal InventoryService(SquareTransport transport) => _transport = transport;

    /// <summary>ListInventoryAdjustmentReasons. Returns the standard and custom inventory adjustment reasons available to the seller.</summary>
    public Task<SquareResponse<ListInventoryAdjustmentReasonsResponse>> ListAdjustmentReasonsAsync(InventoryListAdjustmentReasonsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.ListAdjustmentReasons(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateInventoryAdjustmentReason. Creates a custom inventory adjustment reason.</summary>
    public Task<SquareResponse<CreateInventoryAdjustmentReasonResponse>> CreateAdjustmentReasonAsync(CreateInventoryAdjustmentReasonRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.CreateAdjustmentReason(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteInventoryAdjustmentReason. Soft deletes a custom inventory adjustment reason.</summary>
    public Task<SquareResponse<DeleteInventoryAdjustmentReasonResponse>> DeleteAdjustmentReasonAsync(DeleteInventoryAdjustmentReasonRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.DeleteAdjustmentReason(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RestoreInventoryAdjustmentReason. Restores a soft-deleted custom inventory adjustment reason.</summary>
    public Task<SquareResponse<RestoreInventoryAdjustmentReasonResponse>> RestoreAdjustmentReasonAsync(RestoreInventoryAdjustmentReasonRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.RestoreAdjustmentReason(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveInventoryAdjustmentReason. Returns the inventory adjustment reason identified by the provided <c>reason_id</c>. Deleted custom reasons can be retrieved by ID.</summary>
    public Task<SquareResponse<RetrieveInventoryAdjustmentReasonResponse>> RetrieveAdjustmentReasonAsync(RetrieveInventoryAdjustmentReasonRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.RetrieveAdjustmentReason(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateInventoryAdjustmentReason. Updates a custom inventory adjustment reason.</summary>
    public Task<SquareResponse<UpdateInventoryAdjustmentReasonResponse>> UpdateAdjustmentReasonAsync(UpdateInventoryAdjustmentReasonRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.UpdateAdjustmentReason(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateInventoryAdjustment. Applies an update to the provided adjustment. On success: returns the newly updated adjustment. On failure: returns a list of related errors.</summary>
    public Task<SquareResponse<UpdateInventoryAdjustmentResponse>> UpdateAdjustmentAsync(UpdateInventoryAdjustmentRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.UpdateAdjustment(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveInventoryAdjustment. Returns the InventoryAdjustment object with the provided <c>adjustment_id</c>.</summary>
    public Task<SquareResponse<RetrieveInventoryAdjustmentResponse>> RetrieveAdjustmentAsync(string adjustmentId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.RetrieveAdjustment(adjustmentId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BatchChangeInventory. Applies adjustments and counts to the provided item quantities. On success: returns the current calculated counts for all objects referenced in the request. On failure: returns a list of related errors.</summary>
    public Task<SquareResponse<BatchChangeInventoryResponse>> BatchChangeAsync(BatchChangeInventoryRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.BatchChange(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BatchRetrieveInventoryChanges. Returns historical physical counts and adjustments based on the provided filter criteria. Results are paginated and sorted in ascending order according their <c>occurred_at</c> timestamp (oldest first). BatchRetrieveInventoryChanges is a catch-all query endpoint for queries that cannot be handled by other, simpler endpoints.</summary>
    public Task<SquareResponse<BatchRetrieveInventoryChangesResponse>> BatchRetrieveChangesAsync(BatchRetrieveInventoryChangesRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.BatchRetrieveChanges(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BatchRetrieveInventoryCounts. Returns current counts for the provided CatalogObjects at the requested Locations. Results are paginated and sorted in descending order according to their <c>calculated_at</c> timestamp (newest first). When <c>updated_after</c> is specified, only counts that have changed since that time (based on the server timestamp for the most recent change) are returned. This allows clients to perform a "sync" operation, for example in response to receiving a Webhook notification.</summary>
    public Task<SquareResponse<BatchRetrieveInventoryCountsResponse>> BatchRetrieveCountsAsync(BatchRetrieveInventoryCountsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.BatchRetrieveCounts(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveInventoryPhysicalCount. Returns the InventoryPhysicalCount object with the provided <c>physical_count_id</c>.</summary>
    public Task<SquareResponse<RetrieveInventoryPhysicalCountResponse>> RetrievePhysicalCountAsync(string physicalCountId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.RetrievePhysicalCount(physicalCountId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveInventoryCount. Retrieves the current calculated stock count for a given CatalogObject at a given set of Locations. Responses are paginated and unsorted. For more sophisticated queries, use a batch endpoint.</summary>
    public Task<SquareResponse<RetrieveInventoryCountResponse>> RetrieveCountAsync(string catalogObjectId, InventoryRetrieveCountOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.InventoryApi.RetrieveCount(catalogObjectId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));
}
