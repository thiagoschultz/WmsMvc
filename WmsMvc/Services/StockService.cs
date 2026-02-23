using Microsoft.EntityFrameworkCore;
using WmsMvc.Data;
using WmsMvc.Models;

public class StockService
{
    private readonly WmsContext _context;

    public StockService(WmsContext context)
    {
        _context = context;
    }

    public async Task Inbound(int productId, int locationId, int quantity)
    {
        var stock = await _context.Stocks
            .FirstOrDefaultAsync(s => s.ProductId == productId && s.LocationId == locationId);

        if (stock == null)
        {
            stock = new Stock
            {
                ProductId = productId,
                LocationId = locationId,
                Quantity = quantity
            };

            _context.Stocks.Add(stock);
        }
        else
        {
            stock.Quantity += quantity;
        }

        _context.StockMovements.Add(new StockMovement
        {
            ProductId = productId,
            LocationId = locationId,
            Quantity = quantity,
            Type = MovementType.Inbound
        });

        await _context.SaveChangesAsync();
    }

    public async Task Outbound(int productId, int locationId, int quantity)
    {
        var stock = await _context.Stocks
            .FirstOrDefaultAsync(s => s.ProductId == productId && s.LocationId == locationId);

        if (stock == null || stock.Quantity < quantity)
            throw new Exception("Estoque insuficiente.");

        stock.Quantity -= quantity;

        _context.StockMovements.Add(new StockMovement
        {
            ProductId = productId,
            LocationId = locationId,
            Quantity = quantity,
            Type = MovementType.Outbound
        });

        await _context.SaveChangesAsync();
    }
}