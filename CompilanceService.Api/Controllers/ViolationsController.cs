using CompilanceService.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CompilanceService.Api.Controllers;

public class ViolationsController : Controller
{
    [HttpGet("/violations")]
    public IActionResult GetViolations([FromQuery] Shipment shipment)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Ok(shipment);
    }
}