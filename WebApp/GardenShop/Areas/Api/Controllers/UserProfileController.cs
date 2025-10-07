using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApp.Areas.Api.Models;
using GardenShop.Models;
using GardenShop.Data;
using System.Collections.Generic;

namespace WebApp.Areas.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserProfileController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserProfileController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/UserProfile
        [HttpGet]
        public async Task<ActionResult<object>> GetUserProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Пользователь не найден" });
            }

            var profile = await _context.UserProfiles
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                // Создаем профиль, если он не существует
                profile = new UserProfile
                {
                    UserId = userId,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Phone = user.PhoneNumber,
                    Birthdate = user.BirthDate,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Addresses = new List<Address>()
                };

                _context.UserProfiles.Add(profile);
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                userId = profile.UserId,
                email = user.Email,
                firstName = profile.FirstName,
                lastName = profile.LastName,
                phone = profile.Phone,
                birthdate = profile.Birthdate,
                createdAt = profile.CreatedAt,
                updatedAt = profile.UpdatedAt,
                addresses = profile.Addresses?.Select(a => new
                {
                    id = a.Id,
                    street = a.Street,
                    city = a.City,
                    region = a.Region,
                    postalCode = a.PostalCode,
                    isDefault = a.IsDefault,
                    notes = a.Notes
                }).ToList()
            });
        }

        // PUT: api/UserProfile
        [HttpPut]
        public async Task<ActionResult<object>> UpdateUserProfile([FromBody] UpdateUserProfileModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "Пользователь не найден" });
            }

            var profile = await _context.UserProfiles
                .Include(p => p.Addresses)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new UserProfile
                {
                    UserId = userId,
                    Addresses = new List<Address>()
                };
                _context.UserProfiles.Add(profile);
            }

            profile.FirstName = model.FirstName;
            profile.LastName = model.LastName;
            profile.Phone = model.Phone;
            profile.Birthdate = model.Birthdate;
            profile.UpdatedAt = DateTime.UtcNow;

            // Обновляем также данные в таблице Users
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.Phone;
            user.BirthDate = model.Birthdate;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Ошибка при сохранении данных", details = ex.Message });
            }

            return Ok(new
            {
                userId = profile.UserId,
                email = user.Email,
                firstName = profile.FirstName,
                lastName = profile.LastName,
                phone = profile.Phone,
                birthdate = profile.Birthdate,
                createdAt = profile.CreatedAt,
                updatedAt = profile.UpdatedAt,
                addresses = profile.Addresses?.Select(a => new
                {
                    id = a.Id,
                    street = a.Street,
                    city = a.City,
                    region = a.Region,
                    postalCode = a.PostalCode,
                    isDefault = a.IsDefault,
                    notes = a.Notes
                }).ToList()
            });
        }

        // POST: api/UserProfile/Addresses
        [HttpPost("addresses")]
        public async Task<ActionResult<Address>> AddAddress(Address address)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            address.UserId = userId;

            if (address.IsDefault)
            {
                var existingDefault = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault);
                if (existingDefault != null)
                {
                    existingDefault.IsDefault = false;
                }
            }

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAddress", new { id = address.Id }, address);
        }

        // GET: api/UserProfile/Addresses/5
        [HttpGet("addresses/{id}")]
        public async Task<ActionResult<Address>> GetAddress(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (address == null)
            {
                return NotFound();
            }

            return address;
        }

        // PUT: api/UserProfile/Addresses/5
        [HttpPut("addresses/{id}")]
        public async Task<IActionResult> UpdateAddress(int id, Address address)
        {
            if (id != address.Id)
            {
                return BadRequest();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existingAddress = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (existingAddress == null)
            {
                return NotFound();
            }

            existingAddress.Street = address.Street;
            existingAddress.City = address.City;
            existingAddress.Region = address.Region;
            existingAddress.PostalCode = address.PostalCode;
            existingAddress.Notes = address.Notes;
            existingAddress.UpdatedAt = DateTime.UtcNow;

            if (address.IsDefault && !existingAddress.IsDefault)
            {
                var currentDefault = await _context.Addresses
                    .FirstOrDefaultAsync(a => a.UserId == userId && a.IsDefault);
                if (currentDefault != null)
                {
                    currentDefault.IsDefault = false;
                }
                existingAddress.IsDefault = true;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }

            return NoContent();
        }

        // DELETE: api/UserProfile/Addresses/5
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
    }
} 