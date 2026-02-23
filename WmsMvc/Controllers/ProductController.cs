using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WmsMvc.Data;
using WmsMvc.Models;

namespace WmsMvc.Controllers;

public class ProductController : Controller
{
    private readonly WmsContext _context;

    public ProductController(WmsContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Products.ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        if (ModelState.IsValid)
        {
            _context.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(product);
    }
}