using API.Data;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    public class UsersController(AppDbContext _appDbContext) : BaseController 
    {
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AppUser>>> GetUsers() // ..../api/users
        {
            var users = await _appDbContext.Users.ToListAsync();
            return users;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AppUser>> GetUser(Guid id) // ..../api/users/{id}
        {
            var user = await _appDbContext.Users.FindAsync(id);
            if (user is null)
                return NotFound();
            return user;
        }
    }
}
