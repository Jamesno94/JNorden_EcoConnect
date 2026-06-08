using System;
using System.Data.Entity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace JNorden_EcoConnect.Models
{
    public class DatabaseInitiliser : DropCreateDatabaseAlways<EcoConnectDbContext>
    {
        protected override void Seed(EcoConnectDbContext context)
        {
            base.Seed(context);

            // Create role manager and user manager
            RoleManager<IdentityRole> roleManager =
                new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

            UserManager<User> userManager =
                new UserManager<User>(new UserStore<User>(context));

            // Relaxed password rules for seeded test users
            userManager.PasswordValidator = new PasswordValidator
            {
                RequiredLength = 1,
                RequireNonLetterOrDigit = false,
                RequireDigit = false,
                RequireLowercase = false,
                RequireUppercase = false
            };

            // Required EcoConnect roles
            string[] roles =
            {
                "Admin",
                "Staff",
                "Moderator",
                "Customer",
                "Suspended"
            };

            foreach (string role in roles)
            {
                if (!roleManager.RoleExists(role))
                {
                    roleManager.Create(new IdentityRole(role));
                }
            }

            context.SaveChanges();

            // --------------------------------------------------
            // Seed users
            // --------------------------------------------------

            var administrator = new Employee
            {
                UserName = "admin@ecoconnect.com",
                Email = "admin@ecoconnect.com",
                FirstName = "James",
                LastName = "Norden",
                Street = "123 Main St",
                City = "Glasgow",
                PostCode = "G1 1AA",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                EmploymentStatus = EmploymentStatus.Admin
            };

            userManager.Create(administrator, "P");
            userManager.AddToRole(administrator.Id, "Admin");

            var john = new Employee
            {
                UserName = "john@ecoconnect.com",
                Email = "john@ecoconnect.com",
                FirstName = "John",
                LastName = "Doe",
                Street = "456 Elm St",
                City = "Glasgow",
                PostCode = "G1 1AB",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                EmploymentStatus = EmploymentStatus.Moderator
            };

            userManager.Create(john, "P");
            userManager.AddToRole(john.Id, "Moderator");

            var jack = new Employee
            {
                UserName = "jack@ecoconnect.com",
                Email = "jack@ecoconnect.com",
                FirstName = "Jack",
                LastName = "Smith",
                Street = "789 Oak St",
                City = "Glasgow",
                PostCode = "G1 1AC",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                EmploymentStatus = EmploymentStatus.Staff
            };

            userManager.Create(jack, "P");
            userManager.AddToRole(jack.Id, "Staff");

            var jake = new Customer
            {
                UserName = "jake@gmail.com",
                Email = "jake@gmail.com",
                FirstName = "Jake",
                LastName = "Johnson",
                Street = "321 Pine St",
                City = "Glasgow",
                PostCode = "G1 1AD",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                CustomerType = CustomerType.Customer
            };

            userManager.Create(jake, "P");
            userManager.AddToRole(jake.Id, "Customer");

            var jeff = new Customer
            {
                UserName = "jeff@gmail.com",
                Email = "jeff@gmail.com",
                FirstName = "Jeff",
                LastName = "Davis",
                Street = "987 Maple St",
                City = "Glasgow",
                PostCode = "G1 1AE",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                CustomerType = CustomerType.Customer
            };

            userManager.Create(jeff, "P");
            userManager.AddToRole(jeff.Id, "Customer");

            var jill = new Customer
            {
                UserName = "jill@gmail.com",
                Email = "jill@gmail.com",
                FirstName = "Jill",
                LastName = "Taylor",
                Street = "159 Birch St",
                City = "Glasgow",
                PostCode = "G1 1AF",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                CustomerType = CustomerType.Customer
            };

            userManager.Create(jill, "P");
            userManager.AddToRole(jill.Id, "Customer");

            var joe = new Customer
            {
                UserName = "joe@gmail.com",
                Email = "joe@gmail.com",
                FirstName = "Joe",
                LastName = "Wilson",
                Street = "753 Spruce St",
                City = "Glasgow",
                PostCode = "G1 1AG",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = false,
                CustomerType = CustomerType.Customer
            };

            userManager.Create(joe, "P");
            userManager.AddToRole(joe.Id, "Customer");

            var james = new Customer
            {
                UserName = "james@gmail.com",
                Email = "james@gmail.com",
                FirstName = "James",
                LastName = "Brown",
                Street = "654 Cedar St",
                City = "Glasgow",
                PostCode = "G1 1AH",
                RegisteredAt = DateTime.Now.AddYears(-1),
                EmailConfirmed = true,
                IsActive = true,
                IsSuspended = true,
                CustomerType = CustomerType.Customer
            };

            userManager.Create(james, "P");
            userManager.AddToRole(james.Id, "Suspended");

            context.SaveChanges();

            // --------------------------------------------------
            // Seed categories
            // --------------------------------------------------

            var sustainability = new Category
            {
                CategoryName = "Sustainability",
                Description = "Posts about sustainable choices, reducing waste and protecting the environment."
            };

            var recycling = new Category
            {
                CategoryName = "Recycling",
                Description = "Guidance and discussions about reusing materials and recycling correctly."
            };

            var renewableEnergy = new Category
            {
                CategoryName = "Renewable Energy",
                Description = "Posts about solar power, wind power and other renewable energy solutions."
            };

            var communityEvents = new Category
            {
                CategoryName = "Community Events",
                Description = "Local environmental events and EcoConnect community activities."
            };

            var wildlife = new Category
            {
                CategoryName = "Wildlife",
                Description = "Posts about protecting animals, habitats and local green spaces."
            };

            context.Categories.Add(sustainability);
            context.Categories.Add(recycling);
            context.Categories.Add(renewableEnergy);
            context.Categories.Add(communityEvents);
            context.Categories.Add(wildlife);

            context.SaveChanges();

            // --------------------------------------------------
            // Seed blog posts and event posts
            // --------------------------------------------------

            var post1 = new BlogPost
            {
                Title = "Five Simple Ways to Live More Sustainably",
                Content = "Small daily changes can make a big difference. Using reusable bottles, reducing food waste, choosing public transport and switching off unused devices are simple ways to lower your environmental impact.",
                PostType = PostType.Blog,
                CategoryId = sustainability.CategoryId,
                AuthorId = jack.Id,
                CreatedAt = DateTime.Now.AddDays(-12),
                IsPublished = true
            };

            var post2 = new BlogPost
            {
                Title = "Why Recycling Correctly Matters",
                Content = "Recycling only works properly when items are placed in the correct bins. Contaminated recycling can lead to entire batches being rejected, so it is important to check local recycling guidance.",
                PostType = PostType.Blog,
                CategoryId = recycling.CategoryId,
                AuthorId = john.Id,
                CreatedAt = DateTime.Now.AddDays(-9),
                IsPublished = true
            };

            var post3 = new BlogPost
            {
                Title = "The Role of Renewable Energy in Scotland",
                Content = "Scotland has strong potential for renewable energy including wind, hydro and solar power. These technologies support a cleaner future by reducing reliance on fossil fuels.",
                PostType = PostType.Blog,
                CategoryId = renewableEnergy.CategoryId,
                AuthorId = administrator.Id,
                CreatedAt = DateTime.Now.AddDays(-6),
                IsPublished = true
            };

            var event1 = new BlogPost
            {
                Title = "Community Park Clean-up",
                Content = "EcoConnect is hosting a local clean-up event to help improve shared green space. Volunteers are welcome to join and support the community.",
                PostType = PostType.Event,
                CategoryId = communityEvents.CategoryId,
                EventLocation = "Glasgow Green",
                EventDateTime = DateTime.Now.AddDays(14).Date.AddHours(10),
                AuthorId = jack.Id,
                CreatedAt = DateTime.Now.AddDays(-4),
                IsPublished = true
            };

            var event2 = new BlogPost
            {
                Title = "Wildlife Awareness Walk",
                Content = "Join EcoConnect for a guided walk focused on local wildlife, habitats and simple actions that help protect biodiversity.",
                PostType = PostType.Event,
                CategoryId = wildlife.CategoryId,
                EventLocation = "Kelvingrove Park",
                EventDateTime = DateTime.Now.AddDays(21).Date.AddHours(11),
                AuthorId = john.Id,
                CreatedAt = DateTime.Now.AddDays(-2),
                IsPublished = true
            };

            context.BlogPosts.Add(post1);
            context.BlogPosts.Add(post2);
            context.BlogPosts.Add(post3);
            context.BlogPosts.Add(event1);
            context.BlogPosts.Add(event2);

            context.SaveChanges();

            // --------------------------------------------------
            // Seed comments from customers
            // --------------------------------------------------

            context.Comments.Add(new Comment
            {
                BlogPostId = post1.BlogPostId,
                AuthorId = jake.Id,
                Content = "These are really practical tips. I already use a reusable bottle but I want to improve with food waste.",
                CreatedAt = DateTime.Now.AddDays(-10),
                IsFlagged = false
            });

            context.Comments.Add(new Comment
            {
                BlogPostId = post1.BlogPostId,
                AuthorId = jill.Id,
                Content = "I like that the suggestions are simple and realistic for everyday life.",
                CreatedAt = DateTime.Now.AddDays(-9),
                IsFlagged = false
            });

            context.Comments.Add(new Comment
            {
                BlogPostId = post2.BlogPostId,
                AuthorId = jeff.Id,
                Content = "The point about contaminated recycling is useful. I did not realise one wrong item could affect a full batch.",
                CreatedAt = DateTime.Now.AddDays(-7),
                IsFlagged = false
            });

            context.Comments.Add(new Comment
            {
                BlogPostId = post3.BlogPostId,
                AuthorId = joe.Id,
                Content = "Renewable energy is definitely important for Scotland. Wind power seems especially relevant here.",
                CreatedAt = DateTime.Now.AddDays(-5),
                IsFlagged = false
            });

            context.Comments.Add(new Comment
            {
                BlogPostId = event1.BlogPostId,
                AuthorId = jake.Id,
                Content = "I would be interested in joining this clean-up. It sounds like a good community activity.",
                CreatedAt = DateTime.Now.AddDays(-3),
                IsFlagged = false
            });

            context.Comments.Add(new Comment
            {
                BlogPostId = event2.BlogPostId,
                AuthorId = jill.Id,
                Content = "This event sounds great. It would be good to learn more about local wildlife.",
                CreatedAt = DateTime.Now.AddDays(-1),
                IsFlagged = false
            });

            context.SaveChanges();
        }
    }
}