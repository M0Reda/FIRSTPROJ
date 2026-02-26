using Microsoft.AspNetCore.Mvc;
using FirstProject.Models;
using FirstProject.Interfaces; // Important for your interface requirement

namespace FirstProject.Controllers
{
    public class UsersController : Controller
    {
        // Static list acting as your data store
        private static List<User> _users = new List<User>
        {
            new User { Id = 1, Name = "Alice", Email = "alice@example.com" },
            new User { Id = 2, Name = "Bob", Email = "bob@example.com" }
        };

        // --- VIEW ENDPOINT (Browser) ---
        // Access this at: http://localhost:5009/Users
        [HttpGet("/Users")] 
        public IActionResult Index()
        {
            return View(_users); 
        }

        // --- API ENDPOINTS (Postman) ---

        // Endpoint 1: GET All Users
        [HttpGet("api/users")] 
        public IActionResult GetAll() => Ok(_users);

        // Endpoint 2: GET User by ID
        [HttpGet("api/users/{id}")] 
        public IActionResult GetById(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound() : Ok(user);
        }

        // Endpoint 3: DELETE User
        [HttpDelete("api/users/{id}")] 
        public IActionResult Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound(new { message = "User not found" });
            
            _users.Remove(user);
            return Ok(new { message = $"User {id} deleted successfully" });
        }
    }
}