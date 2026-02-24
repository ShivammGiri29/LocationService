using System.Text.Json.Serialization;

namespace Location_Management_Service.DTOs
{
    public class CountryDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("iso2")]
        public string Iso2 { get; set; }
    }
}
