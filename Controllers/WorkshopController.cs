using Community_Workshop_Booking.Models;
using Community_Workshop_Booking.Models.WorkshopDTO;
using Community_Workshop_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Community_Workshop_Booking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkshopController : ControllerBase
{
    private readonly IWorkshopService _workshopService;

    public WorkshopController(IWorkshopService workshopService)
    {
        _workshopService = workshopService;
    }

    [HttpGet("all-workshops")]
    public async Task<ActionResult<List<ReadWorkshop>>> GetAllWorkshops()
    {
        var workshops = await _workshopService.GetAllWorkshops();
        return Ok(workshops);    
    }

    [HttpGet("workshop/{id}")]
    public async Task<ActionResult<ReadWorkshop>> GetWorkshopById(int id)
    {
        var workshop = await _workshopService.GetWorkshopById(id);
        if (workshop == null)
        {
            return NotFound("Workshop not found");
        }
        return Ok(workshop);
    }

    [HttpPost("create-workshop")]
    public async Task<ActionResult<CreateWorkshop>> AddWorkshop([FromBody]CreateWorkshop workshopDto)
    {
        var workshop = await _workshopService.AddWorkshop(workshopDto);
        return Created("api/workshop", workshop);
    }

    [HttpPut("update-workshop")]
    public async Task<ActionResult<UpdateWorkshop>> UpdateWorkshop(int id, [FromBody] UpdateWorkshop workshopDto)
    {
        var workshop = await _workshopService.GetWorkshopById(id);
        if(workshop == null) return NotFound("Workshop not found");

        await _workshopService.UpdateWorkshop(id ,workshopDto);
        return NoContent();
    }

    [HttpDelete("delete-workshop/{id}")]
    public async Task<ActionResult> DeleteWorkshop(int id)
    {
        var workshop = await _workshopService.GetWorkshopById(id);
        if (workshop == null) return NotFound("Workshop not found");
        
        await _workshopService.DeleteWorkshop(id);
        return NoContent();
    }
}