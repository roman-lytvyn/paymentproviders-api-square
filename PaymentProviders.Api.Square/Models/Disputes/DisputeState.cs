namespace PaymentProviders.Api.Square.Models;

/// <summary>The list of possible dispute states.</summary>
public static class DisputeState
{
    public const string InquiryEvidenceRequired = "INQUIRY_EVIDENCE_REQUIRED";

    public const string InquiryProcessing = "INQUIRY_PROCESSING";

    public const string InquiryClosed = "INQUIRY_CLOSED";

    public const string EvidenceRequired = "EVIDENCE_REQUIRED";

    public const string Processing = "PROCESSING";

    public const string Won = "WON";

    public const string Lost = "LOST";

    public const string Accepted = "ACCEPTED";
}
