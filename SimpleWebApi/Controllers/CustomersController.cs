using SimpleWebApi.Models.Databases;
using SimpleWebApi.Models.Entities;

namespace SimpleWebApi.Controllers;

public class CustomersController : CrudController<Customer>
{
    public CustomersController(AppDbContext dbContext, ILogger<CustomersController> logger) 
        : base(dbContext, logger) { }
}
