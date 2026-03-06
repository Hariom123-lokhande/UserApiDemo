using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserApiDemo.Data;
using UserApiDemo.Models;

namespace UserApiDemo.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<User>>>> GetAllUsers()
        {
            var users = await _context.Users.ToListAsync();

            var response = new ApiResponse<IEnumerable<User>>
            {
                Success = true,
                Message = "Users retrieved successfully",
                Data = users
            };

            return Ok(response);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<User>>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new ApiResponse<User>
                {
                    Success = false,
                    Message = "User not found",
                    Data = null
                });
            }

            var response = new ApiResponse<User>
            {
                Success = true,
                Message = "User retrieved successfully",
                Data = user
            };

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<User>>> AddUser(User user)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<User>
                {
                    Success = false,
                    Message = "Invalid user data",
                    Data = null
                });
            }

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var response = new ApiResponse<User>
            {
                Success = true,
                Message = "User created successfully",
                Data = user
            };

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, response);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<User>>> UpdateUser(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest(new ApiResponse<User>
                {
                    Success = false,
                    Message = "User ID mismatch",
                    Data = null
                });
            }

            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound(new ApiResponse<User>
                {
                    Success = false,
                    Message = "User not found",
                    Data = null
                });
            }

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            existingUser.Age = user.Age;

            await _context.SaveChangesAsync();

            var response = new ApiResponse<User>
            {
                Success = true,
                Message = "User updated successfully",
                Data = existingUser
            };

            return Ok(response);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<string>>> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "User not found",
                    Data = null
                });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            var response = new ApiResponse<string>
            {
                Success = true,
                Message = "User deleted successfully",
                Data = null
            };

            return Ok(response);
        }
    }
}