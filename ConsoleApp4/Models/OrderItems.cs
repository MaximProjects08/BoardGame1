using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp4.Models;

public class OrderItems
{
    [ForeignKey(nameof(Order))]
    public int OrderId { get; set; }

    [ForeignKey(nameof(BoardGame))]
    public int BoardGameId { get; set; }

    public int  Quantity { get; set; }

    public decimal UnitPrice { get; set; }
    public Orders Order { get; set; }
    
    public BoardGame BoardGame { get; set; }
}