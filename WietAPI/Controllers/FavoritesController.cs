using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WietAPI.Data;
using WietAPI.DTOs;

namespace WietAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FavoritesController : ControllerBase
    {
        private readonly WietApiDbContext _context;

        public FavoritesController(WietApiDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SaveFavoriteRestaurant(RestaurantPlayerRequest request)
        {
            var favorite = await _context.RelationshipSpResults
                .FromSqlInterpolated($"""
                EXEC pr_SavePlayerFavoriteRestaurant
                    @RestaurantId={request.RestaurantId},
                    @PlayerId={request.PlayerId}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(favorite.FirstOrDefault());
        }

        [HttpGet("by-player")]
        public async Task<IActionResult> GetPlayerFavoriteRestaurants([FromQuery] string firstName, [FromQuery] string lastName)
        {
            var favorites = await _context.PlayerRestaurantSpResults
                .FromSqlInterpolated($"""
                EXEC pr_GetPlayerFavoriteRestaurantsByCompleteName
                    @FirstName={firstName},
                    @LastName={lastName}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(favorites);
        }
    }
}
