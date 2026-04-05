using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReposteriaPro.Domain.Entities.Clients;
using ReposteriaPro.Infrastructure.Database;

namespace ReposteriaPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/clients
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClientEntity>>> GetClients()
    {
        return await _context.Clients
            .Include(c => c.ImportantDates)
            .ToListAsync();
    }

    // GET: api/clients/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ClientEntity>> GetClient(Guid id)
    {
        var client = await _context.Clients
            .Include(c => c.ImportantDates)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
        {
            return NotFound();
        }

        return client;
    }

    // POST: api/clients
    [HttpPost]
    public async Task<ActionResult<ClientEntity>> CreateClient(ClientEntity client)
    {
        client.Id = Guid.NewGuid();
        client.CreatedAt = DateTime.UtcNow;

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
    }

    // PUT: api/clients/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(Guid id, ClientEntity client)
    {
        if (id != client.Id)
        {
            return BadRequest();
        }

        client.UpdatedAt = DateTime.UtcNow;
        _context.Entry(client).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ClientExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // DELETE: api/clients/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(Guid id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null)
        {
            return NotFound();
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> ClientExists(Guid id)
    {
        return await _context.Clients.AnyAsync(e => e.Id == id);
    }
}
