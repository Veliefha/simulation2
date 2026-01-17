using System.ComponentModel.DataAnnotations;

namespace cctv.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Username cannot be empty")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password cannot be empty")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
