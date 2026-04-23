using Application.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace task.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OfficeController : ControllerBase
{
    private readonly IOfficeService _officeService;

    public OfficeController(IOfficeService officeService)
    {
        _officeService = officeService;
    }

    [HttpGet("offices")]
    public async Task<IActionResult> SearchByCityAndRegion( 
        [FromQuery] string? cityName,
        [FromQuery] string? region,
        CancellationToken token = default)
    {
        var result = await _officeService.GetOfficesByCityAndRegionAsync(cityName, region, token);
        if (result.Count == 0)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpGet("cityCode")]
    public async Task<IActionResult> SearchCityCodeByCityAndRegion(
        [FromQuery] string? cityName,
        [FromQuery]string? region,
        CancellationToken token = default)
    {
        var result = await _officeService.GetCityCodeByCityAndRegionAsync(cityName, region, token);
        if (result.CityCode == null || result.CityCode == 0)
        {
            return NotFound();
        }
        return Ok(result);
    }
}