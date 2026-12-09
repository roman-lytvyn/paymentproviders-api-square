namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the specific error that occurred during a request to a Square API.</summary>
public static class ErrorCode
{
    public const string InternalServerError = "INTERNAL_SERVER_ERROR";

    public const string Unauthorized = "UNAUTHORIZED";

    public const string AccessTokenExpired = "ACCESS_TOKEN_EXPIRED";

    public const string AccessTokenRevoked = "ACCESS_TOKEN_REVOKED";

    public const string ClientDisabled = "CLIENT_DISABLED";

    public const string Forbidden = "FORBIDDEN";

    public const string InsufficientScopes = "INSUFFICIENT_SCOPES";

    public const string ApplicationDisabled = "APPLICATION_DISABLED";

    public const string V1Application = "V1_APPLICATION";

    public const string V1AccessToken = "V1_ACCESS_TOKEN";

    public const string CardProcessingNotEnabled = "CARD_PROCESSING_NOT_ENABLED";

    public const string MerchantSubscriptionNotFound = "MERCHANT_SUBSCRIPTION_NOT_FOUND";

    public const string BadRequest = "BAD_REQUEST";

    public const string MissingRequiredParameter = "MISSING_REQUIRED_PARAMETER";

    public const string IncorrectType = "INCORRECT_TYPE";

    public const string InvalidTime = "INVALID_TIME";

    public const string InvalidTimeRange = "INVALID_TIME_RANGE";

    public const string InvalidValue = "INVALID_VALUE";

    public const string InvalidCursor = "INVALID_CURSOR";

    public const string UnknownQueryParameter = "UNKNOWN_QUERY_PARAMETER";

    public const string ConflictingParameters = "CONFLICTING_PARAMETERS";

    public const string ExpectedJsonBody = "EXPECTED_JSON_BODY";

    public const string InvalidSortOrder = "INVALID_SORT_ORDER";

    public const string ValueRegexMismatch = "VALUE_REGEX_MISMATCH";

    public const string ValueTooShort = "VALUE_TOO_SHORT";

    public const string ValueTooLong = "VALUE_TOO_LONG";

    public const string ValueTooLow = "VALUE_TOO_LOW";

    public const string ValueTooHigh = "VALUE_TOO_HIGH";

    public const string ValueEmpty = "VALUE_EMPTY";

    public const string ArrayLengthTooLong = "ARRAY_LENGTH_TOO_LONG";

    public const string ArrayLengthTooShort = "ARRAY_LENGTH_TOO_SHORT";

    public const string ArrayEmpty = "ARRAY_EMPTY";

    public const string ExpectedBoolean = "EXPECTED_BOOLEAN";

    public const string ExpectedInteger = "EXPECTED_INTEGER";

    public const string ExpectedFloat = "EXPECTED_FLOAT";

    public const string ExpectedString = "EXPECTED_STRING";

    public const string ExpectedObject = "EXPECTED_OBJECT";

    public const string ExpectedArray = "EXPECTED_ARRAY";

    public const string ExpectedMap = "EXPECTED_MAP";

    public const string ExpectedBase64EncodedByteArray = "EXPECTED_BASE64_ENCODED_BYTE_ARRAY";

    public const string InvalidArrayValue = "INVALID_ARRAY_VALUE";

    public const string InvalidEnumValue = "INVALID_ENUM_VALUE";

    public const string InvalidContentType = "INVALID_CONTENT_TYPE";

    public const string InvalidFormValue = "INVALID_FORM_VALUE";

    public const string CustomerNotFound = "CUSTOMER_NOT_FOUND";

    public const string OneInstrumentExpected = "ONE_INSTRUMENT_EXPECTED";

    public const string NoFieldsSet = "NO_FIELDS_SET";

    public const string TooManyMapEntries = "TOO_MANY_MAP_ENTRIES";

    public const string MapKeyLengthTooShort = "MAP_KEY_LENGTH_TOO_SHORT";

    public const string MapKeyLengthTooLong = "MAP_KEY_LENGTH_TOO_LONG";

    public const string CustomerMissingName = "CUSTOMER_MISSING_NAME";

    public const string CustomerMissingEmail = "CUSTOMER_MISSING_EMAIL";

    public const string InvalidPauseLength = "INVALID_PAUSE_LENGTH";

    public const string InvalidDate = "INVALID_DATE";

    public const string UnsupportedCountry = "UNSUPPORTED_COUNTRY";

    public const string UnsupportedCurrency = "UNSUPPORTED_CURRENCY";

    public const string AppleTtpPinToken = "APPLE_TTP_PIN_TOKEN";

    public const string CardExpired = "CARD_EXPIRED";

    public const string InvalidExpiration = "INVALID_EXPIRATION";

    public const string InvalidExpirationYear = "INVALID_EXPIRATION_YEAR";

    public const string InvalidExpirationDate = "INVALID_EXPIRATION_DATE";

    public const string UnsupportedCardBrand = "UNSUPPORTED_CARD_BRAND";

    public const string UnsupportedEntryMethod = "UNSUPPORTED_ENTRY_METHOD";

    public const string InvalidEncryptedCard = "INVALID_ENCRYPTED_CARD";

    public const string InvalidCard = "INVALID_CARD";

    public const string PaymentAmountMismatch = "PAYMENT_AMOUNT_MISMATCH";

    public const string GenericDecline = "GENERIC_DECLINE";

    public const string CvvFailure = "CVV_FAILURE";

    public const string AddressVerificationFailure = "ADDRESS_VERIFICATION_FAILURE";

    public const string InvalidAccount = "INVALID_ACCOUNT";

    public const string CurrencyMismatch = "CURRENCY_MISMATCH";

    public const string InsufficientFunds = "INSUFFICIENT_FUNDS";

    public const string InsufficientPermissions = "INSUFFICIENT_PERMISSIONS";

    public const string CardholderInsufficientPermissions = "CARDHOLDER_INSUFFICIENT_PERMISSIONS";

    public const string InvalidLocation = "INVALID_LOCATION";

    public const string TransactionLimit = "TRANSACTION_LIMIT";

    public const string VoiceFailure = "VOICE_FAILURE";

    public const string PanFailure = "PAN_FAILURE";

    public const string ExpirationFailure = "EXPIRATION_FAILURE";

    public const string CardNotSupported = "CARD_NOT_SUPPORTED";

    public const string ReaderDeclined = "READER_DECLINED";

    public const string InvalidPin = "INVALID_PIN";

    public const string MissingPin = "MISSING_PIN";

    public const string MissingAccountType = "MISSING_ACCOUNT_TYPE";

    public const string InvalidPostalCode = "INVALID_POSTAL_CODE";

    public const string InvalidFees = "INVALID_FEES";

    public const string ManuallyEnteredPaymentNotSupported = "MANUALLY_ENTERED_PAYMENT_NOT_SUPPORTED";

    public const string PaymentLimitExceeded = "PAYMENT_LIMIT_EXCEEDED";

    public const string GiftCardAvailableAmount = "GIFT_CARD_AVAILABLE_AMOUNT";

    public const string AccountUnusable = "ACCOUNT_UNUSABLE";

    public const string BuyerRefusedPayment = "BUYER_REFUSED_PAYMENT";

    public const string DelayedTransactionExpired = "DELAYED_TRANSACTION_EXPIRED";

    public const string DelayedTransactionCanceled = "DELAYED_TRANSACTION_CANCELED";

    public const string DelayedTransactionCaptured = "DELAYED_TRANSACTION_CAPTURED";

    public const string DelayedTransactionFailed = "DELAYED_TRANSACTION_FAILED";

    public const string CardTokenExpired = "CARD_TOKEN_EXPIRED";

    public const string CardTokenUsed = "CARD_TOKEN_USED";

    public const string AmountTooHigh = "AMOUNT_TOO_HIGH";

    public const string AmountTooLow = "AMOUNT_TOO_LOW";

    public const string UnsupportedInstrumentType = "UNSUPPORTED_INSTRUMENT_TYPE";

    public const string RefundAmountInvalid = "REFUND_AMOUNT_INVALID";

    public const string RefundAlreadyPending = "REFUND_ALREADY_PENDING";

    public const string PaymentNotRefundable = "PAYMENT_NOT_REFUNDABLE";

    public const string PaymentNotRefundableDueToDispute = "PAYMENT_NOT_REFUNDABLE_DUE_TO_DISPUTE";

    public const string RefundErrorPaymentNeedsCompletion = "REFUND_ERROR_PAYMENT_NEEDS_COMPLETION";

    public const string RefundDeclined = "REFUND_DECLINED";

    public const string InsufficientPermissionsForRefund = "INSUFFICIENT_PERMISSIONS_FOR_REFUND";

    public const string InvalidCardData = "INVALID_CARD_DATA";

    public const string SourceUsed = "SOURCE_USED";

    public const string SourceExpired = "SOURCE_EXPIRED";

    public const string UnsupportedLoyaltyRewardTier = "UNSUPPORTED_LOYALTY_REWARD_TIER";

    public const string LocationMismatch = "LOCATION_MISMATCH";

    public const string OrderUnpaidNotReturnable = "ORDER_UNPAID_NOT_RETURNABLE";

    public const string PartialPaymentDelayCaptureNotSupported = "PARTIAL_PAYMENT_DELAY_CAPTURE_NOT_SUPPORTED";

    public const string IdempotencyKeyReused = "IDEMPOTENCY_KEY_REUSED";

    public const string UnexpectedValue = "UNEXPECTED_VALUE";

    public const string SandboxNotSupported = "SANDBOX_NOT_SUPPORTED";

    public const string InvalidEmailAddress = "INVALID_EMAIL_ADDRESS";

    public const string InvalidPhoneNumber = "INVALID_PHONE_NUMBER";

    public const string CheckoutExpired = "CHECKOUT_EXPIRED";

    public const string BadCertificate = "BAD_CERTIFICATE";

    public const string InvalidSquareVersionFormat = "INVALID_SQUARE_VERSION_FORMAT";

    public const string ApiVersionIncompatible = "API_VERSION_INCOMPATIBLE";

    public const string CardPresenceRequired = "CARD_PRESENCE_REQUIRED";

    public const string UnsupportedSourceType = "UNSUPPORTED_SOURCE_TYPE";

    public const string CardMismatch = "CARD_MISMATCH";

    public const string PlaidError = "PLAID_ERROR";

    public const string PlaidErrorItemLoginRequired = "PLAID_ERROR_ITEM_LOGIN_REQUIRED";

    public const string PlaidErrorRateLimit = "PLAID_ERROR_RATE_LIMIT";

    public const string PlaidErrorInvalidAccessToken = "PLAID_ERROR_INVALID_ACCESS_TOKEN";

    public const string PlaidErrorInvalidAccountId = "PLAID_ERROR_INVALID_ACCOUNT_ID";

    public const string PlaidErrorNoAccounts = "PLAID_ERROR_NO_ACCOUNTS";

    public const string PlaidErrorItemNotFound = "PLAID_ERROR_ITEM_NOT_FOUND";

    public const string PlaidErrorInsufficientCredentials = "PLAID_ERROR_INSUFFICIENT_CREDENTIALS";

    public const string PlaidErrorItemNotSupported = "PLAID_ERROR_ITEM_NOT_SUPPORTED";

    public const string PlaidErrorProductNotReady = "PLAID_ERROR_PRODUCT_NOT_READY";

    public const string PaymentSourceNotEnabledForTarget = "PAYMENT_SOURCE_NOT_ENABLED_FOR_TARGET";

    public const string CardDeclined = "CARD_DECLINED";

    public const string VerifyCvvFailure = "VERIFY_CVV_FAILURE";

    public const string VerifyAvsFailure = "VERIFY_AVS_FAILURE";

    public const string CardDeclinedCallIssuer = "CARD_DECLINED_CALL_ISSUER";

    public const string CardDeclinedVerificationRequired = "CARD_DECLINED_VERIFICATION_REQUIRED";

    public const string BadExpiration = "BAD_EXPIRATION";

    public const string ChipInsertionRequired = "CHIP_INSERTION_REQUIRED";

    public const string AllowablePinTriesExceeded = "ALLOWABLE_PIN_TRIES_EXCEEDED";

    public const string ReservationDeclined = "RESERVATION_DECLINED";

    public const string UnknownBodyParameter = "UNKNOWN_BODY_PARAMETER";

    public const string CartIneligibleForEbt = "CART_INELIGIBLE_FOR_EBT";

    public const string NotFound = "NOT_FOUND";

    public const string ApplePaymentProcessingCertificateHashNotFound = "APPLE_PAYMENT_PROCESSING_CERTIFICATE_HASH_NOT_FOUND";

    public const string MethodNotAllowed = "METHOD_NOT_ALLOWED";

    public const string NotAcceptable = "NOT_ACCEPTABLE";

    public const string RequestTimeout = "REQUEST_TIMEOUT";

    public const string Conflict = "CONFLICT";

    public const string Gone = "GONE";

    public const string RequestEntityTooLarge = "REQUEST_ENTITY_TOO_LARGE";

    public const string UnsupportedMediaType = "UNSUPPORTED_MEDIA_TYPE";

    public const string UnprocessableEntity = "UNPROCESSABLE_ENTITY";

    public const string RateLimited = "RATE_LIMITED";

    public const string NotImplemented = "NOT_IMPLEMENTED";

    public const string BadGateway = "BAD_GATEWAY";

    public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";

    public const string TemporaryError = "TEMPORARY_ERROR";

    public const string GatewayTimeout = "GATEWAY_TIMEOUT";
}
