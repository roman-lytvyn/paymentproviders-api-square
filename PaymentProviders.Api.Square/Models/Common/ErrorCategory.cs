namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates which high-level category of error has occurred during a request to the Connect API.</summary>
public static class ErrorCategory
{
    public const string ApiError = "API_ERROR";

    public const string AuthenticationError = "AUTHENTICATION_ERROR";

    public const string InvalidRequestError = "INVALID_REQUEST_ERROR";

    public const string RateLimitError = "RATE_LIMIT_ERROR";

    public const string PaymentMethodError = "PAYMENT_METHOD_ERROR";

    public const string RefundError = "REFUND_ERROR";

    public const string MerchantSubscriptionError = "MERCHANT_SUBSCRIPTION_ERROR";

    public const string ExternalVendorError = "EXTERNAL_VENDOR_ERROR";
}
