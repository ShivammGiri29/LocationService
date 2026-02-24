using Location_Management_Service.DTOs;
using Location_Management_Service.Helper;
using Location_Management_Service.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Location_Management_Service.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GeoController : ControllerBase
    {
        private readonly IGeoDataService _geoService;
        private readonly ILogger<GeoController> _logger;

        public GeoController(
            IGeoDataService geoService)
        {
            _geoService = geoService;
        }

        [HttpPost("seed/countries")]
        public async Task<IActionResult> SeedCountries()
        {
            await _geoService.SeedCountriesAsync();
            return Ok(ApiResponse<string>.SuccessResponse("Countries seeded successfully.","success"));
        }

        [HttpPost("seed/states/{countryCode}")]
        public async Task<IActionResult> SeedStates(string countryCode)
        {
            await _geoService.SeedStatesAsync(countryCode);
            return Ok(ApiResponse<string>.SuccessResponse("States seeded successfully.", "success"));

        }

        [HttpPost("seed/cities/{countryCode}/{stateCode}")]
        public async Task<IActionResult> SeedCities(string countryCode,string stateCode)
        {
            await _geoService.SeedCitiesAsync(countryCode, stateCode);
            return Ok(ApiResponse<string>.SuccessResponse("Cities seeded successfully.", "success"));

        }

        [HttpGet("countries")]
        public async Task<IActionResult> GetCountries()
        {
            var countries = await _geoService.GetCountriesFromDbAsync();
            return Ok(ApiResponse<List<CountryDto>>.SuccessResponse(countries,"success"));
        }

        [HttpGet("states/{countryId}")]
        public async Task<IActionResult> GetStates(int countryId)
        {
            var states = await _geoService.GetStatesFromDbAsync(countryId);
            return Ok(states);
        }

        [HttpGet("cities/{stateId}")]
        public async Task<IActionResult> GetCities(int stateId)
        {
            var cities = await _geoService.GetCitiesFromDbAsync(stateId);
            return Ok(cities);
        }
    }
}
