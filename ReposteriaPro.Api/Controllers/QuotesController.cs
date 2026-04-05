using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReposteriaPro.Domain.Entities.Quotes;
using ReposteriaPro.Infrastructure.Database;

namespace ReposteriaPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public QuotesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/quotes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuoteEntity>>> GetQuotes()
    {
        return await _context.Quotes
            .Include(q => q.Items)
            .ToListAsync();
    }

    // GET: api/quotes/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<QuoteEntity>> GetQuote(Guid id)
    {
        var quote = await _context.Quotes
            .Include(q => q.Items)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (quote == null)
        {
            return NotFound();
        }

        return quote;
    }

    // POST: api/quotes
    [HttpPost]
    public async Task<ActionResult<QuoteEntity>> CreateQuote(QuoteEntity quote)
    {
        quote.Id = Guid.NewGuid();
        quote.CreatedAt = DateTime.UtcNow;

        _context.Quotes.Add(quote);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetQuote), new { id = quote.Id }, quote);
    }

    // PUT: api/quotes/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateQuote(Guid id, QuoteEntity quote)
    {
        if (id != quote.Id)
        {
            return BadRequest();
        }

        quote.UpdatedAt = DateTime.UtcNow;
        _context.Entry(quote).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await QuoteExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/quotes/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuote(Guid id)
    {
        var quote = await _context.Quotes.FindAsync(id);
        if (quote == null)
        {
            return NotFound();
        }

        _context.Quotes.Remove(quote);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> QuoteExists(Guid id)
    {
        return await _context.Quotes.AnyAsync(e => e.Id == id);
    }
}
