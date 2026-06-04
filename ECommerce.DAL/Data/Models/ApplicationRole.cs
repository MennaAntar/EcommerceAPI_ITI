using Microsoft.AspNetCore.Identity;

namespace ECommerce.DAL.Data.Models
{
    public class ApplicationRole : IdentityRole
    {
        public string? Description { get; set; }
    }
}
