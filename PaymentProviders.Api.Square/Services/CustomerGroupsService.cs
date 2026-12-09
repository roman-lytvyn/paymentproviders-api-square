using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class CustomerGroupsService
{
    private readonly SquareTransport _transport;

    internal CustomerGroupsService(SquareTransport transport) => _transport = transport;

    /// <summary>ListCustomerGroups. Retrieves the list of customer groups of a business.</summary>
    public Task<SquareResponse<ListCustomerGroupsResponse>> ListAsync(CustomerGroupsListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerGroupsApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateCustomerGroup. Creates a new customer group for a business. The request must include the <c>name</c> value of the group.</summary>
    public Task<SquareResponse<CreateCustomerGroupResponse>> CreateAsync(CreateCustomerGroupRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerGroupsApi.Create(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveCustomerGroup. Retrieves a specific customer group as identified by the <c>group_id</c> value.</summary>
    public Task<SquareResponse<RetrieveCustomerGroupResponse>> RetrieveAsync(string groupId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerGroupsApi.Retrieve(groupId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateCustomerGroup. Updates a customer group as identified by the <c>group_id</c> value.</summary>
    public Task<SquareResponse<UpdateCustomerGroupResponse>> UpdateAsync(string groupId, UpdateCustomerGroupRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerGroupsApi.Update(groupId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteCustomerGroup. Deletes a customer group as identified by the <c>group_id</c> value.</summary>
    public Task<SquareResponse<DeleteCustomerGroupResponse>> DeleteAsync(string groupId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.CustomerGroupsApi.Delete(groupId, _transport.Headers(requestOptions), cancellationToken));
}
