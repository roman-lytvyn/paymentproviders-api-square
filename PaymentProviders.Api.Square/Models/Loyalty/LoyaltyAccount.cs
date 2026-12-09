using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a loyalty account in a loyalty program. For more information, see Create and Retrieve Loyalty Accounts.</summary>
public class LoyaltyAccount
{
    /// <summary>The Square-assigned ID of the loyalty account.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The Square-assigned ID of the loyalty program to which the account belongs.</summary>
    [JsonProperty("program_id")]
    public string? ProgramId { get; set; }

    /// <summary>The available point balance in the loyalty account. If points are scheduled to expire, they are listed in the <c>expiring_point_deadlines</c> field. Your application should be able to handle loyalty accounts that have a negative point balance (<c>balance</c> is less than 0). This might occur if a seller makes a manual adjustment or as a result of a refund or exchange.</summary>
    [JsonProperty("balance")]
    public long? Balance { get; set; }

    /// <summary>The total points accrued during the lifetime of the account.</summary>
    [JsonProperty("lifetime_points")]
    public long? LifetimePoints { get; set; }

    /// <summary>The Square-assigned ID of the customer that is associated with the account.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The timestamp when the buyer joined the loyalty program, in RFC 3339 format. This field is used to display the Enrolled On or Member Since date in first-party Square products. If this field is not set in a <c>CreateLoyaltyAccount</c> request, Square populates it after the buyer's first action on their account (when <c>AccumulateLoyaltyPoints</c> or <c>CreateLoyaltyReward</c> is called). In first-party flows, Square populates the field when the buyer agrees to the terms of service on Square Point of Sale. If this field is set in a <c>CreateLoyaltyAccount</c> request, it is meant to be used when there is a loyalty migration from another system and into Square. In that case, the timestamp can reflect when the buyer originally enrolled in the previous system. It may represent a current or past date, but cannot be set in the future. Note: Setting this field in this scenario does not, by itself, impact the first-party enrollment flow on Square Point of Sale.</summary>
    [JsonProperty("enrolled_at")]
    public string? EnrolledAt { get; set; }

    /// <summary>The timestamp when the loyalty account was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the loyalty account was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The mapping that associates the loyalty account with a buyer. Currently, a loyalty account can only be mapped to a buyer by phone number. To create a loyalty account, you must specify the <c>mapping</c> field, with the buyer's phone number in the <c>phone_number</c> field.</summary>
    [JsonProperty("mapping")]
    public LoyaltyAccountMapping? Mapping { get; set; }

    /// <summary>The schedule for when points expire in the loyalty account balance. This field is present only if the account has points that are scheduled to expire. The total number of points in this field equals the number of points in the <c>balance</c> field.</summary>
    [JsonProperty("expiring_point_deadlines")]
    public List<LoyaltyAccountExpiringPointDeadline>? ExpiringPointDeadlines { get; set; }
}
