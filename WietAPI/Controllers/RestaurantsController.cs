using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WietAPI.Data;
using WietAPI.DTOs;

namespace WietAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RestaurantsController : ControllerBase
    {
        private readonly WietApiDbContext _context;

        public RestaurantsController(WietApiDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SaveRestaurant(SaveRestaurantRequest request)
        {
            var restaurant = await _context.RestaurantSpResults
                .FromSqlInterpolated($"""
                EXEC pr_SaveRestaurant
                    @Name={request.Name},
                    @Address={request.Address},
                    @ContactNumber={request.ContactNumber},
                    @HoursOfOperation={request.HoursOfOperation}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(restaurant.FirstOrDefault());
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetRestaurantsByName([FromQuery] string name)
        {
            var restaurants = await _context.RestaurantSpResults
                .FromSqlInterpolated($"EXEC pr_GetRestaurantsByName @Name={name}")
                .AsNoTracking()
                .ToListAsync();

            return Ok(restaurants);
        }

        [HttpGet("membership-count")]
        public async Task<IActionResult> GetRestaurantMembershipCountByAge([FromQuery] string restaurantName, [FromQuery] int age)
        {
            var restaurants = await _context.RestaurantMembershipCountSpResults
                .FromSqlInterpolated($"""
                EXEC pr_GetRestaurantMembershipCountByAge
                    @RestaurantName={restaurantName},
                    @Age={age}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(restaurants);
        }
    }
}
