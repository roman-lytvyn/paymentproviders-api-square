using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Services;

public sealed partial class LaborService
{
    private readonly SquareTransport _transport;

    internal LaborService(SquareTransport transport) => _transport = transport;

    /// <summary>ListBreakTypes. Returns a paginated list of <c>BreakType</c> instances for a business.</summary>
    public Task<SquareResponse<ListBreakTypesResponse>> ListBreakTypesAsync(LaborListBreakTypesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.ListBreakTypes(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateBreakType. Creates a new <c>BreakType</c>. A <c>BreakType</c> is a template for creating <c>Break</c> objects. You must provide the following values in your request to this endpoint: - <c>location_id</c> - <c>break_name</c> - <c>expected_duration</c> - <c>is_paid</c> You can only have three <c>BreakType</c> instances per location. If you attempt to add a fourth <c>BreakType</c> for a location, an <c>INVALID_REQUEST_ERROR</c> "Exceeded limit of 3 breaks per location." is returned.</summary>
    public Task<SquareResponse<CreateBreakTypeResponse>> CreateBreakTypeAsync(CreateBreakTypeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.CreateBreakType(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetBreakType. Returns a single <c>BreakType</c> specified by <c>id</c>.</summary>
    public Task<SquareResponse<GetBreakTypeResponse>> GetBreakTypeAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.GetBreakType(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateBreakType. Updates an existing <c>BreakType</c>.</summary>
    public Task<SquareResponse<UpdateBreakTypeResponse>> UpdateBreakTypeAsync(string id, UpdateBreakTypeRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.UpdateBreakType(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteBreakType. Deletes an existing <c>BreakType</c>. A <c>BreakType</c> can be deleted even if it is referenced from a <c>Shift</c>.</summary>
    public Task<SquareResponse<DeleteBreakTypeResponse>> DeleteBreakTypeAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.DeleteBreakType(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateScheduledShift. Creates a scheduled shift by providing draft shift details such as job ID, team member assignment, and start and end times. The following <c>draft_shift_details</c> fields are required: - <c>location_id</c> - <c>job_id</c> - <c>start_at</c> - <c>end_at</c></summary>
    public Task<SquareResponse<CreateScheduledShiftResponse>> CreateScheduledShiftAsync(CreateScheduledShiftRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.CreateScheduledShift(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>BulkPublishScheduledShifts. Publishes 1 - 100 scheduled shifts. This endpoint takes a map of individual publish requests and returns a map of responses. When a scheduled shift is published, Square keeps the <c>draft_shift_details</c> field as is and copies it to the <c>published_shift_details</c> field. The minimum <c>start_at</c> and maximum <c>end_at</c> timestamps of all shifts in a <c>BulkPublishScheduledShifts</c> request must fall within a two-week period.</summary>
    public Task<SquareResponse<BulkPublishScheduledShiftsResponse>> BulkPublishScheduledShiftsAsync(BulkPublishScheduledShiftsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.BulkPublishScheduledShifts(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchScheduledShifts. Returns a paginated list of scheduled shifts, with optional filter and sort settings. By default, results are sorted by <c>start_at</c> in ascending order.</summary>
    public Task<SquareResponse<SearchScheduledShiftsResponse>> SearchScheduledShiftsAsync(SearchScheduledShiftsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.SearchScheduledShifts(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveScheduledShift. Retrieves a scheduled shift by ID.</summary>
    public Task<SquareResponse<RetrieveScheduledShiftResponse>> RetrieveScheduledShiftAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.RetrieveScheduledShift(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateScheduledShift. Updates the draft shift details for a scheduled shift. This endpoint supports sparse updates, so only new, changed, or removed fields are required in the request. You must publish the shift to make updates public. You can make the following updates to <c>draft_shift_details</c>: - Change the <c>location_id</c>, <c>job_id</c>, <c>start_at</c>, and <c>end_at</c> fields. - Add, change, or clear the <c>team_member_id</c> and <c>notes</c> fields. To clear these fields, set the value to null. - Change the <c>is_deleted</c> field. To delete a scheduled shift, set <c>is_deleted</c> to true and then publish the shift.</summary>
    public Task<SquareResponse<UpdateScheduledShiftResponse>> UpdateScheduledShiftAsync(string id, UpdateScheduledShiftRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.UpdateScheduledShift(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>PublishScheduledShift. Publishes a scheduled shift. When a scheduled shift is published, Square keeps the <c>draft_shift_details</c> field as is and copies it to the <c>published_shift_details</c> field.</summary>
    public Task<SquareResponse<PublishScheduledShiftResponse>> PublishScheduledShiftAsync(string id, PublishScheduledShiftRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.PublishScheduledShift(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListTeamMemberWages. Returns a paginated list of <c>TeamMemberWage</c> instances for a business.</summary>
    public Task<SquareResponse<ListTeamMemberWagesResponse>> ListTeamMemberWagesAsync(LaborListTeamMemberWagesOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.ListTeamMemberWages(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>GetTeamMemberWage. Returns a single <c>TeamMemberWage</c> specified by <c>id</c>.</summary>
    public Task<SquareResponse<GetTeamMemberWageResponse>> GetTeamMemberWageAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.GetTeamMemberWage(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>CreateTimecard. Creates a new <c>Timecard</c>. A <c>Timecard</c> represents a complete workday for a single team member. You must provide the following values in your request to this endpoint: - <c>location_id</c> - <c>team_member_id</c> - <c>start_at</c> An attempt to create a new <c>Timecard</c> can result in a <c>BAD_REQUEST</c> error when: - The <c>status</c> of the new <c>Timecard</c> is <c>OPEN</c> and the team member has another timecard with an <c>OPEN</c> status. - The <c>start_at</c> date is in the future. - The <c>start_at</c> or <c>end_at</c> date overlaps another timecard for the same team member. - The <c>Break</c> instances are set in the request and a break <c>start_at</c> is before the <c>Timecard.start_at</c>, a break <c>end_at</c> is after the <c>Timecard.end_at</c>, or both.</summary>
    public Task<SquareResponse<CreateTimecardResponse>> CreateTimecardAsync(CreateTimecardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.CreateTimecard(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>SearchTimecards. Returns a paginated list of <c>Timecard</c> records for a business. The list to be returned can be filtered by: - Location IDs - Team member IDs - Timecard status (<c>OPEN</c> or <c>CLOSED</c>) - Timecard start - Timecard end - Workday details The list can be sorted by: - <c>START_AT</c> - <c>END_AT</c> - <c>CREATED_AT</c> - <c>UPDATED_AT</c></summary>
    public Task<SquareResponse<SearchTimecardsResponse>> SearchTimecardsAsync(SearchTimecardsRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.SearchTimecards(request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>RetrieveTimecard. Returns a single <c>Timecard</c> specified by <c>id</c>.</summary>
    public Task<SquareResponse<RetrieveTimecardResponse>> RetrieveTimecardAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.RetrieveTimecard(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateTimecard. Updates an existing <c>Timecard</c>. When adding a <c>Break</c> to a <c>Timecard</c>, any earlier <c>Break</c> instances in the <c>Timecard</c> have the <c>end_at</c> property set to a valid RFC-3339 datetime string. When closing a <c>Timecard</c>, all <c>Break</c> instances in the <c>Timecard</c> must be complete with <c>end_at</c> set on each <c>Break</c>.</summary>
    public Task<SquareResponse<UpdateTimecardResponse>> UpdateTimecardAsync(string id, UpdateTimecardRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.UpdateTimecard(id, request, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>DeleteTimecard. Deletes a <c>Timecard</c>.</summary>
    public Task<SquareResponse<DeleteTimecardResponse>> DeleteTimecardAsync(string id, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.DeleteTimecard(id, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>ListWorkweekConfigs. Returns a list of <c>WorkweekConfig</c> instances for a business.</summary>
    public Task<SquareResponse<ListWorkweekConfigsResponse>> ListWorkweekConfigsAsync(LaborListWorkweekConfigsOptions? options = null, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.ListWorkweekConfigs(SquareQuery.From(options?.ToQuery()).Values, _transport.Headers(requestOptions), cancellationToken));

    /// <summary>UpdateWorkweekConfig. Updates a <c>WorkweekConfig</c>.</summary>
    public Task<SquareResponse<UpdateWorkweekConfigResponse>> UpdateWorkweekConfigAsync(string id, UpdateWorkweekConfigRequest request, SquareRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _transport.SendAsync(_transport.LaborApi.UpdateWorkweekConfig(id, request, _transport.Headers(requestOptions), cancellationToken));
}
