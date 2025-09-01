using System.ComponentModel.DataAnnotations;

namespace Traveler.Models
{
    public class UserSignInViewModel
    {
        [Required(ErrorMessage="Please type your Username")]
        public string username { get; set; }
        [Required(ErrorMessage = "Please type your Password")]
        public string password { get; set; }
    }
}
