using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace JNorden_EcoConnect.Models
{
    // Used to decide whether a post is a normal blog post or an event post
    public enum PostType
    {
        Blog,
        Event
    }

    // Stores both standard blog posts and event posts
    public class BlogPost
    {
        // Unique ID for each post
        public int BlogPostId { get; set; }

        // Lets staff choose between Blog or Event
        [Required]
        [Display(Name = "Post Type")]
        public PostType PostType { get; set; }

        // Stores the category selected for this blog or event post
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Links this post to its category
        public virtual Category Category { get; set; }

        // Main title shown on the blog page
        [Required(ErrorMessage = "A post title is required.")]
        [StringLength(100)]
        [Display(Name = "Post Title")]
        public string Title { get; set; }

        // Main body content for the post
        [Required(ErrorMessage = "Post content is required.")]
        [StringLength(4000)]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Post Content")]
        public string Content { get; set; }

        // Only needed when the post is an event
        [Display(Name = "Event Location")]
        [StringLength(150)]
        public string EventLocation { get; set; }

        // Only needed when the post is an event
        [Display(Name = "Event Date and Time")]
        public DateTime? EventDateTime { get; set; }

        // Date the post was created
        [Display(Name = "Created At")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime CreatedAt { get; set; }

        // Date the post was last updated
        [Display(Name = "Updated At")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime? UpdatedAt { get; set; }

        // Used if you ever want to hide a post without deleting it
        [Display(Name = "Published")]
        public bool IsPublished { get; set; }

        // Stores the user ID of the author
        [Display(Name = "Author")]
        public string AuthorId { get; set; }

        // Links this post to the user who created it
        public virtual User Author { get; set; }

        // Stores all comments linked to this post
        public virtual ICollection<Comment> Comments { get; set; }

        // Sets sensible default values for new posts
        public BlogPost()
        {
            Comments = new List<Comment>();
            CreatedAt = DateTime.Now;
            IsPublished = true;
            PostType = PostType.Blog;
        }
    }
}