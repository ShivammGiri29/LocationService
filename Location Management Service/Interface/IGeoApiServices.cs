using Location_Management_Service.DTOs;

namespace Location_Management_Service.Interface
{
    public interface IGeoApiServices
    {
        Task<List<CountryDto>> GetCountriesAsync();

        Task<List<StateDto>> GetStatesAsync(string countryCode);

        Task<List<CityDto>> GetCitiesAsync(string countryCode, string stateCode);
    }
}
