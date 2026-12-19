
using AITicket.Models.DTOs.TeamHead;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeamHeadController : ControllerBase
    {
        private readonly ITeamHeadService _teamHeadService;

        public TeamHeadController(ITeamHeadService teamHeadService)
        {
            _teamHeadService = teamHeadService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTeamHead(
            [FromBody] CreateTeamHeadDto dto)
        {
            try
            {
                var result = await _teamHeadService.CreateTeamHeadAsync(dto);

                return StatusCode(StatusCodes.Status201Created, result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{teamHeadId:int}")]
        public async Task<IActionResult> GetTeamHeadById(int teamHeadId)
        {
            var result = await _teamHeadService.GetTeamHeadByIdAsync(teamHeadId);

            if (result == null)
                return NotFound(new { message = "Team Head not found." });

            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetTeamHeadByUserId(string userId)
        {
            var result = await _teamHeadService.GetTeamHeadByUserIdAsync(userId);

            if (result == null)
                return NotFound(new { message = "Team Head not found." });

            return Ok(result);
        }

        [HttpGet("team/{teamId:int}")]
        public async Task<IActionResult> GetTeamHeadByTeamId(int teamId)
        {
            var result = await _teamHeadService.GetTeamHeadByTeamIdAsync(teamId);

            if (result == null)
                return NotFound(new { message = "Team Head not found." });

            return Ok(result);
        }

        [HttpPut("{teamHeadId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTeamHead(
            int teamHeadId,
            [FromBody] UpdateTeamHeadDto dto)
        {
            try
            {
                var result = await _teamHeadService.UpdateTeamHeadAsync(
                    teamHeadId, dto);

                if (result == null)
                    return NotFound(new { message = "Team Head not found." });

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{teamHeadId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveTeamHead(int teamHeadId)
        {
            var result = await _teamHeadService.RemoveTeamHeadAsync(teamHeadId);

            if (!result)
                return NotFound(new { message = "Team Head not found." });

            return Ok(new { message = "Team Head removed successfully." });
        }
    }
}
