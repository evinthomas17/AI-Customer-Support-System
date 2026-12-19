
using AITicket.Models.DTOs.Team;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _teamService;

        public TeamController(ITeamService teamService)
        {
            _teamService = teamService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTeam(
            [FromBody] CreateTeamDto dto)
        {
            try
            {
                var team = await _teamService.CreateTeamAsync(dto);
                return StatusCode(StatusCodes.Status201Created, team);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTeams()
        {
            var teams = await _teamService.GetAllTeamsAsync();
            return Ok(teams);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveTeams()
        {
            var teams = await _teamService.GetActiveTeamsAsync();
            return Ok(teams);
        }

        [HttpGet("{teamId:int}")]
        public async Task<IActionResult> GetTeamById(int teamId)
        {
            var team = await _teamService.GetTeamByIdAsync(teamId);

            if (team == null)
                return NotFound(new { message = "Team not found." });

            return Ok(team);
        }

        [HttpPut("{teamId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTeam(
            int teamId,
            [FromBody] UpdateTeamDto dto)
        {
            try
            {
                var team = await _teamService.UpdateTeamAsync(teamId, dto);

                if (team == null)
                    return NotFound(new { message = "Team not found." });

                return Ok(team);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{teamId:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateTeam(int teamId)
        {
            var result = await _teamService.DeactivateTeamAsync(teamId);

            if (!result)
                return NotFound(new { message = "Team not found." });

            return Ok(new { message = "Team deactivated successfully." });
        }
    }
}
