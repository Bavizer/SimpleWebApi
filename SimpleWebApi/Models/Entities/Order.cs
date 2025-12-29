using SimpleWebApi.Abstract;

namespace SimpleWebApi.Models.Entities;

public class Order : IEntity
{
    public int Id { get; set; }

    public uint Amount { get; set; }
    public decimal Price { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
}

