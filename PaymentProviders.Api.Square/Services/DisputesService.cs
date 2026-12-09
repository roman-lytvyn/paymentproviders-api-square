using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class DisputesService
{
    private readonly SquareTransport _transport;

    internal DisputesService(SquareTransport transport) => _transport = transport;

    /// <summary>ListDisputes. Returns a list of disputes associated with a particular account.</summary>
    public Task<SquareResponse<ListDisputesResponse>> ListAsync(DisputesListOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.List(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveDispute. Returns details about a specific dispute.</summary>
    public Task<SquareResponse<RetrieveDisputeResponse>> RetrieveAsync(string disputeId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Retrieve(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>AcceptDispute. Accepts the loss on a dispute. Square returns the disputed amount to the cardholder and updates the dispute state to ACCEPTED. Square debits the disputed amount from the seller’s Square account. If the Square account does not have sufficient funds, Square debits the associated bank account.</summary>
    public Task<SquareResponse<AcceptDisputeResponse>> AcceptAsync(string disputeId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.Accept(disputeId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListDisputeEvidence. Returns a list of evidence associated with a dispute.</summary>
    public Task<SquareResponse<ListDisputeEvidenceResponse>> ListEvidenceAsync(string disputeId, DisputesListEvidenceOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.ListEvidence(disputeId, SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateDisputeEvidenceText. Uploads text to use as evidence for a dispute challenge.</summary>
    public Task<SquareResponse<CreateDisputeEvidenceTextResponse>> CreateEvidenceTextAsync(string disputeId, CreateDisputeEvidenceTextRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.CreateEvidenceText(disputeId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveDisputeEvidence. Returns the metadata for the evidence specified in the request URL path. You must maintain a copy of any evidence uploaded if you want to reference it later. Evidence cannot be downloaded after you upload it.</summary>
    public Task<SquareResponse<RetrieveDisputeEvidenceResponse>> RetrieveEvidenceAsync(string disputeId, string evidenceId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.RetrieveEvidence(disputeId, evidenceId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteDisputeEvidence. Removes specified evidence from a dispute. Square does not send the bank any evidence that is removed.</summary>
    public Task<SquareResponse<DeleteDisputeEvidenceResponse>> DeleteEvidenceAsync(string disputeId, string evidenceId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.DeleteEvidence(disputeId, evidenceId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SubmitEvidence. Submits evidence to the cardholder's bank. The evidence submitted by this endpoint includes evidence uploaded using the CreateDisputeEvidenceFile and CreateDisputeEvidenceText endpoints and evidence automatically provided by Square, when available. Evidence cannot be removed from a dispute after submission.</summary>
    public Task<SquareResponse<SubmitEvidenceResponse>> SubmitEvidenceAsync(string disputeId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.DisputesApi.SubmitEvidence(disputeId, _transport.Headers(requestOptions), cancellationToken));
}
