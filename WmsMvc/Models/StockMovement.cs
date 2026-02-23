namespace WmsMvc.Models;

public enum MovementType
{
    Inbound = 1,
    Outbound = 2
}

public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public int LocationId { get; set; }

    public int Quantity { get; set; }
    public MovementType Type { get; set; }

    public DateTime Date { get; set; } = DateTime.Now;
}