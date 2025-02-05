using Microsoft.AspNetCore.Identity;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using System.Collections.Generic;

namespace CodeTrails.Models.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int? AgencyId { get; set; }
        public bool IsDisabled { get; set; } = false;
        //public virtual List<Company> Companies { get; set; }
    }
}
