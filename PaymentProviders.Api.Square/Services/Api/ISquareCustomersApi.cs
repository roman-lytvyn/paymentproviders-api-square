using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCustomersApi
{
    [Get("/v2/customers")]
    Task<ApiResponse<ListCustomersResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers")]
    Task<ApiResponse<CreateCustomerResponse>> Create([Body] CreateCustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/bulk-create")]
    Task<ApiResponse<BulkCreateCustomersResponse>> BulkCreate([Body] BulkCreateCustomersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/bulk-delete")]
    Task<ApiResponse<BulkDeleteCustomersResponse>> BulkDelete([Body] BulkDeleteCustomersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/bulk-retrieve")]
    Task<ApiResponse<BulkRetrieveCustomersResponse>> BulkRetrieve([Body] BulkRetrieveCustomersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/bulk-update")]
    Task<ApiResponse<BulkUpdateCustomersResponse>> BulkUpdate([Body] BulkUpdateCustomersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/search")]
    Task<ApiResponse<SearchCustomersResponse>> Search([Body] SearchCustomersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customers/{customerId}")]
    Task<ApiResponse<RetrieveCustomerResponse>> Retrieve(string customerId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/customers/{customerId}")]
    Task<ApiResponse<UpdateCustomerResponse>> Update(string customerId, [Body] UpdateCustomerRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/customers/{customerId}")]
    Task<ApiResponse<DeleteCustomerResponse>> Delete(string customerId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/customers/{customerId}/groups/{groupId}")]
    Task<ApiResponse<AddGroupToCustomerResponse>> AddGroup(string customerId, string groupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/customers/{customerId}/groups/{groupId}")]
    Task<ApiResponse<RemoveGroupFromCustomerResponse>> RemoveGroup(string customerId, string groupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
