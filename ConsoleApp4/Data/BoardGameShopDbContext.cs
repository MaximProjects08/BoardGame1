using ConsoleApp4.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp4.Data;

public class BoardGameShopDbContext : DbContext
{
    public BoardGameShopDbContext()
    {
        
    }

    public BoardGameShopDbContext(DbContextOptions<BoardGameShopDbContext> options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Customer>()
            .HasMany(c => c.Orders)
            .WithOne(o => o.Customer)
            .HasForeignKey(o => o.CustomerId);
        
        modelBuilder.Entity<Orders>()
            .HasKey(o => new {o.CustomerId, o.BoardGameId});
            
        modelBuilder.Entity<Categories>()
            .HasKey(c => c.Id);
        
        
    }
}