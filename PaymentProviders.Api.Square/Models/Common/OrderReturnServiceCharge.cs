using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the service charge applied to the original order.</summary>
public class OrderReturnServiceCharge
{
    /// <summary>A unique ID that identifies the return service charge only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The service charge <c>uid</c> from the order containing the original service charge. <c>source_service_charge_uid</c> is <c>null</c> for unlinked returns.</summary>
    [JsonProperty("source_service_charge_uid")]
    public string? SourceServiceChargeUid { get; set; }

    /// <summary>The name of the service charge.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The catalog object ID of the associated OrderServiceCharge.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The version of the catalog object that this service charge references.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }

    /// <summary>The percentage of the service charge, as a string representation of a decimal number. For example, a value of <c>"7.25"</c> corresponds to a percentage of 7.25%. Either <c>percentage</c> or <c>amount_money</c> should be set, but not both.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>The amount of a non-percentage-based service charge. Either <c>percentage</c> or <c>amount_money</c> should be set, but not both.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The amount of money applied to the order by the service charge, including any inclusive tax amounts, as calculated by Square. - For fixed-amount service charges, <c>applied_money</c> is equal to <c>amount_money</c>. - For percentage-based service charges, <c>applied_money</c> is the money calculated using the percentage.</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }

    /// <summary>The total amount of money to collect for the service charge. __NOTE__: If an inclusive tax is applied to the service charge, <c>total_money</c> does not equal <c>applied_money</c> plus <c>total_tax_money</c> because the inclusive tax amount is already included in both <c>applied_money</c> and <c>total_tax_money</c>.</summary>
    [JsonProperty("total_money")]
    public Money? TotalMoney { get; set; }

    /// <summary>The total amount of tax money to collect for the service charge.</summary>
    [JsonProperty("total_tax_money")]
    public Money? TotalTaxMoney { get; set; }

    /// <summary>The calculation phase after which to apply the service charge. See OrderServiceChargeCalculationPhase for possible values</summary>
    /// <seealso cref="OrderServiceChargeCalculationPhase"/>
    [JsonProperty("calculation_phase")]
    public string? CalculationPhase { get; set; }

    /// <summary>Indicates whether the surcharge can be taxed. Service charges calculated in the <c>TOTAL_PHASE</c> cannot be marked as taxable.</summary>
    [JsonProperty("taxable")]
    public bool? Taxable { get; set; }

    /// <summary>The list of references to <c>OrderReturnTax</c> entities applied to the <c>OrderReturnServiceCharge</c>. Each <c>OrderLineItemAppliedTax</c> has a <c>tax_uid</c> that references the <c>uid</c> of a top-level <c>OrderReturnTax</c> that is being applied to the <c>OrderReturnServiceCharge</c>. On reads, the applied amount is populated.</summary>
    [JsonProperty("applied_taxes")]
    public List<OrderLineItemAppliedTax>? AppliedTaxes { get; set; }

    /// <summary>Indicates whether the service charge will be treated as a value-holding line item or apportioned toward a line item. See OrderServiceChargeTreatmentType for possible values</summary>
    /// <seealso cref="OrderServiceChargeTreatmentType"/>
    [JsonProperty("treatment_type")]
    public string? TreatmentType { get; set; }

    /// <summary>Indicates the level at which the apportioned service charge applies. For <c>ORDER</c> scoped service charges, Square generates references in <c>applied_service_charges</c> on all order line items that do not have them. For <c>LINE_ITEM</c> scoped service charges, the service charge only applies to line items with a service charge reference in their <c>applied_service_charges</c> field. This field is immutable. To change the scope of an apportioned service charge, you must delete the apportioned service charge and re-add it as a new apportioned service charge. See OrderServiceChargeScope for possible values</summary>
    /// <seealso cref="OrderServiceChargeScope"/>
    [JsonProperty("scope")]
    public string? Scope { get; set; }

    /// <summary>The type of the service charge. See OrderServiceChargeType for possible values</summary>
    /// <seealso cref="OrderServiceChargeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
