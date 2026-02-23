using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WmsMvc.Data;
using WmsMvc.Models;
using WmsMvc.ViewModels;



namespace WmsMvc.Controllers;

public class StockController : Controller
{
    private readonly WmsContext _context;
    private readonly StockService _service;

    public StockController(WmsContext context, StockService service)
    {
        _context = context;
        _service = service;
    }

    public IActionResult Movement()
    {
        var vm = new StockMovementViewModel
        {
            Products = _context.Products
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Name
                }).ToList(),

            Locations = _context.Locations
                .Select(l => new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = l.Code
                }).ToList()
        };

        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Movement(StockMovementViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        if (vm.Type == MovementType.Inbound)
            await _service.Inbound(vm.ProductId, vm.LocationId, vm.Quantity);
        else
            await _service.Outbound(vm.ProductId, vm.LocationId, vm.Quantity);

        return RedirectToAction("Index", "Home");
    }
}