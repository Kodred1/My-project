using Diplom.API.Data;
using Diplom.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diplom.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PvzController : ControllerBase
{
    private readonly AppDbContext _context;

    public PvzController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pvzs = await _context.Pvzs.OrderBy(p => p.Id).ToListAsync();
        return Ok(pvzs);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Pvz pvz)
    {
        if (string.IsNullOrWhiteSpace(pvz.Address)) return BadRequest();

        _context.Pvzs.Add(pvz);
        await _context.SaveChangesAsync();
        return Ok(pvz);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pvz = await _context.Pvzs.FindAsync(id);
        if (pvz == null) return NotFound();

        _context.Pvzs.Remove(pvz);
        await _context.SaveChangesAsync();
        return Ok();
    }
}