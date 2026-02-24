using Location_Management_Service.Data;
using Location_Management_Service.DTOs;
using Location_Management_Service.Exceptions;
using Location_Management_Service.Interface;
using Location_Management_Service.Models;
using Microsoft.EntityFrameworkCore;

namespace Location_Management_Service.Services
{
    public class GeoDataService : IGeoDataService
    {
        private readonly IGeoApiServices _geoApi;
        private readonly ApplicationDbContext _context;

        public GeoDataService(
            IGeoApiServices geoApi,
            ApplicationDbContext context
            )
        {
            _geoApi = geoApi;
            _context = context;        }

     
        public async Task SeedCountriesAsync()
        {
            var countries = await _geoApi.GetCountriesAsync();

            foreach (var country in countries)
            {
                if (!await _context.countries
                    .AnyAsync(c => c.Code == country.Iso2))
                {
                    _context.countries.Add(new Country
                    {
                        Name = country.Name,
                        Code = country.Iso2
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

       
        public async Task SeedStatesAsync(string countryCode)
        {
            var states = await _geoApi.GetStatesAsync(countryCode);

            var country = await _context.countries
                .FirstOrDefaultAsync(c => c.Code == countryCode);

            if (country == null)
                throw new NotFoundException("Country not found in DB.");

            foreach (var state in states)
            {
                if (!await _context.states
                    .AnyAsync(s => s.Code == state.Iso2
                                && s.CountryId == country.Id))
                {
                    _context.states.Add(new State
                    {
                        Name = state.Name,
                        Code = state.Iso2,
                        CountryId = country.Id
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

       
        public async Task SeedCitiesAsync(string countryCode, string stateCode)
        {
            var cities = await _geoApi.GetCitiesAsync(countryCode, stateCode);

            if (cities == null || !cities.Any())
            {
                throw new Exception("No cities returned from API. Check API or DTO mapping.");
            }

            var state = await _context.states
                .FirstOrDefaultAsync(s => s.Code == stateCode);

            if (state == null)
                throw new NotFoundException("State not found in DB.");

            foreach (var city in cities)
            {
                if (!await _context.cities
                    .AnyAsync(c => c.Name == city.Name
                                && c.StateId == state.Id))
                {
                    _context.cities.Add(new City
                    {
                        Name = city.Name,
                        Code = string.IsNullOrEmpty(city.Id)
                        ? Guid.NewGuid().ToString()
                        : city.Id,
                        StateId = state.Id
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

       
        public async Task<List<CountryDto>> GetCountriesFromDbAsync()
        {
            return await _context.countries
                .Select(c => new CountryDto
                {
                    Name = c.Name,
                    Iso2 = c.Code
                })
                .ToListAsync();
        }

        public async Task<List<StateDto>> GetStatesFromDbAsync(int countryId)
        {
            return await _context.states
                .Where(s => s.CountryId == countryId)
                .Select(s => new StateDto
                {
                    Name = s.Name,
                    Iso2 = s.Code
                })
                .ToListAsync();
        }

        public async Task<List<CityDto>> GetCitiesFromDbAsync(int stateId)
        {
            return await _context.cities
                .Where(c => c.StateId == stateId)
                .Select(c => new CityDto
                {
                    Id = c.Id.ToString(),   
                    Name = c.Name
                })
                .ToListAsync();
        }
    }
}
