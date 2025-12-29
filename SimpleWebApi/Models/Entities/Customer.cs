using SimpleWebApi.Abstract;

namespace SimpleWebApi.Models.Entities;

public class Customer : IEntity
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
}
