using Microsoft.EntityFrameworkCore;
using WietAPI.Data;
using WietAPI.DTOs;
using WietAPI.Models.StoredProcedureResults;

namespace WietAPI.Repositories
{
    public class RestaurantPlayerRepository : IRestaurantPlayerRepository
    {
        private readonly WietApiDbContext _context;

        public RestaurantPlayerRepository(WietApiDbContext context)
        {
            _context = context;
        }

        public async Task<RestaurantSpResult?> SaveRestaurantAsync(SaveRestaurantRequest request)
        {
            var restaurants = await _context.RestaurantSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_SaveRestaurant
                    @Name={request.Name},
                    @Address={request.Address},
                    @ContactNumber={request.ContactNumber},
                    @HoursOfOperation={request.HoursOfOperation}
                """)
                .AsNoTracking()
                .ToListAsync();

            return restaurants.FirstOrDefault();
        }

        public async Task<PlayerSpResult?> SavePlayerAsync(SavePlayerRequest request)
        {
            var alternate = request.AlternateAddress;
            var office = request.OfficeAddress;

            var players = await _context.PlayerSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_SavePlayer
                    @FirstName={request.FirstName},
                    @LastName={request.LastName},
                    @DOB={request.DOB},
                    @PrimaryStreetNumber={request.PrimaryAddress.StreetNumber},
                    @PrimaryAddressLine1={request.PrimaryAddress.AddressLine1},
                    @PrimaryAddressLine2={request.PrimaryAddress.AddressLine2},
                    @PrimaryCity={request.PrimaryAddress.City},
                    @PrimaryState={request.PrimaryAddress.State},
                    @PrimaryPostal={request.PrimaryAddress.Postal},
                    @PrimaryCountry={request.PrimaryAddress.Country},
                    @AlternateStreetNumber={(alternate == null ? null : alternate.StreetNumber)},
                    @AlternateAddressLine1={(alternate == null ? null : alternate.AddressLine1)},
                    @AlternateAddressLine2={(alternate == null ? null : alternate.AddressLine2)},
                    @AlternateCity={(alternate == null ? null : alternate.City)},
                    @AlternateState={(alternate == null ? null : alternate.State)},
                    @AlternatePostal={(alternate == null ? null : alternate.Postal)},
                    @AlternateCountry={(alternate == null ? null : alternate.Country)},
                    @OfficeStreetNumber={(office == null ? null : office.StreetNumber)},
                    @OfficeAddressLine1={(office == null ? null : office.AddressLine1)},
                    @OfficeAddressLine2={(office == null ? null : office.AddressLine2)},
                    @OfficeCity={(office == null ? null : office.City)},
                    @OfficeState={(office == null ? null : office.State)},
                    @OfficePostal={(office == null ? null : office.Postal)},
                    @OfficeCountry={(office == null ? null : office.Country)},
                    @MobileNumber={request.MobileNumber},
                    @Email={request.Email},
                    @DriversLicense={request.DriversLicense},
                    @Passport={request.Passport}
                """)
                .AsNoTracking()
                .ToListAsync();

            return players.FirstOrDefault();
        }

        public async Task<RelationshipSpResult?> SaveMembershipAsync(RestaurantPlayerRequest request)
        {
            var memberships = await _context.RelationshipSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_SaveRestaurantPlayerMembership
                    @RestaurantId={request.RestaurantId},
                    @PlayerId={request.PlayerId}
                """)
                .AsNoTracking()
                .ToListAsync();

            return memberships.FirstOrDefault();
        }

        public async Task<RelationshipSpResult?> SaveFavoriteRestaurantAsync(RestaurantPlayerRequest request)
        {
            var favorites = await _context.RelationshipSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_SavePlayerFavoriteRestaurant
                    @RestaurantId={request.RestaurantId},
                    @PlayerId={request.PlayerId}
                """)
                .AsNoTracking()
                .ToListAsync();

            return favorites.FirstOrDefault();
        }

        public Task<List<RestaurantSpResult>> GetRestaurantsByNameAsync(string name)
        {
            return _context.RestaurantSpResults
                .FromSqlInterpolated($"EXEC pr_GetRestaurantsByName @Name={name}")
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<PlayerSpResult>> GetPlayersByNameAsync(string? firstName, string? lastName)
        {
            return _context.PlayerSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_GetPlayersByName
                    @FirstName={firstName},
                    @LastName={lastName}
                """)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<PlayerRestaurantSpResult>> GetPlayerMembershipsAsync(string firstName, string lastName)
        {
            return _context.PlayerRestaurantSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_GetPlayerMembershipsByCompleteName
                    @FirstName={firstName},
                    @LastName={lastName}
                """)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<PlayerRestaurantSpResult>> GetPlayerFavoriteRestaurantsAsync(string firstName, string lastName)
        {
            return _context.PlayerRestaurantSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_GetPlayerFavoriteRestaurantsByCompleteName
                    @FirstName={firstName},
                    @LastName={lastName}
                """)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<List<RestaurantMembershipCountSpResult>> GetRestaurantMembershipCountByAgeAsync(string restaurantName, int age)
        {
            return _context.RestaurantMembershipCountSpResults
                .FromSqlInterpolated($"""
                    EXEC pr_GetRestaurantMembershipCountByAge
                    @RestaurantName={restaurantName},
                    @Age={age}
                """)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
