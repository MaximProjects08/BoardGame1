using System.ComponentModel.DataAnnotations;

namespace ConsoleApp4.Models;

public class Customer
{
    [Key]
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public string Email { get; set; }
    
    public string Adress { get; set; }
    public ICollection<Orders> Orders { get; set; } = new List<Orders>();
}