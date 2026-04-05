using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReposteriaPro.Domain.Entities.Learning;
using ReposteriaPro.Infrastructure.Database;

namespace ReposteriaPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LearningController : ControllerBase
{
    private readonly AppDbContext _context;

    public LearningController(AppDbContext context)
    {
        _context = context;
    }

    #region Categories

    // GET: api/learning/categories
    [HttpGet("categories")]
    public async Task<ActionResult<IEnumerable<LearningCategoryEntity>>> GetCategories()
    {
        return await _context.LearningCategories.ToListAsync();
    }

    // GET: api/learning/categories/{id}
    [HttpGet("categories/{id}")]
    public async Task<ActionResult<LearningCategoryEntity>> GetCategory(Guid id)
    {
        var category = await _context.LearningCategories.FindAsync(id);

        if (category == null)
        {
            return NotFound();
        }

        return category;
    }

    // POST: api/learning/categories
    [HttpPost("categories")]
    public async Task<ActionResult<LearningCategoryEntity>> CreateCategory(LearningCategoryEntity category)
    {
        category.Id = Guid.NewGuid();
        category.CreatedAt = DateTime.UtcNow;

        _context.LearningCategories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }

    // PUT: api/learning/categories/{id}
    [HttpPut("categories/{id}")]
    public async Task<IActionResult> UpdateCategory(Guid id, LearningCategoryEntity category)
    {
        if (id != category.Id)
        {
            return BadRequest();
        }

        category.UpdatedAt = DateTime.UtcNow;
        _context.Entry(category).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await CategoryExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/learning/categories/{id}
    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        var category = await _context.LearningCategories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        _context.LearningCategories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Links

    // GET: api/learning/links
    [HttpGet("links")]
    public async Task<ActionResult<IEnumerable<LearningLinkEntity>>> GetLinks()
    {
        return await _context.LearningLinks.ToListAsync();
    }

    // GET: api/learning/links/{id}
    [HttpGet("links/{id}")]
    public async Task<ActionResult<LearningLinkEntity>> GetLink(Guid id)
    {
        var link = await _context.LearningLinks.FindAsync(id);

        if (link == null)
        {
            return NotFound();
        }

        return link;
    }

    // GET: api/learning/categories/{categoryId}/links
    [HttpGet("categories/{categoryId}/links")]
    public async Task<ActionResult<IEnumerable<LearningLinkEntity>>> GetLinksByCategory(Guid categoryId)
    {
        return await _context.LearningLinks
            .Where(l => l.CategoryId == categoryId)
            .ToListAsync();
    }

    // POST: api/learning/links
    [HttpPost("links")]
    public async Task<ActionResult<LearningLinkEntity>> CreateLink(LearningLinkEntity link)
    {
        link.Id = Guid.NewGuid();
        link.CreatedAt = DateTime.UtcNow;

        _context.LearningLinks.Add(link);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetLink), new { id = link.Id }, link);
    }

    // PUT: api/learning/links/{id}
    [HttpPut("links/{id}")]
    public async Task<IActionResult> UpdateLink(Guid id, LearningLinkEntity link)
    {
        if (id != link.Id)
        {
            return BadRequest();
        }

        link.UpdatedAt = DateTime.UtcNow;
        _context.Entry(link).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await LinkExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/learning/links/{id}
    [HttpDelete("links/{id}")]
    public async Task<IActionResult> DeleteLink(Guid id)
    {
        var link = await _context.LearningLinks.FindAsync(id);
        if (link == null)
        {
            return NotFound();
        }

        _context.LearningLinks.Remove(link);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    #endregion

    #region Helper Methods

    private async Task<bool> CategoryExists(Guid id)
    {
        return await _context.LearningCategories.AnyAsync(e => e.Id == id);
    }

    private async Task<bool> LinkExists(Guid id)
    {
        return await _context.LearningLinks.AnyAsync(e => e.Id == id);
    }

    #endregion
}
