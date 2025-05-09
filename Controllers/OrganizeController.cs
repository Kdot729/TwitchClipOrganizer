using Microsoft.AspNetCore.Mvc;
using Twitch.Shared.Controllers;
using TwitchClipOrganizer.Services;

namespace TwitchClipOrganizer.Controllers
{
    public class OrganizeController(ClipOrganizerService clipOrganizerService) : TwitchControllerBase
    {
        private readonly ClipOrganizerService _clipOrganizerService = clipOrganizerService;

        [HttpPost("[controller]")]
        public async Task<IActionResult> OrganizeClips()
        {
            try
            {
                string result = await _clipOrganizerService.OrganizeAllAsync();
                return Ok(result);
            }

            catch (DirectoryNotFoundException error)
            {
                return BadRequest(error.Message);
            }

            catch (HttpRequestException error)
            {
                return StatusCode(502, error.Message);
            }

            catch (IOException error)
            {
                return StatusCode(500, $"File system error: {error.Message}");
            }

            catch (Exception error)
            {
                return StatusCode(500, $"Unexpected error: {error.Message}");
            }
        }
    }
}
