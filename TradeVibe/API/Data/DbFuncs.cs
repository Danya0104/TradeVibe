using Microsoft.EntityFrameworkCore;
using TradeVibe.Data;
using TradeVibe.API.Models;

namespace TradeVibe.Data
{
    public static class DbFuncs
    {
        // Cache to avoid hitting DB on every registration
        private static List<Country>? _cachedCountries;
        private static readonly object _lock = new();

        /// <summary>
        /// Returns all active countries. Cached after first load.
        /// </summary>
        public static List<Country> GetCountriesList(AppDbContext context)
        {
            if (_cachedCountries != null)
                return _cachedCountries;

            lock (_lock)
            {
                if (_cachedCountries != null)
                    return _cachedCountries;

                _cachedCountries = context.Countries
                    .AsNoTracking()
                    .Where(c => c.IsActive == true) // remove if no IsActive column
                    .OrderBy(c => c.CountryName)
                    .ToList();

                return _cachedCountries;
            }
        }

        /// <summary>
        /// Clears the cache (call after updating countries in admin).
        /// </summary>
        public static void ClearCountriesCache()
        {
            lock (_lock)
            {
                _cachedCountries = null;
            }
        }
    }
}