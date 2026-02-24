using Location_Management_Service.DTOs;
using Location_Management_Service.Interface;
using System.Text.Json;

namespace Location_Management_Service.Services
{
    public class GeoApiService : IGeoApiServices
    {
        private readonly HttpClient _httpClient;
       public GeoApiService(HttpClient http)
        {
            _httpClient = http;
        }
        public async Task<List<CityDto>> GetCitiesAsync(string countryCode, string stateCode)
        {
            var result = await _httpClient.GetAsync($"v1/countries/{countryCode}/states/{stateCode}/cities");
            result.EnsureSuccessStatusCode();

            var content = await result.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CityDto>>(
                content,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<CityDto>();

        }

        public async Task<List<CountryDto>> GetCountriesAsync()
        {
            var result = await _httpClient.GetAsync("v1/countries");
            result.EnsureSuccessStatusCode();

            var content = await result.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<CountryDto>>(content);
        }

        public async Task<List<StateDto>> GetStatesAsync(string countryCode)
        {
            var result = await _httpClient.GetAsync($"v1/countries/{countryCode}/states");
            result.EnsureSuccessStatusCode();

           var data = await result.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<StateDto>>(data);
                 
        }
    }
}
