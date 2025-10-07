using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using GardenShop.Models;
using GardenShop.ViewModels;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using GardenShop.Data;

namespace GardenShop.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ILogger<AccountController> _logger;
    private readonly ApplicationDbContext _context;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ILogger<AccountController> logger,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            _logger.LogInformation("Attempting to register new user with email: {Email}", model.Email);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.Phone,
                EmailConfirmed = true // Подтверждаем email автоматически
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("User created successfully");

                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    _logger.LogWarning("Failed to add user to role: {Errors}", 
                        string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                }
                
                // Создаем профиль пользователя
                var userProfile = new UserProfile
                {
                    UserId = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    CreatedAt = DateTime.UtcNow
                };
                _context.UserProfiles.Add(userProfile);
                await _context.SaveChangesAsync();
                
                // Добавляем основные claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, "User")
                };

                // Добавляем claims пользователю
                await _userManager.AddClaimsAsync(user, claims);
                
                // Выполняем вход сразу после регистрации
                await _signInManager.SignInAsync(user, isPersistent: false);
                _logger.LogInformation("User signed in after registration");
                
                return RedirectToAction("Index", "Home");
            }

            _logger.LogWarning("Failed to create user: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));

            // Добавляем понятные сообщения об ошибках на русском языке
            foreach (var error in result.Errors)
            {
                var errorMessage = error.Code switch
                {
                    "PasswordRequiresLower" => "Пароль должен содержать хотя бы одну строчную букву ('a'-'z')",
                    "PasswordRequiresUpper" => "Пароль должен содержать хотя бы одну заглавную букву ('A'-'Z')",
                    "PasswordRequiresDigit" => "Пароль должен содержать хотя бы одну цифру ('0'-'9')",
                    "PasswordRequiresNonAlphanumeric" => "Пароль должен содержать хотя бы один специальный символ",
                    "PasswordTooShort" => "Пароль должен быть не менее 6 символов",
                    "DuplicateUserName" => "Пользователь с таким email уже существует",
                    _ => error.Description
                };
                ModelState.AddModelError(string.Empty, errorMessage);
            }
        }
        else
        {
            _logger.LogWarning("Invalid model state: {Errors}", 
                string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
    {
        if (ModelState.IsValid)
        {
            _logger.LogInformation("Attempting to sign in user: {Email}", model.Email);

            // Сначала найдем пользователя по email
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                _logger.LogWarning("User not found: {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
                return View(model);
            }

            // Проверяем пароль и выполняем вход
            var result = await _signInManager.PasswordSignInAsync(
                user.UserName, // Используем UserName вместо Email
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in successfully: {Email}", model.Email);

                // Добавляем основные claims
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(ClaimTypes.Email, user.Email)
                };

                // Получаем роли пользователя
                var roles = await _userManager.GetRolesAsync(user);
                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                // Обновляем claims пользователя
                await _userManager.AddClaimsAsync(user, claims);

                // Если есть returnUrl, перенаправляем на нее
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out: {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Аккаунт временно заблокирован");
            }
            else
            {
                _logger.LogWarning("Failed login attempt for user: {Email}", model.Email);
                ModelState.AddModelError(string.Empty, "Неверный логин или пароль");
            }
        }
        else
        {
            _logger.LogWarning("Invalid model state during login: {Errors}",
                string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        if (User.Identity?.Name != null)
        {
            _logger.LogInformation("User {Name} logged out.", User.Identity.Name);
        }
        else
        {
            _logger.LogInformation("Anonymous user logged out.");
        }

        // Очищаем все claims
        await _signInManager.SignOutAsync();
        
        // Очищаем сессию
        HttpContext.Session.Clear();
        
        // Удаляем cookie аутентификации
        await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        // Загружаем адреса пользователя
        await _userManager.Users
            .Include(u => u.Addresses)
            .FirstOrDefaultAsync(u => u.Id == user.Id);

        return View(user);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> UpdateProfile(ApplicationUser model)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.PhoneNumber = model.PhoneNumber;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            _logger.LogInformation("User profile updated successfully");
            TempData["StatusMessage"] = "Профиль успешно обновлен";
        }
        else
        {
            _logger.LogWarning("Failed to update user profile: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));
            ModelState.AddModelError(string.Empty, "Произошла ошибка при обновлении профиля");
        }

        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
    {
        if (newPassword != confirmPassword)
        {
            TempData["ErrorMessage"] = "Новый пароль и подтверждение не совпадают";
            return RedirectToAction(nameof(Profile));
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        if (result.Succeeded)
        {
            _logger.LogInformation("User changed their password successfully");
            TempData["StatusMessage"] = "Пароль успешно изменен";
            await _signInManager.RefreshSignInAsync(user);
        }
        else
        {
            _logger.LogWarning("Failed to change password: {Errors}", 
                string.Join(", ", result.Errors.Select(e => e.Description)));
            TempData["ErrorMessage"] = "Ошибка при смене пароля. Проверьте правильность текущего пароля";
        }

        return RedirectToAction(nameof(Profile));
    }

    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var address = user.Addresses?.FirstOrDefault(a => a.Id == id);
        if (address == null)
        {
            return NotFound();
        }

        user.Addresses?.Remove(address);
        var result = await _userManager.UpdateAsync(user);

        if (result.Succeeded)
        {
            _logger.LogInformation("Address deleted successfully");
            return Ok();
        }

        _logger.LogWarning("Failed to delete address");
        return BadRequest();
    }

    [Authorize]
    [HttpGet]
    public IActionResult AddAddress()
    {
        return View(new Address());
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddAddress(Address address)
    {
        if (!ModelState.IsValid)
        {
            return View(address);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        user.Addresses ??= new List<Address>();
        address.CreatedAt = DateTime.UtcNow;
        user.Addresses.Add(address);

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            _logger.LogInformation("New address added successfully");
            return RedirectToAction(nameof(Profile));
        }

        _logger.LogWarning("Failed to add new address");
        ModelState.AddModelError(string.Empty, "Произошла ошибка при добавлении адреса");
        return View(address);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> EditAddress(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var address = user.Addresses?.FirstOrDefault(a => a.Id == id);
        if (address == null)
        {
            return NotFound();
        }

        return View(address);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> EditAddress(Address address)
    {
        if (!ModelState.IsValid)
        {
            return View(address);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        var existingAddress = user.Addresses?.FirstOrDefault(a => a.Id == address.Id);
        if (existingAddress == null)
        {
            return NotFound();
        }

        existingAddress.Street = address.Street;
        existingAddress.City = address.City;
        existingAddress.Region = address.Region;
        existingAddress.PostalCode = address.PostalCode;
        existingAddress.IsDefault = address.IsDefault;
        existingAddress.Notes = address.Notes;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            _logger.LogInformation("Address updated successfully");
            return RedirectToAction(nameof(Profile));
        }

        _logger.LogWarning("Failed to update address");
        ModelState.AddModelError(string.Empty, "Произошла ошибка при обновлении адреса");
        return View(address);
    }
} 