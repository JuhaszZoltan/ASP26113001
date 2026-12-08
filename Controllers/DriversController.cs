using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP26113001.Models;
using ASP26113001.Data;

namespace ASP26113001.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DriversController(ApplicationDbContext context) : ControllerBase
{
    private readonly ApplicationDbContext _context = context;

    // GET: api/driver
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DriverDTO>>> GetDrivers() => 
        await _context.Drivers.Select(d => DriverToDTO(d)).ToListAsync();

    // GET: api/driver/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DriverDTO>> ReadDriver(int id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver is null) return NotFound();
        return DriverToDTO(driver);
    }

    // PUT: api/driver/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateDriver(int id, Driver driver)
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
    public async Task<ActionResult<DriverDTO>> CreateDriver(CreateDriverDTO dto)
    {
        var driver = new Driver
        {
            Name = dto.Name,
            LastTeam = dto.LastTeam,
            Age = dto.Age,
            WorldChampionshipTitles = dto.WorldChampionshipTitles
        };



        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ReadDriver), new { id = driver.Id }, DriverToDTO(driver));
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

    private bool DriverExists(int id) => _context.Drivers.Any(e => e.Id == id);

    private static DriverDTO DriverToDTO(Driver driver) => new()
    {
        DriverId = driver.Id,
        Name = driver.Name,
        LastTeam = driver.LastTeam,
        Age = driver.Age,
        WorldChampionshipTitles = driver.WorldChampionshipTitles
    };
}
