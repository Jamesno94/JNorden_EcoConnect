using System;
using System.ComponentModel.DataAnnotations;

namespace JNorden_EcoConnect.Models
{
    // Stores a comment made by a registered user on a blog post
    public class Comment
    {
        // Unique ID for each comment
        public int CommentId { get; set; }

        // The text written by the user
        [Required(ErrorMessage = "Comment text is required.")]
        [StringLength(1000, ErrorMessage = "A comment cannot be longer than 1000 characters.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Comment")]
        public string Content { get; set; }

        // Date and time the comment was first created
        [Display(Name = "Created At")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime CreatedAt { get; set; }

        // Date and time the comment was last edited
        [Display(Name = "Updated At")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime? UpdatedAt { get; set; }

        // Used to show if a comment has been flagged by the language filter
        [Display(Name = "Flagged")]
        public bool IsFlagged { get; set; }

        // Stores the ID of the blog post this comment belongs to
        [Display(Name = "Blog Post")]
        public int BlogPostId { get; set; }

        // Links the comment back to the blog post
        public virtual BlogPost BlogPost { get; set; }

        // Stores the ID of the user who wrote the comment
        [Display(Name = "Author")]
        public string AuthorId { get; set; }

        // Links the comment to the user who wrote it
        public virtual User Author { get; set; }

        // Sets default values when a new comment is created
        public Comment()
        {
            CreatedAt = DateTime.Now;
            IsFlagged = false;
        }
    }
}