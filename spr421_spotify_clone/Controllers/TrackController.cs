using Microsoft.AspNetCore.Mvc;
using spr421_spotify_clone.BLL.Dtos.Track;
using spr421_spotify_clone.BLL.Services.Track;
using spr421_spotify_clone.Extensions;

namespace spr421_spotify_clone.Controllers
{
    [ApiController]
    [Route("api/track")]
    public class TrackController : ControllerBase
    {
        private readonly ITrackService _trackService;
        private readonly IWebHostEnvironment _environment;

        public TrackController(ITrackService trackService, IWebHostEnvironment environment)
        {
            _trackService = trackService;
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromForm] CreateTrackDto dto)
        {
            var rootPath = _environment.ContentRootPath;
            var audioPath = Path.Combine(rootPath, "storage", "audio");

            var response = await _trackService.CreateAsync(dto, audioPath);
            return this.ToActionResult(response);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(UpdateTrackDto dto)
        {
            var respons = await _trackService.UpdateAsync(dto);
            return this.ToActionResult(respons);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromQuery]string id)
        {
            var responce = await _trackService.DeleteAsync(id);
            return this.ToActionResult(responce);
        }

        [HttpGet("by-genre")]
        public async Task<IActionResult> GetByGenre(string name)
        {
            var responce = await _trackService.GetByGenreAsync(name);
            return this.ToActionResult(responce);
        }

        [HttpGet("by-title")]
        public async Task<IActionResult> GetByTitle(string name)
        {
            var responce = await _trackService.GetByTitleAsync(name);
            return this.ToActionResult(responce);
        }

    }
}
