using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EventManager.API.Data.Entities;

namespace EventManager.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        [HttpPost]
        public IActionResult AddEvent([FromBody] Event eventData)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            return Ok(new { message = "Event created successfully", data = eventData });
        }
    }
}
