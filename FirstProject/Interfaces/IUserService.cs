using FirstProject.Models;

namespace FirstProject.Interfaces
{
    public interface IUserService
    {
        // Endpoint 1: Get all users
        IEnumerable<User> GetAllUsers();

        // Endpoint 2: Get a specific user
        User GetUserById(int id);

        // Endpoint 3: Delete a user
        bool DeleteUser(int id);
    }
}