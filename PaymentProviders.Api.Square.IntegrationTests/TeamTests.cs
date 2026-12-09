using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Square.Models;

namespace PaymentProviders.Api.Square.IntegrationTests;

public class TeamTests : TestsBase
{
	private static string Moment(int hoursFromNow) => DateTime.UtcNow.AddHours(hoursFromNow).ToString("yyyy-MM-ddTHH:mm:ssZ");

	[Test]
	public async Task TeamMembers_AreCreatedSearchedAndChanged()
	{
		var team = Client.Team;
		var id = await Sandbox.TeamMemberAsync();

		Ok(await team.RetrieveTeamMemberAsync(id));
		Ok(await team.SearchTeamMembersAsync(Body<SearchTeamMembersRequest>(new { limit = 5 })));
		Ok(await team.UpdateTeamMemberAsync(id, Body<UpdateTeamMemberRequest>(new { team_member = new { reference_id = "employee-1001" } })));

		var bulk = (string)Json(await team.BulkCreateTeamMembersAsync(Body<BulkCreateTeamMembersRequest>(new
		{
			team_members = new Dictionary<string, object> { [Key()] = new { team_member = new { given_name = "John", family_name = "Doe", email_address = Email() } } }
		}))).SelectToken("team_members.*.team_member.id")!;
		Ok(await team.BulkUpdateTeamMembersAsync(Body<BulkUpdateTeamMembersRequest>(new
		{
			team_members = new Dictionary<string, object> { [bulk] = new { team_member = new { status = TeamMemberStatus.Inactive } } }
		})));
	}

	[Test]
	public async Task Job_IsAssignedToAMemberWithAWage()
	{
		var team = Client.Team;
		var member = await Sandbox.TeamMemberAsync();
		var title = Unique("job");
		var job = Get(await team.CreateJobAsync(Body<CreateJobRequest>(new { idempotency_key = Key(), job = new { title, is_tip_eligible = true } })), "job.id");

		Ok(await team.ListJobsAsync());
		Ok(await team.RetrieveJobAsync(job));
		Ok(await team.UpdateJobAsync(job, Body<UpdateJobRequest>(new { job = new { title = Unique("job") } })));
		Ok(await team.UpdateWageSettingAsync(member, Body<UpdateWageSettingRequest>(new
		{
			wage_setting = new { job_assignments = new[] { new { job_id = job, pay_type = JobAssignmentPayType.Hourly, hourly_rate = Usd(2000) } } }
		})));
		Ok(await team.RetrieveWageSettingAsync(member));

		var wages = Json(await Client.Labor.ListTeamMemberWagesAsync());
		var wage = (string?)wages.SelectToken("team_member_wages[0].id");
		Found(await Client.Labor.GetTeamMemberWageAsync(wage ?? "missing"), wage != null);
	}

	[Test]
	public async Task BreakTypeAndTimecard_AreRecorded()
	{
		var labor = Client.Labor;
		var location = await Sandbox.LocationAsync();
		var breakType = Json(await labor.CreateBreakTypeAsync(Body<CreateBreakTypeRequest>(new
		{
			idempotency_key = Key(),
			break_type = new { location_id = location, break_name = Unique("break"), expected_duration = "PT30M", is_paid = false }
		})));
		var id = (string)breakType.SelectToken("break_type.id")!;

		Ok(await labor.ListBreakTypesAsync());
		Ok(await labor.GetBreakTypeAsync(id));
		Ok(await labor.UpdateBreakTypeAsync(id, Body<UpdateBreakTypeRequest>(new
		{
			break_type = new { location_id = location, break_name = "Lunch", expected_duration = "PT30M", is_paid = true, version = (int?)breakType.SelectToken("break_type.version") }
		})));
		Ok(await labor.DeleteBreakTypeAsync(id));

		var member = await Sandbox.TeamMemberAsync();
		var (start, end) = (Moment(-3), Moment(-1));
		var timecard = Get(await labor.CreateTimecardAsync(Body<CreateTimecardRequest>(new
		{
			idempotency_key = Key(),
			timecard = new { location_id = location, team_member_id = member, start_at = start, wage = new { title = "Barista", hourly_rate = Usd(2000) } }
		})), "timecard.id");

		Ok(await labor.RetrieveTimecardAsync(timecard));
		Ok(await labor.SearchTimecardsAsync(Body<SearchTimecardsRequest>(new { limit = 5 })));
		Ok(await labor.UpdateTimecardAsync(timecard, Body<UpdateTimecardRequest>(new
		{
			timecard = new { location_id = location, team_member_id = member, start_at = start, end_at = end, wage = new { title = "Barista", hourly_rate = Usd(2000) } }
		})));
		Ok(await labor.DeleteTimecardAsync(timecard));
	}

	[Test]
	public async Task ScheduledShift_IsDraftedChangedAndPublished()
	{
		var labor = Client.Labor;
		var location = await Sandbox.LocationAsync();
		var member = await Sandbox.TeamMemberAsync();
		var job = Get(await Client.Team.CreateJobAsync(Body<CreateJobRequest>(new { idempotency_key = Key(), job = new { title = Unique("job"), is_tip_eligible = false } })), "job.id");
		Ok(await Client.Team.UpdateWageSettingAsync(member, Body<UpdateWageSettingRequest>(new
		{
			wage_setting = new { job_assignments = new[] { new { job_id = job, pay_type = JobAssignmentPayType.Hourly, hourly_rate = Usd(2000) } } }
		})));

		async Task<JObject> Draft(int day) => Json(await labor.CreateScheduledShiftAsync(Body<CreateScheduledShiftRequest>(new
		{
			idempotency_key = Key(),
			scheduled_shift = new { draft_shift_details = new { location_id = location, team_member_id = member, job_id = job, start_at = Moment(24 * day), end_at = Moment(24 * day + 4) } }
		})));

		var shift = await Draft(2);
		var id = (string)shift.SelectToken("scheduled_shift.id")!;
		Ok(await labor.RetrieveScheduledShiftAsync(id));
		Ok(await labor.SearchScheduledShiftsAsync(Body<SearchScheduledShiftsRequest>(new { limit = 5 })));
		var updated = Json(await labor.UpdateScheduledShiftAsync(id, Body<UpdateScheduledShiftRequest>(new
		{
			scheduled_shift = new
			{
				version = (int)shift.SelectToken("scheduled_shift.version")!,
				draft_shift_details = new { location_id = location, team_member_id = member, job_id = job, start_at = Moment(48), end_at = Moment(53) }
			}
		})));
		Ok(await labor.PublishScheduledShiftAsync(id, Body<PublishScheduledShiftRequest>(new
		{
			idempotency_key = Key(),
			version = (int)updated.SelectToken("scheduled_shift.version")!,
			scheduled_shift_notification_audience = ScheduledShiftNotificationAudience.None
		})));

		var second = (string)(await Draft(3)).SelectToken("scheduled_shift.id")!;
		Ok(await labor.BulkPublishScheduledShiftsAsync(Body<BulkPublishScheduledShiftsRequest>(new
		{
			scheduled_shifts = new Dictionary<string, object> { [second] = new { } },
			scheduled_shift_notification_audience = ScheduledShiftNotificationAudience.None
		})));
	}

	[Test]
	public async Task WorkweekConfig_IsReadAndWritten()
	{
		var config = Json(await Client.Labor.ListWorkweekConfigsAsync()).SelectToken("workweek_configs[0]")!;

		Ok(await Client.Labor.UpdateWorkweekConfigAsync((string)config["id"]!, Body<UpdateWorkweekConfigRequest>(new
		{
			workweek_config = new { start_of_week = (string)config["start_of_week"]!, start_of_day_local_time = (string)config["start_of_day_local_time"]!, version = (int)config["version"]! }
		})));
	}
}
