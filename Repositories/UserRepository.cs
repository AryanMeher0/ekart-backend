using ekart.Data;
using ekart.Models;

namespace ekart.Repositories
{   
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }   
        
        public void AddUser(UserProfile user)
        {
            _context.Add(user);
            _context.SaveChanges();
        }

        public List<UserProfile> GetUsers()
        {
            return _context.Users.ToList();
        }
    }
}