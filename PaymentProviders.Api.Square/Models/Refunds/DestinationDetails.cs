using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Details about a refund's destination.</summary>
public class DestinationDetails
{
    /// <summary>Details about a card refund. Only populated if the destination_type is <c>CARD</c>.</summary>
    [JsonProperty("card_details")]
    public DestinationDetailsCardRefundDetails? CardDetails { get; set; }

    /// <summary>Details about a cash refund. Only populated if the destination_type is <c>CASH</c>.</summary>
    [JsonProperty("cash_details")]
    public DestinationDetailsCashRefundDetails? CashDetails { get; set; }

    /// <summary>Details about an external refund. Only populated if the destination_type is <c>EXTERNAL</c>.</summary>
    [JsonProperty("external_details")]
    public DestinationDetailsExternalRefundDetails? ExternalDetails { get; set; }
}
