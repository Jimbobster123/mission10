using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission10Backend.Data;
using Mission10Backend.DTOs;

namespace Mission10Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BowlersController : ControllerBase
    {
        private readonly BowlingLeagueContext _context;

        // Constructor injection gives us access to the database
        public BowlersController(BowlingLeagueContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BowlerDto>>> GetBowlers()
        {
            // Pull only bowlers from the Marlins and Sharks teams
            var bowlers = await _context.Bowlers
                .Include(b => b.Team)
                .Where(b => b.Team != null &&
                            (b.Team.TeamName == "Marlins" || b.Team.TeamName == "Sharks"))
                .Select(b => new BowlerDto
                {
                    BowlerFirstName = b.BowlerFirstName ?? "",
                    BowlerMiddleInit = b.BowlerMiddleInit ?? "",
                    BowlerLastName = b.BowlerLastName ?? "",
                    TeamName = b.Team != null ? b.Team.TeamName : "",
                    BowlerAddress = b.BowlerAddress ?? "",
                    BowlerCity = b.BowlerCity ?? "",
                    BowlerState = b.BowlerState ?? "",
                    BowlerZip = b.BowlerZip ?? "",
                    BowlerPhoneNumber = b.BowlerPhoneNumber ?? ""
                })
                .ToListAsync();

            return Ok(bowlers);
        }
    }
}