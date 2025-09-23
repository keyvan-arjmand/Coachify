using Domain.Database;
using Domain.Entities.Sports;
using Microsoft.AspNetCore.Mvc;

namespace FitaminCruler.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CrulerDataController : ControllerBase
{
    private readonly FitaminImporter _importer;

    public CrulerDataController(FitaminImporter importer)
    {
        _importer = importer;
    }

    [HttpPost("import")]
    public async Task<IActionResult> Import()
    {
        try
        {
            await _importer.ImportExercisesAsync();

            return Ok("دیتاها با موفقیت وارد شدند.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"خطا در وارد کردن دیتا: {ex.Message}");
        }
    }

    [HttpPost("GetExercises")]
    public async Task<ActionResult<List<Exercise>>> GetExercises()
    {
        try
        {
            await _importer.ImportExercisesAsync();
            return Ok("دیتاها با موفقیت وارد شدند.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"خطا در وارد کردن دیتا: {ex.Message}");
        }
    }
}