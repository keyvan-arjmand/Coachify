using Domain.Database;
using Microsoft.AspNetCore.Mvc;

namespace FitaminCruler.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CrulerDataController : ControllerBase
{
    private readonly FitaminImporter _importer;
    private readonly AppDbContext _db;

    public CrulerDataController(FitaminImporter importer, AppDbContext db)
    {
        _importer = importer;
        _db = db;
    }

    [HttpPost("import")]
    public async Task<IActionResult> Import()
    {
        try
        {
            // بررسی می‌کنیم اگر دیتاها قبلا ریخته شده، دیگر کاری نکند
            if (_db.Experiences.Any())
            {
                return BadRequest("دیتاها قبلا وارد شده‌اند.");
            }

            await _importer.ImportExercisesAsync();

            return Ok("دیتاها با موفقیت وارد شدند.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"خطا در وارد کردن دیتا: {ex.Message}");
        }
    }
}