using Microsoft.EntityFrameworkCore;
using WmsMvc.Models;

namespace WmsMvc.Data;

public class WmsContext : DbContext
{
    public WmsContext(DbContextOptions<WmsContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Location> Locations { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<StockMovement> StockMovements { get; set; }
}