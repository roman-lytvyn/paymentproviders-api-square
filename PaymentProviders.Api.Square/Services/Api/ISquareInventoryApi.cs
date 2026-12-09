using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareInventoryApi
{
    [Get("/v2/inventory/adjustment-reasons")]
    Task<ApiResponse<ListInventoryAdjustmentReasonsResponse>> ListAdjustmentReasons([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/adjustment-reasons/create")]
    Task<ApiResponse<CreateInventoryAdjustmentReasonResponse>> CreateAdjustmentReason([Body] CreateInventoryAdjustmentReasonRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/adjustment-reasons/delete")]
    Task<ApiResponse<DeleteInventoryAdjustmentReasonResponse>> DeleteAdjustmentReason([Body] DeleteInventoryAdjustmentReasonRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/adjustment-reasons/restore")]
    Task<ApiResponse<RestoreInventoryAdjustmentReasonResponse>> RestoreAdjustmentReason([Body] RestoreInventoryAdjustmentReasonRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/adjustment-reasons/retrieve")]
    Task<ApiResponse<RetrieveInventoryAdjustmentReasonResponse>> RetrieveAdjustmentReason([Body] RetrieveInventoryAdjustmentReasonRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/inventory/adjustment-reasons/update")]
    Task<ApiResponse<UpdateInventoryAdjustmentReasonResponse>> UpdateAdjustmentReason([Body] UpdateInventoryAdjustmentReasonRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/inventory/adjustments/update")]
    Task<ApiResponse<UpdateInventoryAdjustmentResponse>> UpdateAdjustment([Body] UpdateInventoryAdjustmentRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/inventory/adjustments/{adjustmentId}")]
    Task<ApiResponse<RetrieveInventoryAdjustmentResponse>> RetrieveAdjustment(string adjustmentId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/changes/batch-create")]
    Task<ApiResponse<BatchChangeInventoryResponse>> BatchChange([Body] BatchChangeInventoryRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/changes/batch-retrieve")]
    Task<ApiResponse<BatchRetrieveInventoryChangesResponse>> BatchRetrieveChanges([Body] BatchRetrieveInventoryChangesRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/inventory/counts/batch-retrieve")]
    Task<ApiResponse<BatchRetrieveInventoryCountsResponse>> BatchRetrieveCounts([Body] BatchRetrieveInventoryCountsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/inventory/physical-counts/{physicalCountId}")]
    Task<ApiResponse<RetrieveInventoryPhysicalCountResponse>> RetrievePhysicalCount(string physicalCountId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/inventory/{catalogObjectId}")]
    Task<ApiResponse<RetrieveInventoryCountResponse>> RetrieveCount(string catalogObjectId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
