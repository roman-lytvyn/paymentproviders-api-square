using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Information about a booking creator.</summary>
public class BookingCreatorDetails
{
    /// <summary>The seller-accessible type of the creator of the booking. See BookingCreatorDetailsCreatorType for possible values</summary>
    /// <seealso cref="BookingCreatorDetailsCreatorType"/>
    [JsonProperty("creator_type")]
    public string? CreatorType { get; set; }

    /// <summary>The ID of the team member who created the booking, when the booking creator is of the <c>TEAM_MEMBER</c> type. Access to this field requires seller-level permissions.</summary>
    [JsonProperty("team_member_id")]
    public string? TeamMemberId { get; set; }

    /// <summary>The ID of the customer who created the booking, when the booking creator is of the <c>CUSTOMER</c> type. Access to this field requires seller-level permissions.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }
}
