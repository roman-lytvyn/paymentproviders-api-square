using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The service appointment settings, including where and how the service is provided.</summary>
public class BusinessAppointmentSettings
{
    /// <summary>Types of the location allowed for bookings. See BusinessAppointmentSettingsBookingLocationType for possible values</summary>
    /// <seealso cref="BusinessAppointmentSettingsBookingLocationType"/>
    [JsonProperty("location_types")]
    public List<string>? LocationTypes { get; set; }

    /// <summary>The time unit of the service duration for bookings. See BusinessAppointmentSettingsAlignmentTime for possible values</summary>
    /// <seealso cref="BusinessAppointmentSettingsAlignmentTime"/>
    [JsonProperty("alignment_time")]
    public string? AlignmentTime { get; set; }

    /// <summary>The minimum lead time in seconds before a service can be booked. A booking must be created at least this amount of time before its starting time.</summary>
    [JsonProperty("min_booking_lead_time_seconds")]
    public long? MinBookingLeadTimeSeconds { get; set; }

    /// <summary>The maximum lead time in seconds before a service can be booked. A booking must be created at most this amount of time before its starting time.</summary>
    [JsonProperty("max_booking_lead_time_seconds")]
    public long? MaxBookingLeadTimeSeconds { get; set; }

    /// <summary>Indicates whether a customer can choose from all available time slots and have a staff member assigned automatically (<c>true</c>) or not (<c>false</c>).</summary>
    [JsonProperty("any_team_member_booking_enabled")]
    public bool? AnyTeamMemberBookingEnabled { get; set; }

    /// <summary>Indicates whether a customer can book multiple services in a single online booking.</summary>
    [JsonProperty("multiple_service_booking_enabled")]
    public bool? MultipleServiceBookingEnabled { get; set; }

    /// <summary>Indicates whether the daily appointment limit applies to team members or to business locations. See BusinessAppointmentSettingsMaxAppointmentsPerDayLimitType for possible values</summary>
    /// <seealso cref="BusinessAppointmentSettingsMaxAppointmentsPerDayLimitType"/>
    [JsonProperty("max_appointments_per_day_limit_type")]
    public string? MaxAppointmentsPerDayLimitType { get; set; }

    /// <summary>The maximum number of daily appointments per team member or per location.</summary>
    [JsonProperty("max_appointments_per_day_limit")]
    public long? MaxAppointmentsPerDayLimit { get; set; }

    /// <summary>The cut-off time in seconds for allowing clients to cancel or reschedule an appointment.</summary>
    [JsonProperty("cancellation_window_seconds")]
    public long? CancellationWindowSeconds { get; set; }

    /// <summary>The flat-fee amount charged for a no-show booking.</summary>
    [JsonProperty("cancellation_fee_money")]
    public Money? CancellationFeeMoney { get; set; }

    /// <summary>The cancellation policy adopted by the seller. See BusinessAppointmentSettingsCancellationPolicy for possible values</summary>
    /// <seealso cref="BusinessAppointmentSettingsCancellationPolicy"/>
    [JsonProperty("cancellation_policy")]
    public string? CancellationPolicy { get; set; }

    /// <summary>The free-form text of the seller's cancellation policy.</summary>
    [JsonProperty("cancellation_policy_text")]
    public string? CancellationPolicyText { get; set; }

    /// <summary>Indicates whether customers has an assigned staff member (<c>true</c>) or can select s staff member of their choice (<c>false</c>).</summary>
    [JsonProperty("skip_booking_flow_staff_selection")]
    public bool? SkipBookingFlowStaffSelection { get; set; }
}
