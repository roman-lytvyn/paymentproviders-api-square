using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareDisputesApi
{
    [Get("/v2/disputes")]
    Task<ApiResponse<ListDisputesResponse>> List([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/disputes/{disputeId}")]
    Task<ApiResponse<RetrieveDisputeResponse>> Retrieve(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/disputes/{disputeId}/accept")]
    Task<ApiResponse<AcceptDisputeResponse>> Accept(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/disputes/{disputeId}/evidence")]
    Task<ApiResponse<ListDisputeEvidenceResponse>> ListEvidence(string disputeId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/disputes/{disputeId}/evidence-text")]
    Task<ApiResponse<CreateDisputeEvidenceTextResponse>> CreateEvidenceText(string disputeId, [Body] CreateDisputeEvidenceTextRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/disputes/{disputeId}/evidence/{evidenceId}")]
    Task<ApiResponse<RetrieveDisputeEvidenceResponse>> RetrieveEvidence(string disputeId, string evidenceId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/disputes/{disputeId}/evidence/{evidenceId}")]
    Task<ApiResponse<DeleteDisputeEvidenceResponse>> DeleteEvidence(string disputeId, string evidenceId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/disputes/{disputeId}/submit-evidence")]
    Task<ApiResponse<SubmitEvidenceResponse>> SubmitEvidence(string disputeId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
