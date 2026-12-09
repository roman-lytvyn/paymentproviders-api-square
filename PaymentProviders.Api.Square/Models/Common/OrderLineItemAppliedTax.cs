using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an applied portion of a tax to a line item in an order. Order-scoped taxes automatically include the applied taxes in each line item. Line item taxes must be referenced from any applicable line items. The corresponding applied money is automatically computed, based on the set of participating line items.</summary>
public class OrderLineItemAppliedTax
{
    /// <summary>A unique ID that identifies the applied tax only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the tax for which this applied tax represents. It must reference a tax present in the <c>order.taxes</c> field. This field is immutable. To change which taxes apply to a line item, delete and add a new <c>OrderLineItemAppliedTax</c>.</summary>
    [JsonProperty("tax_uid")]
    public string? TaxUid { get; set; }

    /// <summary>The amount of money applied by the tax to the line item.</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }

    /// <summary>Indicates whether the tax was automatically applied to the order based on the catalog configuration. For an example, see Automatically Apply Taxes to an Order.</summary>
    [JsonProperty("auto_applied")]
    public bool? AutoApplied { get; set; }
}
