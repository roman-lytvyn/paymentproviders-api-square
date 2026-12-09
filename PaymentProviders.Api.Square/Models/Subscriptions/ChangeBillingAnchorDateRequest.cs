using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a request to the ChangeBillingAnchorDate endpoint.</summary>
public class ChangeBillingAnchorDateRequest
{
    /// <summary>The anchor day for the billing cycle.</summary>
    [JsonProperty("monthly_billing_anchor_date")]
    public long? MonthlyBillingAnchorDate { get; set; }

    /// <summary>The <c>YYYY-MM-DD</c>-formatted date when the scheduled <c>BILLING_ANCHOR_CHANGE</c> action takes place on the subscription. When this date is unspecified or falls within the current billing cycle, the billing anchor date is changed immediately.</summary>
    [JsonProperty("effective_date")]
    public string? EffectiveDate { get; set; }
}
