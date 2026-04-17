using Application.IServices;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class MasterDataController : ControllerBase
{
    private readonly IMasterDataService _service;

    public MasterDataController(IMasterDataService service)
    {
        _service = service;
    }

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
        => Ok(await _service.GetCategoriesAsync());

    [HttpGet("types")]
    public async Task<IActionResult> GetTypes()
        => Ok(await _service.GetTypesAsync());

    [HttpGet("colors")]
    public async Task<IActionResult> GetColors()
        => Ok(await _service.GetColorsAsync());

    [HttpGet("cpus")]
    public async Task<IActionResult> GetCpus()
        => Ok(await _service.GetCpusAsync());
}
