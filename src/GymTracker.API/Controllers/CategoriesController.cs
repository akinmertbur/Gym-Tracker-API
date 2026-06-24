using GymTracker.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await context.Categories
            .Include(c => c.Exercises)
            .OrderBy(c => c.Name)
            .Select(c => new
            {
                c.Id,
                c.Name,
                Exercises = c.Exercises.Select(e => new { e.Id, e.Name }).OrderBy(e => e.Name).ToList()
            })
            .ToListAsync();

        return Ok(categories);
    }
}
