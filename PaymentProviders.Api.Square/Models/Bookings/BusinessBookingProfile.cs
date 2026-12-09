using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A seller's business booking profile, including booking policy, appointment settings, etc.</summary>
public class BusinessBookingProfile
{
    /// <summary>The ID of the seller, obtainable using the Merchants API.</summary>
    [JsonProperty("seller_id")]
    public string? SellerId { get; set; }

    /// <summary>The RFC 3339 timestamp specifying the booking's creation time.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>Indicates whether the seller is open for booking.</summary>
    [JsonProperty("booking_enabled")]
    public bool? BookingEnabled { get; set; }

    /// <summary>The choice of customer's time zone information of a booking. The Square online booking site and all notifications to customers uses either the seller location’s time zone or the time zone the customer chooses at booking. See BusinessBookingProfileCustomerTimezoneChoice for possible values</summary>
    /// <seealso cref="BusinessBookingProfileCustomerTimezoneChoice"/>
    [JsonProperty("customer_timezone_choice")]
    public string? CustomerTimezoneChoice { get; set; }

    /// <summary>The policy for the seller to automatically accept booking requests (<c>ACCEPT_ALL</c>) or not (<c>REQUIRES_ACCEPTANCE</c>). See BusinessBookingProfileBookingPolicy for possible values</summary>
    /// <seealso cref="BusinessBookingProfileBookingPolicy"/>
    [JsonProperty("booking_policy")]
    public string? BookingPolicy { get; set; }

    /// <summary>Indicates whether customers can cancel or reschedule their own bookings (<c>true</c>) or not (<c>false</c>).</summary>
    [JsonProperty("allow_user_cancel")]
    public bool? AllowUserCancel { get; set; }

    /// <summary>Settings for appointment-type bookings.</summary>
    [JsonProperty("business_appointment_settings")]
    public BusinessAppointmentSettings? BusinessAppointmentSettings { get; set; }

    /// <summary>Indicates whether the seller's subscription to Square Appointments supports creating, updating or canceling an appointment through the API (<c>true</c>) or not (<c>false</c>) using seller permission.</summary>
    [JsonProperty("support_seller_level_writes")]
    public bool? SupportSellerLevelWrites { get; set; }
}
