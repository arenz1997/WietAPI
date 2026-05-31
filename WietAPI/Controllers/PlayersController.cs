using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WietAPI.Data;
using WietAPI.DTOs;

namespace WietAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PlayersController : ControllerBase
    {
        private readonly WietApiDbContext _context;

        public PlayersController(WietApiDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SavePlayer(SavePlayerRequest request)
        {
            var alternate = request.AlternateAddress;
            var office = request.OfficeAddress;

            var player = await _context.PlayerSpResults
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

            return Ok(player.FirstOrDefault());
        }

        [HttpGet("search")]
        public async Task<IActionResult> GetPlayersByName([FromQuery] string? firstName, [FromQuery] string? lastName)
        {
            var players = await _context.PlayerSpResults
                .FromSqlInterpolated($"""
                EXEC pr_GetPlayersByName
                    @FirstName={firstName},
                    @LastName={lastName}
                """)
                .AsNoTracking()
                .ToListAsync();

            return Ok(players);
        }
    }
}
