using MVCDemo03.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVCDemo03.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public String Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Invalid email format")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public String Email { get; set; }
        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone format")]
        [RegularExpression(@"^(\+?20)?0?(10|11|12|15)\d{8}$", ErrorMessage = "Phone number must be between 10 and 15 digits and can start with a '+'")]
        public String Phone { get; set; }
        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date, ErrorMessage = "Invalid date format")]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        [RegularExpression(@"^(Male|Female)$", ErrorMessage = "Invalid gender")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid gender")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Address is required")]
        [Range(1, 9000, ErrorMessage = "Address must be between 1 and 9000 characters")]
        [Display(Name = "Building Number")]
        public int BuildingNumber { get; set; }

        public String Street { get; set; }
        [Required(ErrorMessage = "City is required")]
        [StringLength(150, ErrorMessage = "City cannot exceed 150 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public String City { get; set; }
      
        public IFormFile? PhotoFile { get; set; }
    }
}
