using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace JNorden_EcoConnect.Models.ViewModels
{
    public class EditEmployeeViewModel
    {
        // Stores the unique user ID so the correct account can be updated
        public string Id { get; set; }

        // Employee first name
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        // Employee last name
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        // Street address
        [Required]
        public string Street { get; set; }

        // City
        [Required]
        [Display(Name = "City")]
        public string City { get; set; }

        // Postcode
        [Required]
        [DataType(DataType.PostalCode)]
        [Display(Name = "Post Code")]
        public string PostCode { get; set; }

        // Employee email address
        [Required]
        [DataType(DataType.EmailAddress)]
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        // Employee contact number
        [Required]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        // Current employment status (Staff, Moderator or Admin)
        [Required]
        [Display(Name = "Employment Status")]
        public EmploymentStatus EmploymentStatus { get; set; }

        // Indicates whether the employee account is suspended
        [Required]
        [Display(Name = "Suspended")]
        public bool Suspended { get; set; }
    }
}