using Microsoft.AspNetCore.Authorization;
using SimpleWebApi.Models.Databases;
using SimpleWebApi.Models.Entities;

namespace SimpleWebApi.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : CrudController<User>
{
    public UsersController(AppDbContext dbContext, ILogger<UsersController> logger)
        : base(dbContext, logger) { }
}
