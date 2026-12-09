using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The request object for the CreateLocation endpoint.</summary>
public class CreateLocationRequest
{
    /// <summary>The initial values of the location being created. The <c>name</c> field is required and must be unique within a seller account. All other fields are optional, but any information you care about for the location should be included. The remaining fields are automatically added based on the data from the main location.</summary>
    [JsonProperty("location")]
    public Location? Location { get; set; }
}
