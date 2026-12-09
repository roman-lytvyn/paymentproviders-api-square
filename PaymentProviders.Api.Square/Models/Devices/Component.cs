using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The wrapper object for the component entries of a given component type.</summary>
public class Component
{
    /// <summary>The type of this component. Each component type has expected properties expressed in a structured format within its corresponding <c>*_details</c> field. See ComponentType for possible values</summary>
    /// <seealso cref="ComponentComponentType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Structured data for an <c>Application</c>, set for Components of type <c>APPLICATION</c>.</summary>
    [JsonProperty("application_details")]
    public DeviceComponentDetailsApplicationDetails? ApplicationDetails { get; set; }

    /// <summary>Structured data for a <c>CardReader</c>, set for Components of type <c>CARD_READER</c>.</summary>
    [JsonProperty("card_reader_details")]
    public DeviceComponentDetailsCardReaderDetails? CardReaderDetails { get; set; }

    /// <summary>Structured data for a <c>Battery</c>, set for Components of type <c>BATTERY</c>.</summary>
    [JsonProperty("battery_details")]
    public DeviceComponentDetailsBatteryDetails? BatteryDetails { get; set; }

    /// <summary>Structured data for a <c>WiFi</c> interface, set for Components of type <c>WIFI</c>.</summary>
    [JsonProperty("wifi_details")]
    public DeviceComponentDetailsWiFiDetails? WifiDetails { get; set; }

    /// <summary>Structured data for an <c>Ethernet</c> interface, set for Components of type <c>ETHERNET</c>.</summary>
    [JsonProperty("ethernet_details")]
    public DeviceComponentDetailsEthernetDetails? EthernetDetails { get; set; }
}
