using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TrainingApp.Common;
using TrainingApp.Models;
using TrainingApp.Services;

namespace TrainingApp.Controllers;

public class ProductsController : BaseController
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _service.GetAllAsync();
        return View(products.Select(p => p.ToModel()).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesAsync(null);
        return View(new ProductModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _service.CreateAsync(model.ToEntity());
                TempData["Success"] = $"Product \"{model.ProductName}\" was added.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await LoadCategoriesAsync(model.ProductCategoryID);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        await LoadCategoriesAsync(product.ProductCategoryID);
        return View(product.ToModel());
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ProductModel model)
    {
        if (id != model.ProductID)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            var product = await _service.GetByIdAsync(id);
            if (product is null)
            {
                return NotFound();
            }

            try
            {
                model.ApplyTo(product);
                await _service.UpdateAsync(product);
                TempData["Success"] = $"Product \"{model.ProductName}\" was updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessRuleException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await LoadCategoriesAsync(model.ProductCategoryID);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product.ToModel());
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            TempData["Success"] = "Product was deleted.";
        }
        catch (BusinessRuleException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadCategoriesAsync(int? selectedId)
    {
        var categories = await _service.GetCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "ProductCategoryID", "CategoryName", selectedId);
    }
}
