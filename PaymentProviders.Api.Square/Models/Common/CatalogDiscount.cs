using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A discount applicable to items.</summary>
public class CatalogDiscount
{
    /// <summary>The discount name. This is a searchable attribute for use in applicable query filters, and its value length is of Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Indicates whether the discount is a fixed amount or percentage, or entered at the time of sale. See CatalogDiscountType for possible values</summary>
    /// <seealso cref="CatalogDiscountType"/>
    [JsonProperty("discount_type")]
    public string? DiscountType { get; set; }

    /// <summary>The percentage of the discount as a string representation of a decimal number, using a <c>.</c> as the decimal separator and without a <c>%</c> sign. A value of <c>7.5</c> corresponds to <c>7.5%</c>. Specify a percentage of <c>0</c> if <c>discount_type</c> is <c>VARIABLE_PERCENTAGE</c>. Do not use this field for amount-based or variable discounts.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>The amount of the discount. Specify an amount of <c>0</c> if <c>discount_type</c> is <c>VARIABLE_AMOUNT</c>. Do not use this field for percentage-based or variable discounts.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>Indicates whether a mobile staff member needs to enter their PIN to apply the discount to a payment in the Square Point of Sale app.</summary>
    [JsonProperty("pin_required")]
    public bool? PinRequired { get; set; }

    /// <summary>The color of the discount display label in the Square Point of Sale app. This must be a valid hex color code.</summary>
    [JsonProperty("label_color")]
    public string? LabelColor { get; set; }

    /// <summary>Indicates whether this discount should reduce the price used to calculate tax. Most discounts should use <c>MODIFY_TAX_BASIS</c>. However, in some circumstances taxes must be calculated based on an item's price, ignoring a particular discount. For example, in many US jurisdictions, a manufacturer coupon or instant rebate reduces the price a customer pays but does not reduce the sale price used to calculate how much sales tax is due. In this case, the discount representing that manufacturer coupon should have <c>DO_NOT_MODIFY_TAX_BASIS</c> for this field. If you are unsure whether you need to use this field, consult your tax professional. See CatalogDiscountModifyTaxBasis for possible values</summary>
    /// <seealso cref="CatalogDiscountModifyTaxBasis"/>
    [JsonProperty("modify_tax_basis")]
    public string? ModifyTaxBasis { get; set; }

    /// <summary>For a percentage discount, the maximum absolute value of the discount. For example, if a 50% discount has a <c>maximum_amount_money</c> of $20, a $100 purchase will yield a $20 discount, not a $50 discount.</summary>
    [JsonProperty("maximum_amount_money")]
    public Money? MaximumAmountMoney { get; set; }
}
