using System.Collections;

namespace WmsMvc.Models;

public class Location
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Description { get; set; }

    public ICollection<Stock>? Stocks { get; set; }
}