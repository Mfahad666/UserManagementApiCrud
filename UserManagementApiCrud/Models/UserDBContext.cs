using Microsoft.EntityFrameworkCore;

namespace UserManagementApiCrud.Models
{
    public class UserDBContext : DbContext
    {
        public UserDBContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
    }
}
