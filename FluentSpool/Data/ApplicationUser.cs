using Microsoft.AspNetCore.Identity;

namespace FluentSpool.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            Spools = new List<Spool>();
        }

        public List<Spool> Spools { get; set; }
    }

}
