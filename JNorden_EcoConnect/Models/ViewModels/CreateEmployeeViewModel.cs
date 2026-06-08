using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace JNorden_EcoConnect.Models.ViewModels
{
    public class CreateEmployeeViewModel
    {
        // Employee first name
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        // Employee last name
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        // Employee street address
        [Required]
        public string Street { get; set; }

        // Employee city
        [Required]
        public string City { get; set; }

        // Employee postcode
        [Required]
        [DataType(DataType.PostalCode)]
        [Display(Name = "Post Code")]
        public string PostCode { get; set; }

        // Employee email address
        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        // This must match the email address above
        [Required]
        [EmailAddress]
        [Display(Name = "Confirm Email")]
        [System.ComponentModel.DataAnnotations.Compare("Email", ErrorMessage = "Email addresses do not match.")]
        public string ConfirmEmail { get; set; }

        // Employee phone number
        [Required]
        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        // This must match the phone number above
        [Required]
        [Display(Name = "Confirm Phone Number")]
        [System.ComponentModel.DataAnnotations.Compare("PhoneNumber", ErrorMessage = "Phone numbers do not match.")]
        public string ConfirmPhoneNumber { get; set; }

        // Employee password
        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        // This must match the password above
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        // Staff, Moderator or Admin
        [Required]
        [Display(Name = "Employment Status")]
        public EmploymentStatus EmploymentStatus { get; set; }

        // Role selected from dropdown
        [Required]
        [Display(Name = "Role")]
        public string Role { get; set; }

        // Role list populated by AdminController
        public ICollection<SelectListItem> Roles { get; set; }
    }
}