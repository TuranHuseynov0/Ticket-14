using Microsoft.AspNetCore.Identity;

namespace Ticket_14.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }
    }
}
