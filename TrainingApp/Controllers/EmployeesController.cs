using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingApp.Common;
using TrainingApp.Models;
using TrainingApp.Services;

namespace TrainingApp.Controllers;

public class EmployeesController : BaseController
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var employees = await _service.GetAllAsync();
        return View(employees.Select(e => e.ToModel()).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadGendersAsync(null);
        return View(new EmployeeModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CreateAsync(model.ToEntity());
                TempData["Success"] = $"Employee \"{model.FullName}\" was added.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await LoadGendersAsync(model.GenderID);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _service.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        await LoadGendersAsync(employee.GenderID);
        return View(employee.ToModel());
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EmployeeModel model)
    {
        if (id != model.EmployeeID)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var employee = await _service.GetByIdAsync(id);
            if (employee is null)
            {
                return NotFound();
            }

            try
            {
                model.ApplyTo(employee);
                await _service.UpdateAsync(employee);
                TempData["Success"] = $"Employee \"{model.FullName}\" was updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await LoadGendersAsync(model.GenderID);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _service.GetByIdAsync(id);
        if (employee is null)
        {
            return NotFound();
        }

        return View(employee.ToModel());
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Employee was deleted.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadGendersAsync(int? selectedId)
    {
        var genders = await _service.GetGendersAsync();
        ViewBag.Genders = new SelectList(genders, "GenderID", "GenderName", selectedId);
    }
}
