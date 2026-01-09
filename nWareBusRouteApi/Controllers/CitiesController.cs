using Microsoft.AspNetCore.Mvc;
using nWareBusRouteApi.Models;
using nWareBusRouteApi.Services;

namespace nWareBusRouteApi.Controllers
{
    [ApiController]
    [Route("api/cities")]
    public class CityController : ControllerBase
    {
        private readonly CitySearchService _search;
        public CityController(CitySearchService search)
        {
            _search = search;
        }
        /// <summary>
        /// Search cities by keyword across multiple languages.
        /// </summary>
        /// <param name="q">Search keyword</param>
        /// <param name="lang">Preferred language</param>
        /// <param name="limit">Max result items</param>
        /// <returns>List of matched cities</returns>
        /// <response code="200">Successful search results</response>
        /// <response code="400">Invalid query</response>
        /// <response code="500">Unexpected server error</response>
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<City>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Search(
            [FromQuery] string q,
            [FromQuery] string? lang = null,
            [FromQuery] int limit = 10
        )
        {
            var result = _search.Search(q, lang, limit);
            return Ok(result);
        }

    }
}
