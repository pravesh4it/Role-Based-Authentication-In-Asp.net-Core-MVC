using System.ComponentModel.DataAnnotations;

namespace Role_Based_Authentication_In_Asp.net_Core_MVC.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; }

    }
}
