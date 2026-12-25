using System.ComponentModel.DataAnnotations;

namespace midterm.Models
{
    public class User
    {
        [Required(ErrorMessage = "Username არ უნდა იყოს ცარიელი")]
        [Display(Name = "Username")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Password არ უნდა იყოს ცარიელი")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string? Password { get; set; }

        // ანგარიშის გვერდზე გამოსაჩენი ველები (Figma-ს მიხედვით)
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? DateOfBirth { get; set; }
        public string? Bio { get; set; }
        public string? Disability { get; set; }
        public string? AccessibilityNeeds { get; set; }
        public string? Gender { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmergencyContact { get; set; }
        public string? Address { get; set; }
    }
}
