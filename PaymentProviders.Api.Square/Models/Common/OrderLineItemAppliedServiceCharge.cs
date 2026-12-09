using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class OrderLineItemAppliedServiceCharge
{
    /// <summary>A unique ID that identifies the applied service charge only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the service charge that the applied service charge represents. It must reference a service charge present in the <c>order.service_charges</c> field. This field is immutable. To change which service charges apply to a line item, delete and add a new <c>OrderLineItemAppliedServiceCharge</c>.</summary>
    [JsonProperty("service_charge_uid")]
    public string? ServiceChargeUid { get; set; }

    /// <summary>The amount of money applied by the service charge to the line item.</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }
}
