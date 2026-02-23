using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using WmsMvc.Models;

namespace WmsMvc.ViewModels;

public class StockMovementViewModel
{
    public MovementType Type { get; set; }

    public List<SelectListItem>? Products { get; set; }
    public List<SelectListItem>? Locations { get; set; }

     [Required]
     public int ProductId { get; set; }
    
     [Required]
     public int LocationId { get; set; }
    
     [Range(1, 999999)]
     public int Quantity { get; set; }

}