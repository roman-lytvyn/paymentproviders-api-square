namespace PaymentProviders.Api.Square.Models;

/// <summary>Specifies the action for Square to take for processing the invoice. For example, email the invoice, charge a customer's card on file, or do nothing. DEPRECATED at version 2021-01-21. The corresponding <c>request_method</c> field is replaced by the <c>Invoice.delivery_method</c> and <c>InvoicePaymentRequest.automatic_payment_source</c> fields.</summary>
public static class InvoiceRequestMethod
{
    public const string Email = "EMAIL";

    public const string ChargeCardOnFile = "CHARGE_CARD_ON_FILE";

    public const string ShareManually = "SHARE_MANUALLY";

    public const string ChargeBankOnFile = "CHARGE_BANK_ON_FILE";

    public const string Sms = "SMS";

    public const string SmsChargeCardOnFile = "SMS_CHARGE_CARD_ON_FILE";

    public const string SmsChargeBankOnFile = "SMS_CHARGE_BANK_ON_FILE";
}
