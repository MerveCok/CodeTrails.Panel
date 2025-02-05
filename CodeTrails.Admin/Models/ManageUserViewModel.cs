
//using Microsoft.AspNet.Identity.EntityFramework;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using CodeTrails.Models.Identity;
using Microsoft.AspNetCore.Identity;

namespace CodeTrails.Models
{

    public class ManageUserViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string? OldPassword { get; set; }

        [Required]
        [StringLength(100, ErrorMessage =
            "The {0} must be at least {2} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage =
            "The new password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }
    }

    public class EditUserViewModel
    {
        public EditUserViewModel() { }

        // Allow Initialization with an instance of ApplicationUser:
        public EditUserViewModel(ApplicationUser user)
        {
            UserId = user.Id;
            UserName = user.UserName;
            //CompanyName1 = user.CompanyName;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.Email;
            AgencyId = user.AgencyId;
            IsDisabled = user.IsDisabled;
        }

        public string? UserId { get; set; }

        [Required]
        [Display(Name = "ApplicationUser Name")]
        public string? UserName { get; set; }

        //[Required]
        //[Display(Name = "Company Name")]
        //public string? CompanyName1 { get; }

        [Required]
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Required]
        public string? Email { get; set; }

        public string? Password { get; set; }

        public int? AgencyId { get; set; }
        public bool IsDisabled { get; set; }
    }


    public class SelectUserRolesViewModel
    {
        public SelectUserRolesViewModel()
        {
            Roles = new List<SelectRoleEditorViewModel>();
        }


        // Enable initialization with an instance of ApplicationUser:
        //public SelectUserRolesViewModel(ApplicationUser user)
        //    : this()
        //{
        //    UserName = user.UserName;
        //    //this.FirstName = user.FirstName;
        //    //this.LastName = user.LastName;

        //    var Db = new ApplicationDbContext();

        //    // Add all available roles to the list of EditorViewModels:
        //    var allRoles = Db.Roles;
        //    foreach (var role in allRoles)
        //    {
        //        // An EditorViewModel will be used by Editor Template:
        //        var rvm = new SelectRoleEditorViewModel(role);
        //        Roles.Add(rvm);
        //    }

        //    // Set the Selected property to true for those roles for 
        //    // which the current user is a member:
        //    var userRoleIds = user.Roles.ToList().Select(x => x.RoleId).ToArray();
        //    foreach (var item in Roles.Where(x => userRoleIds.Contains(x.RoleId)))
        //    {
        //        item.Selected = true;
        //    }
        //    //foreach (var userRole in user.Roles)
        //    //{
        //    //    Roles.Where(x=>user.Roles.Contains(x.RoleId))
        //    //    var checkUserRole = Roles.Find(r => r.RoleId == userRole.RoleId);
        //    //    checkUserRole.Selected = true;
        //    //}
        //}

        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<SelectRoleEditorViewModel> Roles { get; set; }
    }

    // Used to display a single role with a checkbox, within a list structure:
    public class SelectRoleEditorViewModel
    {
        public SelectRoleEditorViewModel() { }
        public SelectRoleEditorViewModel(IdentityRole role)
        {
            RoleName = role.Name;
            RoleId = role.Id;
        }

        public bool Selected { get; set; }

        [Required]
        public string? RoleName { get; set; }
        public object RoleId { get; }
    }
}