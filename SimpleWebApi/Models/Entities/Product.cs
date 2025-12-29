using SimpleWebApi.Abstract;

namespace SimpleWebApi.Models.Entities;

public class Product : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
}
