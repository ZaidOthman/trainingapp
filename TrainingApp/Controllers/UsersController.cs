using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingApp.Common;
using TrainingApp.Models;
using TrainingApp.Services;

namespace TrainingApp.Controllers;

public class UsersController : BaseController
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _service.GetAllAsync();
        return View(users.Select(u => u.ToModel()).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadRolesAsync(null);
        return View(new UserModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserModel model)
    {
        // A new user must have a password (it is optional only when editing).
        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Enter a password for the new user.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _service.CreateAsync(model.ToEntity(), model.Password!);
                TempData["Success"] = $"User \"{model.Username}\" was created.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        model.Password = null; // never send a password back to the page
        await LoadRolesAsync(model.RoleID);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        await LoadRolesAsync(user.RoleID);
        return View(user.ToModel());
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, UserModel model)
    {
        if (id != model.UserID)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var user = await _service.GetByIdAsync(id);
            if (user is null)
            {
                return NotFound();
            }

            try
            {
                model.ApplyTo(user);
                await _service.UpdateAsync(user, model.Password);
                TempData["Success"] = $"User \"{model.Username}\" was updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        model.Password = null;
        await LoadRolesAsync(model.RoleID);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        return View(user.ToModel());
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.DeleteAsync(id, CurrentUserId);
            TempData["Success"] = "User was deleted.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadRolesAsync(int? selectedId)
    {
        var roles = await _service.GetRolesAsync();
        ViewBag.Roles = new SelectList(roles, "RoleID", "RoleName", selectedId);
    }
}
