using System.ComponentModel.Design;
using Community_Workshop_Booking.Validation;

namespace Community_Workshop_Booking.Models;
using System.ComponentModel.DataAnnotations;

public class CategoryModel
{
    //tregojme EF qe kjo eshte PK per tabelen
    [Key]
    public int CategoryId { get; set; }
    
    [StringLength(100) , UniqueName]
    public string? CategoryName { get; set; }
    
    public bool IsDeleted  { get; set; } =  false;
    
}   