using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp4.Models;

public class Orders
{
    public int Id { get; set; }

    
    [ForeignKey(nameof(Customer))]
    public int CustomerId { get; set; }
    
    [ForeignKey(nameof(BoardGame))]
    public int BoardGameId { get; set; }
    
    public DateTime OrderDate { get; set; }

    public Customer Customer { get; set; }
    
    public BoardGame BoardGame { get; set; }
}