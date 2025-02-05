using System;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using CodeTrails.Entities;
using CodeTrails.Models.Identity;
using CodeTrails.Models;

namespace CodeTrails.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class UserController : Controller
    {
        private readonly MerAppDbContext _merappDbContext;
        private readonly CustomIdentityDbContext _identityDbContext;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private UserManager<ApplicationUser> _userManager;
        private RoleManager<ApplicationRole> _roleManager;

        public UserController(UserManager<ApplicationUser> userManager, MerAppDbContext merappDbContext, CustomIdentityDbContext identityDbContext, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _merappDbContext = merappDbContext;
            _identityDbContext = identityDbContext;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }


        [Authorize(Roles = "Administrator")]
        public ActionResult Register()
        {
            return View();
        }


        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            try
            {
                var user = model.GetUser();
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Account");
                }
            }
            catch (Exception)
            {
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }


        [Authorize(Roles = "Administrator")]
        public ActionResult Manage(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "Your password has been changed."
                : message == ManageMessageId.SetPasswordSuccess ? "Your password has been set."
                : message == ManageMessageId.RemoveLoginSuccess ? "The external login was removed."
                : message == ManageMessageId.Error ? "An error has occurred."
                : "";
            ViewBag.HasLocalPassword = HasPassword();
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult> Manage(ManageUserViewModel model)
        {
            bool hasPassword = await HasPassword();
            ViewBag.HasLocalPassword = hasPassword;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasPassword)
            {
                try
                {
                    var user = await _userManager.GetUserAsync(ClaimsPrincipal.Current);
                    IdentityResult result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
                    }
                    else
                    {
                        AddErrors(result);
                    }
                }
                catch (Exception)
                {
                }
            }
            else
            {
                // ApplicationUser does not have a password so remove any validation errors caused by a missing OldPassword field
                var state = ModelState["OldPassword"];
                if (state != null)
                {
                    state.Errors.Clear();
                }
                try
                {
                    var user = _userManager.Users.FirstOrDefault(x => x.Id == HttpContext.User.Identity.Name);
                    IdentityResult result = await _userManager.AddPasswordAsync(user, model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
                    }
                    else
                    {
                        AddErrors(result);
                    }
                }
                catch (Exception)
                {
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _userManager != null)
            {
                _userManager.Dispose();
                _userManager = null;
            }
            base.Dispose(disposing);
        }

        [Authorize(Roles = "Administrator")]
        public ActionResult Index()
        {
            var model = _identityDbContext.Users.Select(x => new EditUserViewModel
            {
                IsDisabled = x.IsDisabled,
                UserName = x.UserName,
                Email = x.Email,
                FirstName = x.FirstName,
                LastName = x.LastName,
                AgencyId = x.AgencyId,
                UserId = x.Id
            }).Where(x => x.IsDisabled == false).ToList();
            return View(model);
        }

        [Authorize(Roles = "Administrator")]
        public ActionResult Edit(string id, ManageMessageId? Message = null)
        {
            var model = _identityDbContext.Users
                .Where(u => u.Id == id)
                .Select(x => new EditUserViewModel
                {
                    IsDisabled = x.IsDisabled,
                    UserName = x.UserName,
                    Email = x.Email,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    AgencyId = x.AgencyId,
                    UserId = x.Id
                }).FirstOrDefault();
            ViewBag.MessageId = Message;
            // ViewBag.Agencies = null;
            ViewBag.Agencies = _merappDbContext.Agencies.Select(x => new SelectListItem() { Text = x.Name, Value = x.AgencyId.ToString() }).ToList();
            return View(model);
        }


        [HttpPost]
        [Authorize(Roles = "Administrator")]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(EditUserViewModel model)
        {
            try
            {
                var user = _identityDbContext.Users.First(u => u.UserName == model.UserName);
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.AgencyId = model.AgencyId;
                user.Email = model.Email;
                if (!string.IsNullOrEmpty(model.Password))
                {
                    user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);
                }
                _identityDbContext.Entry(user).State = EntityState.Modified;
                await _identityDbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
            }
            ViewBag.Agencies = _merappDbContext.Agencies.Select(x => new SelectListItem() { Text = x.Name, Value = x.AgencyId.ToString() }).ToList();
            return View(model);
        }


        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult> Delete(string id = null)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);
            user.IsDisabled = !user.IsDisabled;
            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Administrator")]
        public async Task<ActionResult> UserRoles(string id)
        {
            var user = _identityDbContext.Users.First(u => u.Id == id);
            var userRoles = await _userManager.GetRolesAsync(user);
            var roleSelector = _roleManager.Roles.Select(x => new SelectRoleEditorViewModel()
            {
                Selected = userRoles.Contains(x.Name),
                RoleName = x.Name
            }).ToList();
            var model = new SelectUserRolesViewModel
            {
                Roles = roleSelector,
                FirstName = user.FirstName,
                LastName = user.LastName,
                UserName = user.UserName
            };
            return View(model);
        }


        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> UserRoles(SelectUserRolesViewModel model)
        {
            //await _roleManager.CreateAsync(new ApplicationRole()
            //{
            //    Id = "8ADED9D5-5903-4558-BEB2-841683966DA4",
            //    Name = Roles.Administrator,
            //    NormalizedName = Roles.Administrator.ToLower(),
            //    ConcurrencyStamp = Guid.NewGuid().ToString()
            //});

            //await _roleManager.CreateAsync(new ApplicationRole()
            //{
            //    Id = "9AB2C0A2-6EF7-4F4F-96D5-59DBF1846126",
            //    Name = Roles.Supplier,
            //    NormalizedName = Roles.Supplier.ToLower(),
            //    ConcurrencyStamp = Guid.NewGuid().ToString()
            //});

            //await _roleManager.CreateAsync(new ApplicationRole()
            //{
            //    Id = "F1B7D463-148F-47AD-B756-B717AC1C10EA",
            //    Name = Roles.Agent,
            //    NormalizedName = Roles.Agent.ToLower(),
            //    ConcurrencyStamp = Guid.NewGuid().ToString()
            //});
            var user = _identityDbContext.Users.First(u => u.UserName == model.UserName);
            var userRoles = await _userManager.GetRolesAsync(user);
            var rolesToAdd = model.Roles.Where(x => x.Selected).Select(x => x.RoleName).ToList();
            try
            {
                _identityDbContext.UserRoles.RemoveRange(_identityDbContext.UserRoles.Where(l => l.UserId == user.Id).ToList());
                _identityDbContext.SaveChanges();
                foreach (var item in rolesToAdd)
                {
                    var userclaims = new IdentityUserRole<string>()
                    {
                        RoleId = _identityDbContext.Roles.Where(l => l.Name == item).FirstOrDefault().Id,
                        UserId = user.Id
                    };
                    _identityDbContext.UserRoles.Add(userclaims);
                }
                _identityDbContext.SaveChanges();
                return RedirectToAction("index");
            }
            catch (Exception)
            {
                ViewBag.Error = true;
            }


            //await _userManager.RemoveFromRolesAsync(user, userRoles);
            //var rolex = _roleManager.Roles.ToList().Where(x => rolesToAdd.Contains(x.Name)).ToList();
            //var userRole = await _userManager.AddToRolesAsync(user, rolesToAdd);
            //if (userRole.Succeeded)
            //{
            //    
            //}


            return View();
        }


        #region Helpers
        private async Task SignInAsync(ApplicationUser user, bool isPersistent)
        {
            await _signInManager.PasswordSignInAsync(user.UserName, user.PasswordHash, isPersistent, true);



            //AuthenticationManager.SignOut(DefaultAuthenticationTypes.ExternalCookie);
            //var identity = await _userManager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ApplicationCookie);
            //AuthenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = isPersistent }, identity);
        }


        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }


        private async Task<bool> HasPassword()
        {
            var user = await _userManager.FindByNameAsync(HttpContext.User.Identity.Name);
            if (user != null)
            {
                return user.PasswordHash != null;
            }
            return false;
        }


        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
            Error
        }


        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        #endregion


        [Authorize(Roles = "Administrator")]
        public ActionResult Create()
        {
            ViewBag.Agencies = _merappDbContext.Agencies.Select(x => new SelectListItem() { Text = x.Name, Value = x.AgencyId.ToString() }).ToList();
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(RegisterViewModel model)
        {
            try
            {
  var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    AgencyId = model?.AgencyId
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "User", new { Area = "" });
                }
                AddErrors(result);
            }
            catch (Exception)
            {
            }
         
            ViewBag.Agencies = _merappDbContext.Agencies.Select(x => new SelectListItem() { Text = x.Name, Value = x.AgencyId.ToString() }).ToList();
            return View(model);
        }
    }
}
