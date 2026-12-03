using Community_Workshop_Booking.Models.RegistrationDTO;
using Community_Workshop_Booking.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Community_Workshop_Booking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationController : ControllerBase
{
    private readonly IRegistrationService _registrationService;
    public RegistrationController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpGet("all-registrations")]
    public async Task<ActionResult<List<CreateRegistration>>> GetAllRegistrations()
    {
        var registrations = await _registrationService.GetAllRegistrations();
        return Ok(registrations);
    }

    [HttpGet("registration/{id}")]
    public async Task<ActionResult<ReadRegistration>> GetRegistrationById(int id)
    {
        var registration = await _registrationService.GetRegistrationById(id);
        if (registration == null)
        {
            return NotFound($"Regjistrimi me id {id} nuk u gjend");
        }
        return Ok(registration);
    }

    [HttpPost("create-registration")]
    public async Task<ActionResult<CreateRegistration>> CreateRegistration(
        [FromBody] CreateRegistration registrationDto)
    {
        var  registration = await _registrationService.CreateRegistration(registrationDto);
        return Ok(registration);
    }

    [HttpPut("update-registration/{id}")]
    public async Task<ActionResult<UpdateRegistration>> UpdateRegistration(int id ,[FromBody] UpdateRegistration  registrationDto)
    {
        var registration = await _registrationService.GetRegistrationById(id);
        if (registration == null)
        {
            return NotFound($"Regjistrimi me id {id} nuk ekziston");
        }
        await  _registrationService.UpdateRegistration(id, registrationDto);
        return Ok(registration);
    }

    [HttpDelete("delete-registration/{id}")]
    public async Task<ActionResult> DeleteRegistration(int id)
    {
        var registration = await _registrationService.GetRegistrationById(id);
        if (registration == null)
        {
            return NotFound($"Regjistrimi me id {id} nuk u gjend ");
        }
        await _registrationService.DeleteRegistration(id);
        return Ok();
    }

    //funskion i cili merr tere regjistrimet ne nje file csv dhe mund ti shkarkosh
    [HttpGet("download-file-registration-all")]
    public async Task<ActionResult> GetAllRegistrationsDownload()
    {
        var registrationsFile = await _registrationService.ExportRegistrationToCsv();
        //kthejme nje file te ri
        return File(
            //1)permbajtjet e filet
            registrationsFile,
            //2)tipi i permbajtjes (csv)
            "text/csv",
            //3) emri i dokumentit kur shkarkohet
            "registrations.csv"
            );
    }
}