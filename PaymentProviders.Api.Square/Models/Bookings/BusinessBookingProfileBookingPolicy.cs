namespace PaymentProviders.Api.Square.Models;

/// <summary>Policies for accepting bookings.</summary>
public static class BusinessBookingProfileBookingPolicy
{
    public const string AcceptAll = "ACCEPT_ALL";

    public const string RequiresAcceptance = "REQUIRES_ACCEPTANCE";
}
