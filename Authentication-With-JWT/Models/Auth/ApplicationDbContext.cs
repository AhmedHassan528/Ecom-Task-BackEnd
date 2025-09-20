using Authentication_With_JWT.Models.EcomModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Authentication_With_JWT.Models.Auth
{
    public class ApplicationDbContext: IdentityDbContext<AppUser>
    {
        public DbSet<Product> Products { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {

        }
    }
}
