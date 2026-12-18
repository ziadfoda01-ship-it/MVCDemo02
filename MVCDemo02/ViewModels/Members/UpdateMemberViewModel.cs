using System.ComponentModel.DataAnnotations;

namespace MVCDemo03.ViewModels.Members
{
    public class UpdateMemberViewModel
    {
        public string? Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email cannot be longer than 100 characters.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(010|011|012)\d{8}$", ErrorMessage = "Invalid phone number format.")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Address is required")]
        [Range(1, 9000, ErrorMessage = "Address must be between 1 and 9000 characters")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }

        public String Street { get; set; }
        [Required(ErrorMessage = "City is required")]
        [StringLength(150, ErrorMessage = "City cannot exceed 150 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public String City { get; set; }
    }
}
