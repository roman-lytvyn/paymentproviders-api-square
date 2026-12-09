using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A record representing an individual team member for a business.</summary>
public class TeamMember
{
    /// <summary>The unique ID for the team member.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A second ID used to associate the team member with an entity in another system.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>Whether the team member is the owner of the Square account.</summary>
    [JsonProperty("is_owner")]
    public bool? IsOwner { get; set; }

    /// <summary>Describes the status of the team member. See TeamMemberStatus for possible values</summary>
    /// <seealso cref="TeamMemberStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The given name (that is, the first name) associated with the team member.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>The family name (that is, the last name) associated with the team member.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>The email address associated with the team member. After accepting the invitation from Square, only the team member can change this value.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The team member's phone number, in E.164 format. For example: +14155552671 - the country code is 1 for US +551155256325 - the country code is 55 for BR</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The timestamp when the team member was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the team member was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>Describes the team member's assigned locations.</summary>
    [JsonProperty("assigned_locations")]
    public TeamMemberAssignedLocations? AssignedLocations { get; set; }

    /// <summary>Information about the team member's overtime exemption status, job assignments, and compensation.</summary>
    [JsonProperty("wage_setting")]
    public WageSetting? WageSetting { get; set; }
}
