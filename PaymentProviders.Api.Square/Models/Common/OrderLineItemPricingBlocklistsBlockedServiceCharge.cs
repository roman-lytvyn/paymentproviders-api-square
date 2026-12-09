using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A service charge to block from applying to a line item. The service charge must be identified by either <c>service_charge_uid</c> or <c>service_charge_catalog_object_id</c>, but not both.</summary>
public class OrderLineItemPricingBlocklistsBlockedServiceCharge
{
    /// <summary>A unique ID of the <c>BlockedServiceCharge</c> within the order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the service charge that should be blocked. Use this field to block ad hoc service charges. For catalog service charges, use the <c>service_charge_catalog_object_id</c> field.</summary>
    [JsonProperty("service_charge_uid")]
    public string? ServiceChargeUid { get; set; }

    /// <summary>The <c>catalog_object_id</c> of the service charge that should be blocked. Use this field to block catalog service charges. For ad hoc service charges, use the <c>service_charge_uid</c> field.</summary>
    [JsonProperty("service_charge_catalog_object_id")]
    public string? ServiceChargeCatalogObjectId { get; set; }
}
