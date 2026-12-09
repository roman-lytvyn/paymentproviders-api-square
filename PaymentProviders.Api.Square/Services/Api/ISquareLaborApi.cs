using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Square.Models;
using Refit;

namespace PaymentProviders.Api.Square.Services.Api;

internal interface ISquareLaborApi
{
    [Get("/v2/labor/break-types")]
    Task<ApiResponse<ListBreakTypesResponse>> ListBreakTypes([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/break-types")]
    Task<ApiResponse<CreateBreakTypeResponse>> CreateBreakType([Body] CreateBreakTypeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/labor/break-types/{id}")]
    Task<ApiResponse<GetBreakTypeResponse>> GetBreakType(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/labor/break-types/{id}")]
    Task<ApiResponse<UpdateBreakTypeResponse>> UpdateBreakType(string id, [Body] UpdateBreakTypeRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/labor/break-types/{id}")]
    Task<ApiResponse<DeleteBreakTypeResponse>> DeleteBreakType(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/scheduled-shifts")]
    Task<ApiResponse<CreateScheduledShiftResponse>> CreateScheduledShift([Body] CreateScheduledShiftRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/scheduled-shifts/bulk-publish")]
    Task<ApiResponse<BulkPublishScheduledShiftsResponse>> BulkPublishScheduledShifts([Body] BulkPublishScheduledShiftsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/scheduled-shifts/search")]
    Task<ApiResponse<SearchScheduledShiftsResponse>> SearchScheduledShifts([Body] SearchScheduledShiftsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/labor/scheduled-shifts/{id}")]
    Task<ApiResponse<RetrieveScheduledShiftResponse>> RetrieveScheduledShift(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/labor/scheduled-shifts/{id}")]
    Task<ApiResponse<UpdateScheduledShiftResponse>> UpdateScheduledShift(string id, [Body] UpdateScheduledShiftRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/scheduled-shifts/{id}/publish")]
    Task<ApiResponse<PublishScheduledShiftResponse>> PublishScheduledShift(string id, [Body] PublishScheduledShiftRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/labor/team-member-wages")]
    Task<ApiResponse<ListTeamMemberWagesResponse>> ListTeamMemberWages([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/labor/team-member-wages/{id}")]
    Task<ApiResponse<GetTeamMemberWageResponse>> GetTeamMemberWage(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/timecards")]
    Task<ApiResponse<CreateTimecardResponse>> CreateTimecard([Body] CreateTimecardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2/labor/timecards/search")]
    Task<ApiResponse<SearchTimecardsResponse>> SearchTimecards([Body] SearchTimecardsRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/labor/timecards/{id}")]
    Task<ApiResponse<RetrieveTimecardResponse>> RetrieveTimecard(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/labor/timecards/{id}")]
    Task<ApiResponse<UpdateTimecardResponse>> UpdateTimecard(string id, [Body] UpdateTimecardRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Delete("/v2/labor/timecards/{id}")]
    Task<ApiResponse<DeleteTimecardResponse>> DeleteTimecard(string id, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2/labor/workweek-configs")]
    Task<ApiResponse<ListWorkweekConfigsResponse>> ListWorkweekConfigs([Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Put("/v2/labor/workweek-configs/{id}")]
    Task<ApiResponse<UpdateWorkweekConfigResponse>> UpdateWorkweekConfig(string id, [Body] UpdateWorkweekConfigRequest request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
