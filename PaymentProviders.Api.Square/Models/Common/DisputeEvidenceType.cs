namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of the dispute evidence.</summary>
public static class DisputeEvidenceType
{
    public const string GenericEvidence = "GENERIC_EVIDENCE";

    public const string OnlineOrAppAccessLog = "ONLINE_OR_APP_ACCESS_LOG";

    public const string AuthorizationDocumentation = "AUTHORIZATION_DOCUMENTATION";

    public const string CancellationOrRefundDocumentation = "CANCELLATION_OR_REFUND_DOCUMENTATION";

    public const string CardholderCommunication = "CARDHOLDER_COMMUNICATION";

    public const string CardholderInformation = "CARDHOLDER_INFORMATION";

    public const string PurchaseAcknowledgement = "PURCHASE_ACKNOWLEDGEMENT";

    public const string DuplicateChargeDocumentation = "DUPLICATE_CHARGE_DOCUMENTATION";

    public const string ProductOrServiceDescription = "PRODUCT_OR_SERVICE_DESCRIPTION";

    public const string Receipt = "RECEIPT";

    public const string ServiceReceivedDocumentation = "SERVICE_RECEIVED_DOCUMENTATION";

    public const string ProofOfDeliveryDocumentation = "PROOF_OF_DELIVERY_DOCUMENTATION";

    public const string RelatedTransactionDocumentation = "RELATED_TRANSACTION_DOCUMENTATION";

    public const string RebuttalExplanation = "REBUTTAL_EXPLANATION";

    public const string TrackingNumber = "TRACKING_NUMBER";
}
