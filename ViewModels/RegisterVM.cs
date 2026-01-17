using System.ComponentModel.DataAnnotations;

namespace cctv.ViewModels
{
    public class RegisterVM
    {
        [MinLength(3, ErrorMessage = "simvol sayı 3-dən çox olmalıdı")]
        [MaxLength(20, ErrorMessage = "simvol sayı 20-dən az olmalıdı")]
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Username { get; set; }
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
