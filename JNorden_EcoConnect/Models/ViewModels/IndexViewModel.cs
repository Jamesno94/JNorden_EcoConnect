using System.Collections.Generic;
using Microsoft.AspNet.Identity;

namespace JNorden_EcoConnect.Models.ViewModels
{
    // View model used by the Manage/Index page
    public class IndexViewModel
    {
        // Shows if the user has a password set
        public bool HasPassword { get; set; }

        // Stores any external login providers linked to the account
        public IList<UserLoginInfo> Logins { get; set; }

        // Stores the user's phone number
        public string PhoneNumber { get; set; }

        // Shows if two-factor authentication is enabled
        public bool TwoFactor { get; set; }

        // Shows if the browser is remembered for two-factor authentication
        public bool BrowserRemembered { get; set; }
    }
}