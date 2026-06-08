using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;

namespace JNorden_EcoConnect.Models
{
    public class EcoConnectDbContext : IdentityDbContext<User>
    {
        public EcoConnectDbContext()
            : base("EcoConnectConnection", throwIfV1Schema: false)
        {
            Database.SetInitializer(new DatabaseInitiliser());
        }

        //Strores BlogPosts and EventPosts, which are differentiated by the PostType property in the BlogPost model
        public DbSet<BlogPost> BlogPosts { get; set; }
        // Stores the categories that blog and event posts belong to
       
        public DbSet<Category> Categories { get; set; }
        // Stores comments left by users on blog and event posts
        public DbSet<Comment> Comments { get; set; }

        // Stores contact form messages
        public DbSet<ContactForm> ContactForms { get; set; }

        public static EcoConnectDbContext Create()
        {
            return new EcoConnectDbContext();
        }
    }
}