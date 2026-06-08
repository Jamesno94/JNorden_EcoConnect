using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JNorden_EcoConnect.Models
{
    // Stores the category that blog posts and event posts belong to
    public class Category
    {
        // Unique ID for each category
        public int CategoryId { get; set; }

        // Name shown to users, for example Recycling or Community Events
        [Required]
        [StringLength(100)]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        // Short description of what the category is used for
        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        // One category can contain many blog/event posts
        public virtual ICollection<BlogPost> BlogPosts { get; set; }

        public Category()
        {
            BlogPosts = new List<BlogPost>();
        }
    }
}