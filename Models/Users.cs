using Microsoft.AspNetCore.Identity;

namespace Role_Based_Authentication_In_Asp.net_Core_MVC.Models
{
    public class Users : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        
    }
}

