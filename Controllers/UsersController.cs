using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static List<User> users = new List<User>()
    {
        new User { Id = 1, Name = "Juan", Email = "juan@email.com" }
    };

    // GET
    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(users);
    }

    // GET por ID
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    // POST
    [HttpPost]
    public IActionResult CreateUser(User user)
    {
        if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Email))
        {
            return BadRequest("Datos inválidos");
        }

        user.Id = users.Count + 1;
        users.Add(user);
        return Ok(user);
    }

    // PUT
    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, User updatedUser)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();

        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;

        return Ok(user);
    }

    // DELETE
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user == null) return NotFound();

        users.Remove(user);
        return Ok("Usuario eliminado");
    }
}
