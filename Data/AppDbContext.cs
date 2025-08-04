using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Role_Based_Authentication_In_Asp.net_Core_MVC.Data
{
    public class AppDbContext:IdentityDbContext<Models.Users>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

    }
}
