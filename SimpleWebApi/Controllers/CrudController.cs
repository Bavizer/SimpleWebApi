using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Abstract;
using SimpleWebApi.Models.Databases;

namespace SimpleWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CrudController<TEntity> : ControllerBase
    where TEntity : class, IEntity
{
    protected AppDbContext DbContext { get; }
    protected ILogger Logger { get; }

    public CrudController(AppDbContext dbContext, ILogger logger)
    {
        DbContext = dbContext;
        Logger = logger;
    }

    [HttpGet]
    [Authorize]
    public virtual async Task<ActionResult<TEntity[]>> Get()
    {
        try
        {
            var entities = await ConfigureQuery(DbContext.Set<TEntity>().AsNoTracking()).ToArrayAsync();
            return Ok(entities);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when retrieving {EntityName}", typeof(TEntity).Name);
            return BadRequest($"Error when retrieving {typeof(TEntity).Name}");
        }
    }

    [HttpGet($"{{{nameof(id)}:int}}")]
    [Authorize]
    public virtual async Task<ActionResult<TEntity>> Get(int id)
    {
        try
        {
            var entity = await ConfigureQuery(DbContext.Set<TEntity>().AsNoTracking()).FirstOrDefaultAsync(e => e.Id == id);
            return entity is null ? NotFound() : Ok(entity);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when retrieving {EntityName}", typeof(TEntity).Name);
            return BadRequest($"Error when retrieving {typeof(TEntity).Name}");
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public virtual async Task<IActionResult> Post(TEntity entity)
    {
        try
        {
            DbContext.Set<TEntity>().Add(entity);

            return await DbContext.SaveChangesAsync() == 0
                ? BadRequest($"Error when creating {typeof(TEntity).Name}")
                : CreatedAtAction(nameof(Get), new { id = entity.Id }, entity);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when creating {EntityName}", typeof(TEntity).Name);
            return BadRequest($"Error when creating {typeof(TEntity).Name}");
        }
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public virtual async Task<IActionResult> Put(TEntity entity)
    {
        try
        {
            DbContext.Set<TEntity>().Update(entity);

            return await DbContext.SaveChangesAsync() == 0
                ? BadRequest($"Error when updating {typeof(TEntity).Name}")
                : NoContent();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when updating {EntityName}", typeof(TEntity).Name);
            return BadRequest($"Error when updating {typeof(TEntity).Name}");
        }
    }

    [HttpDelete($"{{{nameof(id)}:int}}")]
    [Authorize(Roles = "Admin")]
    public virtual async Task<IActionResult> Delete(int id)
    {
        try
        {
            var entity = await DbContext.Set<TEntity>().FirstOrDefaultAsync(e => e.Id == id);

            if (entity is null)
                return NotFound();

            DbContext.Set<TEntity>().Remove(entity);

            return await DbContext.SaveChangesAsync() == 0
                ? BadRequest($"Error when deleting {typeof(TEntity).Name}")
                : NoContent();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error when deleting {EntityName}", typeof(TEntity).Name);
            return BadRequest($"Error when deleting {typeof(TEntity).Name}");
        }
    }

    protected virtual IQueryable<TEntity> ConfigureQuery(IQueryable<TEntity> query) => query;
}
