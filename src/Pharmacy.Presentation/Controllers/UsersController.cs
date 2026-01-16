using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.DTOs;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Presentation.Controllers;

[Authorize(Policy = "AdminOnly")]
public class UsersController : Controller
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        IUserService userService,
        IRoleService roleService,
        ILogger<UsersController> logger)
    {
        _userService = userService;
        _roleService = roleService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userService.GetAllUsersAsync();
        return View(users);
    }

    public async Task<IActionResult> Details(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var roles = await _roleService.GetAllRolesAsync();
        ViewBag.Roles = roles;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserDto createUserDto)
    {
        if (!ModelState.IsValid)
        {
            var roles = await _roleService.GetAllRolesAsync();
            ViewBag.Roles = roles;
            return View(createUserDto);
        }

        try
        {
            await _userService.CreateUserAsync(createUserDto);
            _logger.LogInformation("User created: {Username}", createUserDto.Username);
            TempData["SuccessMessage"] = "User created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            ModelState.AddModelError("", "An error occurred while creating the user.");
            var roles = await _roleService.GetAllRolesAsync();
            ViewBag.Roles = roles;
            return View(createUserDto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await _roleService.GetAllRolesAsync();
        ViewBag.Roles = roles;

        var updateDto = new UpdateUserDto
        {
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            RoleIds = roles.Where(r => user.Roles.Contains(r.Name)).Select(r => r.Id).ToList()
        };

        return View(updateDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateUserDto updateUserDto)
    {
        if (!ModelState.IsValid)
        {
            var roles = await _roleService.GetAllRolesAsync();
            ViewBag.Roles = roles;
            return View(updateUserDto);
        }

        var result = await _userService.UpdateUserAsync(id, updateUserDto);
        if (!result)
        {
            return NotFound();
        }

        _logger.LogInformation("User {Id} updated", id);
        TempData["SuccessMessage"] = "User updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }
        return View(user);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        if (!result)
        {
            return NotFound();
        }

        _logger.LogInformation("User {Id} deleted", id);
        TempData["SuccessMessage"] = "User deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
