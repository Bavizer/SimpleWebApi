using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Models.Entities;

namespace SimpleWebApi.Models.Databases;

public class AppDbContext : DbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<User> Users => Set<User>();

    public AppDbContext(DbContextOptions options) : base(options) { }
}
