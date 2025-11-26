using System.ComponentModel.DataAnnotations;

namespace POS_Inventory.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the customer's name.")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
        public string? Name { get; set; }

        [StringLength(10)]
        public string? Gender { get; set; } // You could use "Male", "Female", etc.

        [Required(ErrorMessage = "Please enter the customer's Email.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Please enter the customer's phone number!.")]
        [Phone(ErrorMessage = "Invalid phone number.")]
        public string? Phone { get; set; }

        [StringLength(200)]
        [Required(ErrorMessage = "Please enter the customer's Address!.")]
        public string? Address { get; set; }
    }
}

