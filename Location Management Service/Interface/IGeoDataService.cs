using Location_Management_Service.DTOs;

namespace Location_Management_Service.Interface
{
    public interface IGeoDataService
    {
        Task SeedCountriesAsync();
        Task SeedStatesAsync(string countryCode);
        Task SeedCitiesAsync(string countryCode, string stateCode);

        Task<List<CountryDto>> GetCountriesFromDbAsync();
        Task<List<StateDto>> GetStatesFromDbAsync(int countryId);
        Task<List<CityDto>> GetCitiesFromDbAsync(int stateId);
    }
}
