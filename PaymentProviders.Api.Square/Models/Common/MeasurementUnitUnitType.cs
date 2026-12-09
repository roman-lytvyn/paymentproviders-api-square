namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes the type of this unit and indicates which field contains the unit information. This is an ‘open’ enum.</summary>
public static class MeasurementUnitUnitType
{
    public const string TypeCustom = "TYPE_CUSTOM";

    public const string TypeArea = "TYPE_AREA";

    public const string TypeLength = "TYPE_LENGTH";

    public const string TypeVolume = "TYPE_VOLUME";

    public const string TypeWeight = "TYPE_WEIGHT";

    public const string TypeGeneric = "TYPE_GENERIC";
}
