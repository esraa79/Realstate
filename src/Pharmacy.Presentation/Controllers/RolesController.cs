using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.DTOs;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Presentation.Controllers;

[Authorize(Policy = "AdminOnly")]
public class RolesController : Controller
{
    private readonly IRoleService _roleService;
    private readonly ILogger<RolesController> _logger;

    public RolesController(IRoleService roleService, ILogger<RolesController> logger)
    {
        _roleService = roleService;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _roleService.GetAllRolesAsync();
        return View(roles);
    }

    public async Task<IActionResult> Details(int id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }
        return View(role);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRoleDto createRoleDto)
    {
        if (!ModelState.IsValid)
        {
            return View(createRoleDto);
        }

        try
        {
            await _roleService.CreateRoleAsync(createRoleDto);
            _logger.LogInformation("Role created: {Name}", createRoleDto.Name);
            TempData["SuccessMessage"] = "Role created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating role");
            ModelState.AddModelError("", "An error occurred while creating the role.");
            return View(createRoleDto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }

        var updateDto = new UpdateRoleDto
        {
            Name = role.Name,
            Description = role.Description
        };

        return View(updateDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateRoleDto updateRoleDto)
    {
        if (!ModelState.IsValid)
        {
            return View(updateRoleDto);
        }

        var result = await _roleService.UpdateRoleAsync(id, updateRoleDto);
        if (!result)
        {
            return NotFound();
        }

        _logger.LogInformation("Role {Id} updated", id);
        TempData["SuccessMessage"] = "Role updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var role = await _roleService.GetRoleByIdAsync(id);
        if (role == null)
        {
            return NotFound();
        }
        return View(role);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _roleService.DeleteRoleAsync(id);
        if (!result)
        {
            return NotFound();
        }

        _logger.LogInformation("Role {Id} deleted", id);
        TempData["SuccessMessage"] = "Role deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
