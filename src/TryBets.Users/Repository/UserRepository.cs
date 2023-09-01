using TryBets.Users.Models;
using TryBets.Users.DTO;

namespace TryBets.Users.Repository;

public class UserRepository : IUserRepository
{
    protected readonly ITryBetsContext _context;
    public UserRepository(ITryBetsContext context)
    {
        _context = context;
    }

    public User Post(User user)
    {
        var userExists = _context.Users.Where(u => u.Email == user.Email);
        if (userExists.Count() > 0) {
            throw new Exception("E-mail already used");
        }
        var userCreated = _context.Users.Add(user);
        _context.SaveChanges();
        return new User{
            Name = userCreated.Entity.Name,
            Email = userCreated.Entity.Email,
            Password = userCreated.Entity.Password
        };
    }
    public User Login(AuthDTORequest login)
    {
        var user = _context.Users.Where(u => u.Email == login.Email);
        if (user.First().Password != login.Password || user.Count() == 0) {
            throw new Exception("Authentication failed");
        }
        return user.FirstOrDefault();
    }
}