using Microsoft.EntityFrameworkCore;
using DesenvWebApi.Models;

namespace DesenvWebApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Produto> Produtos { get; set; }
}