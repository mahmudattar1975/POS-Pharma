using System.ComponentModel.DataAnnotations;

namespace PharmaApp.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; } = default!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        // Optional terminal branch (the till's branch.json value). When supplied or
        // configured server-side (BranchId), the user must be assigned to that branch.
        public string? BranchId { get; set; }
    }
}
