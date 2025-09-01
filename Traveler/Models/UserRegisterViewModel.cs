using System.ComponentModel.DataAnnotations;

namespace Traveler.Models
{
    public class UserRegisterViewModel
    {
        [Required(ErrorMessage = "Name area can not be null")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Surname area can not be null")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Username area can not be null")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email area can not be null")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Gender area can not be null")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Image area can not be null")]
        public string Image { get; set; }

        [Required(ErrorMessage = "Password area can not be null")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Re-type password")]
        [Compare("Password",ErrorMessage ="Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}
