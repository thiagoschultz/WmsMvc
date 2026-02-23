namespace WmsMvc.Models;

using System.ComponentModel.DataAnnotations;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    public string SKU { get; set; }

    [Range(0.01, 999999)]
    public decimal Price { get; set; }
}