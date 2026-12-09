using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class TeamService
{
    private readonly SquareTransport _transport;

    internal TeamService(SquareTransport transport) => _transport = transport;

    /// <summary>CreateTeamMember. Creates a single <c>TeamMember</c> object. The <c>TeamMember</c> object is returned on successful creates. You must provide the following values in your request to this endpoint: - <c>given_name</c> - <c>family_name</c> Learn about Troubleshooting the Team API.</summary>
    public Task<SquareResponse<CreateTeamMemberResponse>> CreateTeamMemberAsync(CreateTeamMemberRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.CreateTeamMember(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkCreateTeamMembers. Creates multiple <c>TeamMember</c> objects. The created <c>TeamMember</c> objects are returned on successful creates. This process is non-transactional and processes as much of the request as possible. If one of the creates in the request cannot be successfully processed, the request is not marked as failed, but the body of the response contains explicit error information for the failed create. Learn about Troubleshooting the Team API.</summary>
    public Task<SquareResponse<BulkCreateTeamMembersResponse>> BulkCreateTeamMembersAsync(BulkCreateTeamMembersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.BulkCreateTeamMembers(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkUpdateTeamMembers. Updates multiple <c>TeamMember</c> objects. The updated <c>TeamMember</c> objects are returned on successful updates. This process is non-transactional and processes as much of the request as possible. If one of the updates in the request cannot be successfully processed, the request is not marked as failed, but the body of the response contains explicit error information for the failed update. Learn about Troubleshooting the Team API.</summary>
    public Task<SquareResponse<BulkUpdateTeamMembersResponse>> BulkUpdateTeamMembersAsync(BulkUpdateTeamMembersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.BulkUpdateTeamMembers(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListJobs. Lists jobs in a seller account. Results are sorted by title in ascending order.</summary>
    public Task<SquareResponse<ListJobsResponse>> ListJobsAsync(TeamListJobsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.ListJobs(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateJob. Creates a job in a seller account. A job defines a title and tip eligibility. Note that compensation is defined in a job assignment in a team member's wage setting.</summary>
    public Task<SquareResponse<CreateJobResponse>> CreateJobAsync(CreateJobRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.CreateJob(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveJob. Retrieves a specified job.</summary>
    public Task<SquareResponse<RetrieveJobResponse>> RetrieveJobAsync(string jobId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.RetrieveJob(jobId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateJob. Updates the title or tip eligibility of a job. Changes to the title propagate to all <c>JobAssignment</c>, <c>Shift</c>, and <c>TeamMemberWage</c> objects that reference the job ID. Changes to tip eligibility propagate to all <c>TeamMemberWage</c> objects that reference the job ID.</summary>
    public Task<SquareResponse<UpdateJobResponse>> UpdateJobAsync(string jobId, UpdateJobRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.UpdateJob(jobId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchTeamMembers. Returns a paginated list of <c>TeamMember</c> objects for a business. The list can be filtered by location IDs, <c>ACTIVE</c> or <c>INACTIVE</c> status, or whether the team member is the Square account owner.</summary>
    public Task<SquareResponse<SearchTeamMembersResponse>> SearchTeamMembersAsync(SearchTeamMembersRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.SearchTeamMembers(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveTeamMember. Retrieves a <c>TeamMember</c> object for the given <c>TeamMember.id</c>. Learn about Troubleshooting the Team API.</summary>
    public Task<SquareResponse<RetrieveTeamMemberResponse>> RetrieveTeamMemberAsync(string teamMemberId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.RetrieveTeamMember(teamMemberId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateTeamMember. Updates a single <c>TeamMember</c> object. The <c>TeamMember</c> object is returned on successful updates. Learn about Troubleshooting the Team API.</summary>
    public Task<SquareResponse<UpdateTeamMemberResponse>> UpdateTeamMemberAsync(string teamMemberId, UpdateTeamMemberRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.UpdateTeamMember(teamMemberId, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveWageSetting. Retrieves a <c>WageSetting</c> object for a team member specified by <c>TeamMember.id</c>. For more information, see Troubleshooting the Team API. Square recommends using RetrieveTeamMember or SearchTeamMembers to get this information directly from the <c>TeamMember.wage_setting</c> field.</summary>
    public Task<SquareResponse<RetrieveWageSettingResponse>> RetrieveWageSettingAsync(string teamMemberId, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.RetrieveWageSetting(teamMemberId, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateWageSetting. Creates or updates a <c>WageSetting</c> object. The object is created if a <c>WageSetting</c> with the specified <c>team_member_id</c> doesn't exist. Otherwise, it fully replaces the <c>WageSetting</c> object for the team member. The <c>WageSetting</c> is returned on a successful update. For more information, see Troubleshooting the Team API. Square recommends using CreateTeamMember or UpdateTeamMember to manage the <c>TeamMember.wage_setting</c> field directly.</summary>
    public Task<SquareResponse<UpdateWageSettingResponse>> UpdateWageSettingAsync(string teamMemberId, UpdateWageSettingRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.TeamApi.UpdateWageSetting(teamMemberId, request, _transport.Headers(requestOptions), cancellationToken));
}
