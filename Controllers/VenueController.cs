using Community_Workshop_Booking.Models.VenueDTO;
using Community_Workshop_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Community_Workshop_Booking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VenueController : ControllerBase
{
    private readonly IVenueService _venueService;

    public VenueController(IVenueService venueService)
    {
        _venueService = venueService;
    }

    [HttpGet("all-venues")]
    public async Task<ActionResult<List<ReadVenue>>> GetAllVenues()
    {
        var venues = await _venueService.GetAllVenues();
        return Ok(venues);
    }

    [HttpGet("venue/{id}")]
    public async Task<ActionResult<ReadVenue>> GetVenueById(int id)
    {
        var venue = await _venueService.GetVenueById(id);
        if (venue == null)
        {
            return NotFound($"Venue me id {id} nuk u gjend");
        }
        return Ok(venue);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("create-venue")]
    public async Task<ActionResult<CreateVenue>> CreateVenue([FromBody] CreateVenue venueDto)
    {
        var venue = await _venueService.AddVenue(venueDto);
        return Created($"/api/venue/{venueDto.Name}",venue);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("update-venue")]
    public async Task<ActionResult> UpdateVenue(int id, [FromBody] UpdateVenue venueDto)
    {
        var venueId = await _venueService.GetVenueById(id);
        if (venueId == null)
        {
            return NotFound("Venue not found");
        }
        await _venueService.UpdateVenue(id ,  venueDto);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete-venue/{id}")]
    public async Task<ActionResult> DeleteVenue(int id)
    {
        var venue = await _venueService.GetVenueById(id);
        if (venue == null)
        {
            return NotFound("Venue not found");
        }
        await _venueService.DeleteVenue(id);
        return NoContent();
    }
}