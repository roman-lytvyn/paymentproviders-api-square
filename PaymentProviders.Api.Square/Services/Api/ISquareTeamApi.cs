using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareTeamApi
{
    [Post("/v2/team-members")]
    Task<ApiResponse<CreateTeamMemberResponse>> CreateTeamMember([Body] CreateTeamMemberRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/team-members/bulk-create")]
    Task<ApiResponse<BulkCreateTeamMembersResponse>> BulkCreateTeamMembers([Body] BulkCreateTeamMembersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/team-members/bulk-update")]
    Task<ApiResponse<BulkUpdateTeamMembersResponse>> BulkUpdateTeamMembers([Body] BulkUpdateTeamMembersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/team-members/jobs")]
    Task<ApiResponse<ListJobsResponse>> ListJobs([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/team-members/jobs")]
    Task<ApiResponse<CreateJobResponse>> CreateJob([Body] CreateJobRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/team-members/jobs/{jobId}")]
    Task<ApiResponse<RetrieveJobResponse>> RetrieveJob(string jobId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/team-members/jobs/{jobId}")]
    Task<ApiResponse<UpdateJobResponse>> UpdateJob(string jobId, [Body] UpdateJobRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/team-members/search")]
    Task<ApiResponse<SearchTeamMembersResponse>> SearchTeamMembers([Body] SearchTeamMembersRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/team-members/{teamMemberId}")]
    Task<ApiResponse<RetrieveTeamMemberResponse>> RetrieveTeamMember(string teamMemberId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/team-members/{teamMemberId}")]
    Task<ApiResponse<UpdateTeamMemberResponse>> UpdateTeamMember(string teamMemberId, [Body] UpdateTeamMemberRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/team-members/{teamMemberId}/wage-setting")]
    Task<ApiResponse<RetrieveWageSettingResponse>> RetrieveWageSetting(string teamMemberId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/team-members/{teamMemberId}/wage-setting")]
    Task<ApiResponse<UpdateWageSettingResponse>> UpdateWageSetting(string teamMemberId, [Body] UpdateWageSettingRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
