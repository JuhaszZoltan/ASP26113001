using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP26113001.Models;
using ASP26113001.Data;

namespace ASP26113001.Controller;

[Route("api/[controller]")]
[ApiController]
public class DriversController(ApplicationDbContext context) : ControllerBase
{
    private readonly ApplicationDbContext _context = context;

    // GET: api/driver
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Driver>>> GetDriver()
    {
        return await _context.Drivers.ToListAsync();
    }

    // GET: api/driver/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Driver>> GetDriver(int id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver is null) return NotFound();
        return driver;
    }

    // PUT: api/driver/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutDriver(int id, Driver driver)
    {
        if (id != driver.Id) return BadRequest();

        _context.Entry(driver).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DriverExists(id)) return NotFound();
            else throw;
        }

        return NoContent();
    }

    // POST: api/driver
    [HttpPost]
    public async Task<ActionResult<Driver>> PostDriver(Driver driver)
    {
        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetDriver", new { id = driver.Id }, driver);
    }

    // DELETE: api/driver/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteDriver(int id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver is null) return NotFound();

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool DriverExists(int id)
    {
        return _context.Drivers.Any(e => e.Id == id);
    }
}
