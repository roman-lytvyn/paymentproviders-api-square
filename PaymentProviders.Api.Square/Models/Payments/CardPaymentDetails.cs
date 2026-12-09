using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Reflects the current status of a card payment. Contains only non-confidential information.</summary>
public class CardPaymentDetails
{
    /// <summary>The card payment's current state. The state can be AUTHORIZED, CAPTURED, VOIDED, or FAILED.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The credit card's non-confidential details.</summary>
    [JsonProperty("card")]
    public Card? Card { get; set; }

    /// <summary>The method used to enter the card's details for the payment. The method can be <c>KEYED</c>, <c>SWIPED</c>, <c>EMV</c>, <c>ON_FILE</c>, or <c>CONTACTLESS</c>.</summary>
    [JsonProperty("entry_method")]
    public string? EntryMethod { get; set; }

    /// <summary>The status code returned from the Card Verification Value (CVV) check. The code can be <c>CVV_ACCEPTED</c>, <c>CVV_REJECTED</c>, or <c>CVV_NOT_CHECKED</c>.</summary>
    [JsonProperty("cvv_status")]
    public string? CvvStatus { get; set; }

    /// <summary>The status code returned from the Address Verification System (AVS) check. The code can be <c>AVS_ACCEPTED</c>, <c>AVS_REJECTED</c>, or <c>AVS_NOT_CHECKED</c>.</summary>
    [JsonProperty("avs_status")]
    public string? AvsStatus { get; set; }

    /// <summary>The status code returned by the card issuer that describes the payment's authorization status.</summary>
    [JsonProperty("auth_result_code")]
    public string? AuthResultCode { get; set; }

    /// <summary>For EMV payments, the application ID identifies the EMV application used for the payment.</summary>
    [JsonProperty("application_identifier")]
    public string? ApplicationIdentifier { get; set; }

    /// <summary>For EMV payments, the human-readable name of the EMV application used for the payment.</summary>
    [JsonProperty("application_name")]
    public string? ApplicationName { get; set; }

    /// <summary>For EMV payments, the cryptogram generated for the payment.</summary>
    [JsonProperty("application_cryptogram")]
    public string? ApplicationCryptogram { get; set; }

    /// <summary>For EMV payments, the method used to verify the cardholder's identity. The method can be <c>PIN</c>, <c>SIGNATURE</c>, <c>PIN_AND_SIGNATURE</c>, <c>ON_DEVICE</c>, or <c>NONE</c>.</summary>
    [JsonProperty("verification_method")]
    public string? VerificationMethod { get; set; }

    /// <summary>For EMV payments, the results of the cardholder verification. The result can be <c>SUCCESS</c>, <c>FAILURE</c>, or <c>UNKNOWN</c>.</summary>
    [JsonProperty("verification_results")]
    public string? VerificationResults { get; set; }

    /// <summary>The statement description sent to the card networks. Note: The actual statement description varies and is likely to be truncated and appended with additional information on a per issuer basis.</summary>
    [JsonProperty("statement_description")]
    public string? StatementDescription { get; set; }

    /// <summary>__Deprecated__: Use <c>Payment.device_details</c> instead. Details about the device that took the payment.</summary>
    [JsonProperty("device_details")]
    public DeviceDetails? DeviceDetails { get; set; }

    /// <summary>The timeline for card payments.</summary>
    [JsonProperty("card_payment_timeline")]
    public CardPaymentTimeline? CardPaymentTimeline { get; set; }

    /// <summary>Whether the card must be physically present for the payment to be refunded. If set to <c>true</c>, the card must be present.</summary>
    [JsonProperty("refund_requires_card_presence")]
    public bool? RefundRequiresCardPresence { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Additional information about a card_surcharge on the payment.</summary>
    [JsonProperty("applied_card_surcharge_details")]
    public CardSurchargeDetails? AppliedCardSurchargeDetails { get; set; }

    /// <summary>The type of digital wallet used for this card payment, if applicable. Currently only populated for in-person Apple Pay payments. Detection has no false positives but may have false negatives (some Apple Pay payments may not be detected). For payments with <c>source_type</c> of <c>WALLET</c>, see <c>DigitalWalletDetails</c> instead. Values: <c>APPLE_PAY</c></summary>
    [JsonProperty("wallet_type")]
    public string? WalletType { get; set; }
}
