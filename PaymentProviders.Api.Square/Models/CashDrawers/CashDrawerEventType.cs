namespace PaymentProviders.Api.Square.Models;

/// <summary>The types of events on a CashDrawerShift. Each event type represents an employee action on the actual cash drawer represented by a CashDrawerShift.</summary>
public static class CashDrawerEventType
{
    public const string NoSale = "NO_SALE";

    public const string CashTenderPayment = "CASH_TENDER_PAYMENT";

    public const string OtherTenderPayment = "OTHER_TENDER_PAYMENT";

    public const string CashTenderCancelledPayment = "CASH_TENDER_CANCELLED_PAYMENT";

    public const string OtherTenderCancelledPayment = "OTHER_TENDER_CANCELLED_PAYMENT";

    public const string CashTenderRefund = "CASH_TENDER_REFUND";

    public const string OtherTenderRefund = "OTHER_TENDER_REFUND";

    public const string PaidIn = "PAID_IN";

    public const string PaidOut = "PAID_OUT";
}
