using System.ComponentModel.DataAnnotations;

namespace ErpEmployeeDbContext.Web.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required]
        [Phone]
        public string MobileNumber { get; set; } = "";

        [Required]
        public string Address { get; set; } = "";
    }
}