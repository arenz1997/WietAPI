using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WietAPI.Data;
using WietAPI.DTOs;

namespace WietAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MembershipsController : ControllerBase
    {
        private readonly WietApiDbContext _context;

        public MembershipsController(WietApiDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SaveMembership(RestaurantPlayerRequest request)
        {
            var membership = await _context.RelationshipSpResults
                .FromSqlInterpolated($"""
                EXEC pr_SaveRestaurantPlayerMembership
                    @RestaurantId={request.RestaurantId},
                    @PlayerId={request.PlayerId}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(membership.FirstOrDefault());
        }

        [HttpGet("by-player")]
        public async Task<IActionResult> GetPlayerMemberships([FromQuery] string firstName, [FromQuery] string lastName)
        {
            var memberships = await _context.PlayerRestaurantSpResults
                .FromSqlInterpolated($"""
                EXEC pr_GetPlayerMembershipsByCompleteName
                    @FirstName={firstName},
                    @LastName={lastName}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(memberships);
        }
    }
}
