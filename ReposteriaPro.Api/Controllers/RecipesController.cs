using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReposteriaPro.Domain.Entities.Recipes;
using ReposteriaPro.Infrastructure.Database;

namespace ReposteriaPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly AppDbContext _context;

    public RecipesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/recipes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RecipeEntity>>> GetRecipes()
    {
        return await _context.Recipes
            .Include(r => r.Ingredients)
            .ToListAsync();
    }

    // GET: api/recipes/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<RecipeEntity>> GetRecipe(Guid id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.Ingredients)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        return recipe;
    }

    // POST: api/recipes
    [HttpPost]
    public async Task<ActionResult<RecipeEntity>> CreateRecipe(RecipeEntity recipe)
    {
        recipe.Id = Guid.NewGuid();
        recipe.CreatedAt = DateTime.UtcNow;

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRecipe), new { id = recipe.Id }, recipe);
    }

    // PUT: api/recipes/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRecipe(Guid id, RecipeEntity recipe)
    {
        if (id != recipe.Id)
        {
            return BadRequest();
        }

        recipe.UpdatedAt = DateTime.UtcNow;
        _context.Entry(recipe).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await RecipeExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/recipes/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRecipe(Guid id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return NotFound();
        }

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> RecipeExists(Guid id)
    {
        return await _context.Recipes.AnyAsync(e => e.Id == id);
    }
}
