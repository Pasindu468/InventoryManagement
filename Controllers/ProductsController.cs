using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers;

public class ProductsController : Controller
{
    private readonly InventoryContext _context;

    public ProductsController(InventoryContext context)
    {
        _context = context;
    }

    // List, search, category filter, and low-stock filter
    public IActionResult Index(string? searchTerm, string? category, bool lowStockOnly = false)
    {
        var query = _context.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(p =>
                p.Name.Contains(searchTerm) ||
                p.Code.Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(p => p.Category == category);
        }

        if (lowStockOnly)
        {
            query = query.Where(p => p.Quantity <= p.ReorderLevel);
        }

        ViewBag.Categories = _context.Products
            .Select(p => p.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        ViewBag.SearchTerm = searchTerm;
        ViewBag.SelectedCategory = category;
        ViewBag.LowStockOnly = lowStockOnly;
        ViewBag.TotalProducts = _context.Products.Count();
        ViewBag.LowStockCount = _context.Products.Count(
            p => p.Quantity <= p.ReorderLevel);

        return View(query.OrderBy(p => p.Name).ToList());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (_context.Products.Any(p => p.Code == product.Code))
        {
            ModelState.AddModelError("Code", "This product code is already in use.");
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _context.Products.Add(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Product product)
    {
        if (id != product.Id)
        {
            return NotFound();
        }

        if (_context.Products.Any(p => p.Code == product.Code && p.Id != id))
        {
            ModelState.AddModelError("Code", "This product code is already in use.");
        }

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _context.Products.Update(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    // Opens the form for changing a product's quantity
    public IActionResult UpdateStock(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
        {
            return NotFound();
        }

        return View(new StockAdjustmentViewModel
        {
            ProductId = product.Id,
            ProductName = product.Name,
            NewQuantity = product.Quantity
        });
    }

    // Saves the new quantity
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateStock(StockAdjustmentViewModel model)
    {
        var product = _context.Products.Find(model.ProductId);

        if (product == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            model.ProductName = product.Name;
            return View(model);
        }

        product.Quantity = model.NewQuantity;
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}