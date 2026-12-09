using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareCustomerGroupsApi
{
    [Get("/v2/customers/groups")]
    Task<ApiResponse<ListCustomerGroupsResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/customers/groups")]
    Task<ApiResponse<CreateCustomerGroupResponse>> Create([Body] CreateCustomerGroupRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/customers/groups/{groupId}")]
    Task<ApiResponse<RetrieveCustomerGroupResponse>> Retrieve(string groupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/customers/groups/{groupId}")]
    Task<ApiResponse<UpdateCustomerGroupResponse>> Update(string groupId, [Body] UpdateCustomerGroupRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/customers/groups/{groupId}")]
    Task<ApiResponse<DeleteCustomerGroupResponse>> Delete(string groupId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
