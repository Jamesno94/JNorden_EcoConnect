using System.ComponentModel.DataAnnotations;

namespace JNorden_EcoConnect.Models
{
    public class Customer : User
    {
        [Display(Name = "Customer Type")]
        public CustomerType CustomerType { get; set; }
    }

    public enum CustomerType
    {
        Customer
    }
}