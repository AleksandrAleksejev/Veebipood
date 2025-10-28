using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace Veebipood.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotosController : ControllerBase
    {
        private readonly HttpClient _httpClient = new();

        [HttpGet]
        public async Task<IActionResult> GetPhotos()
        {
            var photos = await _httpClient.GetFromJsonAsync<object[]>("https://jsonplaceholder.typicode.com/photos");
            return Ok(photos);
        }
    }
}
