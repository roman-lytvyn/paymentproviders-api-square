using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents fraud risk information for the associated payment. When you take a payment through Square's Payments API (using the <c>CreatePayment</c> endpoint), Square evaluates it and assigns a risk level to the payment. Sellers can use this information to determine the course of action (for example, provide the goods/services or refund the payment).</summary>
public class RiskEvaluation
{
    /// <summary>The timestamp when payment risk was evaluated, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The risk level associated with the payment See RiskEvaluationRiskLevel for possible values</summary>
    /// <seealso cref="RiskEvaluationRiskLevel"/>
    [JsonProperty("risk_level")]
    public string? RiskLevel { get; set; }
}
