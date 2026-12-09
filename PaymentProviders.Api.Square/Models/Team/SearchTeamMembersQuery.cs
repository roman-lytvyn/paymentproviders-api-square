using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the parameters in a search for <c>TeamMember</c> objects.</summary>
public class SearchTeamMembersQuery
{
    /// <summary>The options to filter by.</summary>
    [JsonProperty("filter")]
    public SearchTeamMembersFilter? Filter { get; set; }
}
