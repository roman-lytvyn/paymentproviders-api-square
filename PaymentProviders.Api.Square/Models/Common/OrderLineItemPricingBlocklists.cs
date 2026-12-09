using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes pricing adjustments that are blocked from automatic application to a line item. For more information, see Apply Taxes and Discounts.</summary>
public class OrderLineItemPricingBlocklists
{
    /// <summary>A list of discounts blocked from applying to the line item. Discounts can be blocked by the <c>discount_uid</c> (for ad hoc discounts) or the <c>discount_catalog_object_id</c> (for catalog discounts).</summary>
    [JsonProperty("blocked_discounts")]
    public List<OrderLineItemPricingBlocklistsBlockedDiscount>? BlockedDiscounts { get; set; }

    /// <summary>A list of taxes blocked from applying to the line item. Taxes can be blocked by the <c>tax_uid</c> (for ad hoc taxes) or the <c>tax_catalog_object_id</c> (for catalog taxes).</summary>
    [JsonProperty("blocked_taxes")]
    public List<OrderLineItemPricingBlocklistsBlockedTax>? BlockedTaxes { get; set; }

    /// <summary>A list of service charges blocked from applying to the line item. Service charges can be blocked by the <c>service_charge_uid</c> (for ad hoc service charges) or the <c>service_charge_catalog_object_id</c> (for catalog service charges).</summary>
    [JsonProperty("blocked_service_charges")]
    public List<OrderLineItemPricingBlocklistsBlockedServiceCharge>? BlockedServiceCharges { get; set; }
}
