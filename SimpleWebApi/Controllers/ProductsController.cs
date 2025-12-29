using SimpleWebApi.Models.Databases;
using SimpleWebApi.Models.Entities;

namespace SimpleWebApi.Controllers;

public class ProductsController : CrudController<Product>
{
    public ProductsController(AppDbContext dbContext, ILogger<ProductsController> logger)
        : base(dbContext, logger) { }
}
