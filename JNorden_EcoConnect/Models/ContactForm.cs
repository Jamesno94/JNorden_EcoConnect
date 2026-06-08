using System;
using System.ComponentModel.DataAnnotations;

namespace JNorden_EcoConnect.Models
{
    // Stores messages submitted through the contact form
    public class ContactForm
    {
        public int ContactFormId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        [StringLength(100)]
        public string Subject { get; set; }

        [Required]
        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        public string Message { get; set; }

        [Display(Name = "Submitted At")]
        public DateTime SubmittedAt { get; set; }

        public ContactForm()
        {
            // Automatically store when the message was submitted
            SubmittedAt = DateTime.Now;
        }
    }
}