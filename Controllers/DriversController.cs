using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP2026113001.Models;
using ASP2026113001.Data;

[Route("api/[controller]")]
[ApiController]
public class DriversController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public DriversController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Driver
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Driver>>> GetDriver()
    {
        return await _context.Drivers.ToListAsync();
    }

    // GET: api/Driver/5
    [HttpGet("{driverid:int}")]
    public async Task<ActionResult<Driver>> GetDriver(int driverid)
    {
        var driver = await _context.Drivers.FindAsync(driverid);

        if (driver == null)
        {
            return NotFound();
        }

        return driver;
    }

    // PUT: api/Driver/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{driverid:int}")]
    public async Task<IActionResult> PutDriver(int? driverid, Driver driver)
    {
        if (driverid != driver.DriverId)
        {
            return BadRequest();
        }

        _context.Entry(driver).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!DriverExists(driverid))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Driver
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Driver>> PostDriver(Driver driver)
    {
        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetDriver", new { driverid = driver.DriverId }, driver);
    }

    // DELETE: api/Driver/5
    [HttpDelete("{driverid:int}")]
    public async Task<IActionResult> DeleteDriver(int? driverid)
    {
        var driver = await _context.Drivers.FindAsync(driverid);
        if (driver == null)
        {
            return NotFound();
        }

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool DriverExists(int? driverid)
    {
        return _context.Drivers.Any(e => e.DriverId == driverid);
    }
}
