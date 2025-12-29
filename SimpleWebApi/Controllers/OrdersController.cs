using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Models.Databases;
using SimpleWebApi.Models.Entities;

namespace SimpleWebApi.Controllers;

public class OrdersController : CrudController<Order>
{
    public OrdersController(AppDbContext dbContext, ILogger<OrdersController> logger)
        : base(dbContext, logger) { }

    [HttpGet($"{nameof(Customer)}/{{{nameof(customerId)}:int}}")]
    [Authorize]
    public virtual async Task<ActionResult<Order[]>> GetByCustomer(int customerId)
    {
        try
        {
            var entities = await ConfigureQuery(DbContext.Set<Order>().AsNoTracking())
                                .Where(o => o.CustomerId == customerId).ToArrayAsync();
            return Ok(entities);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when retrieving {EntityName}", nameof(Order));
            return BadRequest($"Error when retrieving {nameof(Order)}");
        }
    }

    [HttpGet($"{nameof(Product)}/{{{nameof(productId)}:int}}")]
    [Authorize]
    public virtual async Task<ActionResult<Order[]>> GetByProduct(int productId)
    {
        try
        {
            var entities = await ConfigureQuery(DbContext.Set<Order>().AsNoTracking())
                                .Where(o => o.ProductId == productId).ToArrayAsync();
            return Ok(entities);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when retrieving {EntityName}", nameof(Order));
            return BadRequest($"Error when retrieving {nameof(Order)}");
        }
    }

    [HttpGet($"{nameof(Customer)}/{{{nameof(customerId)}:int}}/{nameof(Product)}/{{{nameof(productId)}:int}}")]
    [Authorize]
    public virtual async Task<ActionResult<Order[]>> GetByCustomerAndProduct(int customerId, int productId)
    {
        try
        {
            var entities = await ConfigureQuery(DbContext.Set<Order>().AsNoTracking())
                                .Where(o => o.CustomerId == customerId && o.ProductId == productId)
                                .ToArrayAsync();
            return Ok(entities);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when retrieving {EntityName}", nameof(Order));
            return BadRequest($"Error when retrieving {nameof(Order)}");
        }
    }

    protected override IQueryable<Order> ConfigureQuery(IQueryable<Order> query)
        => query.Include(o => o.Product).Include(o => o.Customer);
}
