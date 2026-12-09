using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CalculateOrderRequest
{
    /// <summary>The order to be calculated. Expects the entire order, not a sparse update.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Identifies one or more loyalty reward tiers to apply during the order calculation. The discounts defined by the reward tiers are added to the order only to preview the effect of applying the specified rewards. The rewards do not correspond to actual redemptions; that is, no <c>reward</c>s are created. Therefore, the reward <c>id</c>s are random strings used only to reference the reward tier.</summary>
    [JsonProperty("proposed_rewards")]
    public List<OrderReward>? ProposedRewards { get; set; }
}
