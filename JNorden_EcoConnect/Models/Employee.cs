using System.ComponentModel.DataAnnotations;

namespace JNorden_EcoConnect.Models
{
    public class Employee : User
    {
        [Display(Name = "Employment Status")]
        public EmploymentStatus EmploymentStatus { get; set; }
    }

    public enum EmploymentStatus
    {
        Staff,
        Moderator,
        Admin
    }
}