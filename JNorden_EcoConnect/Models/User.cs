using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web;
using Microsoft.AspNet.Identity.Owin;
using System.ComponentModel.DataAnnotations;


namespace JNorden_EcoConnect.Models
{
    // You can add profile data for the user by adding more properties to your ApplicationUser class, please visit https://go.microsoft.com/fwlink/?LinkID=317594 to learn more.
    public abstract class User : IdentityUser
    {
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        [Display(Name = "Post Code")]
        public string PostCode { get; set; }

        [Display(Name = "Joined")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
        public DateTime RegisteredAt { get; set; }

        [Display(Name ="Active")]
        public bool IsActive { get; set; }

        [Display(Name ="Suspended")]
        public bool IsSuspended { get; set; }


        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<User> manager)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Add custom user claims here
            return userIdentity;
        }


        private ApplicationUserManager userManager;

        [NotMapped]
        [Display(Name = "Current Role")]
        public string CurrentRole
        {
            get
            {
                try
                {
                    if (HttpContext.Current == null)
                    {
                        return "No Role";
                    }

                    if (userManager == null)
                    {
                        userManager = HttpContext.Current
                            .GetOwinContext()
                            .GetUserManager<ApplicationUserManager>();
                    }

                    if (userManager == null || string.IsNullOrEmpty(Id))
                    {
                        return "No Role";
                    }

                    var roles = userManager.GetRoles(Id);

                    if (roles == null || !roles.Any())
                    {
                        return "No Role";
                    }

                    return roles.FirstOrDefault();
                }
                catch
                {
                    return "No Role";
                }
            }
        }
    }
}