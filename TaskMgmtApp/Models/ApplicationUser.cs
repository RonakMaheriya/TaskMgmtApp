using Microsoft.AspNetCore.Identity;

namespace TaskMgmtApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? Age { get; set; }
        public string? ProfilePhotoPath { get; set; }
    }
}
