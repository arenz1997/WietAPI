using WietAPI.DTOs;
using WietAPI.Models.StoredProcedureResults;

namespace WietAPI.Repositories
{
    public interface IRestaurantPlayerRepository
    {
        Task<RestaurantSpResult?> SaveRestaurantAsync(SaveRestaurantRequest request);
        Task<PlayerSpResult?> SavePlayerAsync(SavePlayerRequest request);
        Task<RelationshipSpResult?> SaveMembershipAsync(RestaurantPlayerRequest request);
        Task<RelationshipSpResult?> SaveFavoriteRestaurantAsync(RestaurantPlayerRequest request);
        Task<List<RestaurantSpResult>> GetRestaurantsByNameAsync(string name);
        Task<List<PlayerSpResult>> GetPlayersByNameAsync(string? firstName, string? lastName);
        Task<List<PlayerRestaurantSpResult>> GetPlayerMembershipsAsync(string firstName, string lastName);
        Task<List<PlayerRestaurantSpResult>> GetPlayerFavoriteRestaurantsAsync(string firstName, string lastName);
        Task<List<RestaurantMembershipCountSpResult>> GetRestaurantMembershipCountByAgeAsync(string restaurantName, int age);
    }
}