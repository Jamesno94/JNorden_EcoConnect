using JNorden_EcoConnect.Models;
using Microsoft.AspNet.Identity;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace JNorden_EcoConnect.Controllers
{
    public class BlogPostsController : Controller
    {
        // Database connection
        private EcoConnectDbContext db = new EcoConnectDbContext();

        // Checks if the logged-in user has been suspended
        private bool IsCurrentUserSuspended()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return false;
            }

            string currentUserId = User.Identity.GetUserId();
            var user = db.Users.Find(currentUserId);

            return User.IsInRole("Suspended") || user == null || user.IsSuspended;
        }

        // Shows all published blog/event posts and allows users to filter by category
        [AllowAnonymous]
        public ActionResult Index(int? categoryId)
        {
            ViewBag.CategoryId = new SelectList(
                db.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName",
                categoryId
            );

            var posts = db.BlogPosts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Where(p => p.IsPublished);

            if (categoryId.HasValue)
            {
                posts = posts.Where(p => p.CategoryId == categoryId.Value);
            }

            return View(posts.OrderByDescending(p => p.CreatedAt).ToList());
        }

        // Shows posts created by the logged-in staff member
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult MyPosts()
        {
            string userId = User.Identity.GetUserId();

            var posts = db.BlogPosts
                .Include(p => p.Category)
                .Include(p => p.Author)
                .Where(p => p.AuthorId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(posts);
        }

        // Shows the full details of one post, including category and comments
        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            BlogPost blogPost = db.BlogPosts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.Comments.Select(c => c.Author))
                .FirstOrDefault(p => p.BlogPostId == id);

            if (blogPost == null)
            {
                return HttpNotFound();
            }

            return View(blogPost);
        }

        // Loads the create post page
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult Create()
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName"
            );

            return View();
        }

        // Saves a new blog or event post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult Create([Bind(Include = "PostType,CategoryId,Title,Content,EventLocation,EventDateTime")] BlogPost blogPost)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (blogPost.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Please select a category.");
            }

            if (LanguageFilter.ContainsBlockedWords(blogPost.Title))
            {
                ModelState.AddModelError("Title", "The post title contains unsuitable language.");
            }

            if (LanguageFilter.ContainsBlockedWords(blogPost.Content))
            {
                ModelState.AddModelError("Content", "The post content contains unsuitable language.");
            }

            if (blogPost.PostType == PostType.Event)
            {
                if (string.IsNullOrWhiteSpace(blogPost.EventLocation))
                {
                    ModelState.AddModelError("EventLocation", "Event location is required for event posts.");
                }

                if (blogPost.EventDateTime == null)
                {
                    ModelState.AddModelError("EventDateTime", "Event date and time is required for event posts.");
                }
            }

            if (ModelState.IsValid)
            {
                blogPost.AuthorId = User.Identity.GetUserId();
                blogPost.CreatedAt = DateTime.Now;
                blogPost.UpdatedAt = null;
                blogPost.IsPublished = true;

                db.BlogPosts.Add(blogPost);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName",
                blogPost.CategoryId
            );

            return View(blogPost);
        }

        // Loads the edit page for an existing post
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult Edit(int? id)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            BlogPost blogPost = db.BlogPosts.Find(id);

            if (blogPost == null)
            {
                return HttpNotFound();
            }

            bool isOwner = blogPost.AuthorId == User.Identity.GetUserId();
            bool isModeratorOrAdmin = User.IsInRole("Moderator") || User.IsInRole("Admin");

            if (!isOwner && !isModeratorOrAdmin)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName",
                blogPost.CategoryId
            );

            return View(blogPost);
        }

        // Saves changes to an existing blog or event post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult Edit([Bind(Include = "BlogPostId,PostType,CategoryId,Title,Content,EventLocation,EventDateTime,CreatedAt,AuthorId,IsPublished")] BlogPost blogPost)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            bool isOwner = blogPost.AuthorId == User.Identity.GetUserId();
            bool isModeratorOrAdmin = User.IsInRole("Moderator") || User.IsInRole("Admin");

            if (!isOwner && !isModeratorOrAdmin)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (blogPost.CategoryId <= 0)
            {
                ModelState.AddModelError("CategoryId", "Please select a category.");
            }

            if (LanguageFilter.ContainsBlockedWords(blogPost.Title))
            {
                ModelState.AddModelError("Title", "The post title contains unsuitable language.");
            }

            if (LanguageFilter.ContainsBlockedWords(blogPost.Content))
            {
                ModelState.AddModelError("Content", "The post content contains unsuitable language.");
            }

            if (blogPost.PostType == PostType.Event)
            {
                if (string.IsNullOrWhiteSpace(blogPost.EventLocation))
                {
                    ModelState.AddModelError("EventLocation", "Event location is required for event posts.");
                }

                if (blogPost.EventDateTime == null)
                {
                    ModelState.AddModelError("EventDateTime", "Event date and time is required for event posts.");
                }
            }

            if (ModelState.IsValid)
            {
                blogPost.UpdatedAt = DateTime.Now;

                db.Entry(blogPost).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Details", new { id = blogPost.BlogPostId });
            }

            ViewBag.CategoryId = new SelectList(
                db.Categories.OrderBy(c => c.CategoryName).ToList(),
                "CategoryId",
                "CategoryName",
                blogPost.CategoryId
            );

            return View(blogPost);
        }

        // Loads the delete confirmation page
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult Delete(int? id)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            BlogPost blogPost = db.BlogPosts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .FirstOrDefault(p => p.BlogPostId == id);

            if (blogPost == null)
            {
                return HttpNotFound();
            }

            bool isOwner = blogPost.AuthorId == User.Identity.GetUserId();
            bool isModeratorOrAdmin = User.IsInRole("Moderator") || User.IsInRole("Admin");

            if (!isOwner && !isModeratorOrAdmin)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            return View(blogPost);
        }

        // Deletes the selected post and its comments
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Staff,Moderator,Admin")]
        public ActionResult DeleteConfirmed(int id)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            BlogPost blogPost = db.BlogPosts
                .Include(p => p.Comments)
                .FirstOrDefault(p => p.BlogPostId == id);

            if (blogPost == null)
            {
                return HttpNotFound();
            }

            bool isOwner = blogPost.AuthorId == User.Identity.GetUserId();
            bool isModeratorOrAdmin = User.IsInRole("Moderator") || User.IsInRole("Admin");

            if (!isOwner && !isModeratorOrAdmin)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            foreach (var comment in blogPost.Comments.ToList())
            {
                db.Comments.Remove(comment);
            }

            db.BlogPosts.Remove(blogPost);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Adds a comment to a post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult AddComment(int blogPostId, string content)
        {
            if (IsCurrentUserSuspended())
            {
                TempData["Error"] = "Your account is suspended. You can read posts but cannot comment.";
                return RedirectToAction("Details", new { id = blogPostId });
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Comment cannot be empty.";
                return RedirectToAction("Details", new { id = blogPostId });
            }

            if (LanguageFilter.ContainsBlockedWords(content))
            {
                TempData["Error"] = "Your comment contains unsuitable language.";
                return RedirectToAction("Details", new { id = blogPostId });
            }

            Comment comment = new Comment
            {
                BlogPostId = blogPostId,
                AuthorId = User.Identity.GetUserId(),
                Content = content,
                CreatedAt = DateTime.Now,
                UpdatedAt = null,
                IsFlagged = false
            };

            db.Comments.Add(comment);
            db.SaveChanges();

            return RedirectToAction("Details", new { id = blogPostId });
        }

        // Allows a logged-in user to flag a comment for moderator review
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult FlagComment(int id)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            Comment comment = db.Comments.Find(id);

            if (comment == null)
            {
                return HttpNotFound();
            }

            comment.IsFlagged = true;
            db.SaveChanges();

            return RedirectToAction("Details", new { id = comment.BlogPostId });
        }

        // Loads the edit comment page
        [Authorize]
        public ActionResult EditComment(int? id)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Comment comment = db.Comments.Find(id);

            if (comment == null)
            {
                return HttpNotFound();
            }

            if (comment.AuthorId != User.Identity.GetUserId())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            return View(comment);
        }

        // Saves an edited comment
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult EditComment([Bind(Include = "CommentId,Content,BlogPostId,AuthorId,CreatedAt,IsFlagged")] Comment comment)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (comment.AuthorId != User.Identity.GetUserId())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (string.IsNullOrWhiteSpace(comment.Content))
            {
                ModelState.AddModelError("Content", "Comment cannot be empty.");
            }

            if (LanguageFilter.ContainsBlockedWords(comment.Content))
            {
                ModelState.AddModelError("Content", "This comment contains unsuitable language.");
            }

            if (ModelState.IsValid)
            {
                comment.UpdatedAt = DateTime.Now;
                db.Entry(comment).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Details", new { id = comment.BlogPostId });
            }

            return View(comment);
        }

        // Deletes a comment from a post
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult DeleteComment(int id)
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            Comment comment = db.Comments.Find(id);

            if (comment == null)
            {
                return HttpNotFound();
            }

            bool isOwner = comment.AuthorId == User.Identity.GetUserId();
            bool isModeratorOrAdmin = User.IsInRole("Moderator") || User.IsInRole("Admin");

            if (!isOwner && !isModeratorOrAdmin)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            int blogPostId = comment.BlogPostId;

            db.Comments.Remove(comment);
            db.SaveChanges();

            return RedirectToAction("Details", new { id = blogPostId });
        }

        // Allows moderators and admins to review all comments
        [Authorize(Roles = "Moderator,Admin")]
        public ActionResult ModerateComments()
        {
            if (IsCurrentUserSuspended())
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            var comments = db.Comments
                .Include(c => c.Author)
                .Include(c => c.BlogPost)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(comments);
        }

        // Shows flagged comments to moderators and admins
        [Authorize(Roles = "Moderator,Admin")]
        public ActionResult ModeratorDashboard()
        {
            var flaggedComments = db.Comments
                .Include(c => c.Author)
                .Include(c => c.BlogPost)
                .Where(c => c.IsFlagged)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(flaggedComments);
        }

        // Allows moderators/admins to clear a comment flag after review
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Moderator,Admin")]
        public ActionResult MarkCommentReviewed(int id)
        {
            Comment comment = db.Comments.Find(id);

            if (comment == null)
            {
                return HttpNotFound();
            }

            comment.IsFlagged = false;
            db.SaveChanges();

            return RedirectToAction("ModeratorDashboard");
        }

        // Dispose of database resources
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}