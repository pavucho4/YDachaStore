using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;
using GardenShop.Models;
using System.Security.Claims;

namespace GardenShop.Areas.Api.Controllers;

[Authorize]
public class ProfileController : BaseApiController
{
    private readonly ApplicationDbContext _context;

    public ProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/Profile
    [HttpGet]
    public async Task<ActionResult<UserProfile>> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var profile = await _context.UserProfiles
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
        {
            return NotFound();
        }

        return profile;
    }

    // PUT: api/Profile
    [HttpPut]
    public async Task<IActionResult> UpdateProfile(UserProfile profile)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        if (userId != profile.UserId)
        {
            return BadRequest();
        }

        var existingProfile = await _context.UserProfiles.FindAsync(userId);
        if (existingProfile == null)
        {
            return NotFound();
        }

        existingProfile.FirstName = profile.FirstName;
        existingProfile.LastName = profile.LastName;
        existingProfile.Phone = profile.Phone;
        existingProfile.Birthdate = profile.Birthdate;
        existingProfile.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProfileExists(userId))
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

    // GET: api/Profile/Addresses
    [HttpGet("addresses")]
    public async Task<ActionResult<IEnumerable<Address>>> GetAddresses()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return await _context.Addresses
            .Where(a => a.UserId == userId)
            .ToListAsync();
    }

    // POST: api/Profile/Addresses
    [HttpPost("addresses")]
    public async Task<ActionResult<Address>> CreateAddress(Address address)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        address.UserId = userId;

        if (address.IsDefault)
        {
            var defaultAddress = await _context.Addresses
                .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault);
            if (defaultAddress != null)
            {
                defaultAddress.IsDefault = false;
            }
        }

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAddresses), new { }, address);
    }

    // DELETE: api/Profile/Addresses/5
    [HttpDelete("addresses/{id}")]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

        if (address == null)
        {
            return NotFound();
        }

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ProfileExists(string userId)
    {
        return _context.UserProfiles.Any(e => e.UserId == userId);
    }
} 