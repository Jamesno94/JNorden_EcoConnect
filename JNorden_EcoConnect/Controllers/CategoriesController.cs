using JNorden_EcoConnect.Models;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace JNorden_EcoConnect.Controllers
{
    // Only moderators and admins can manage categories
    [Authorize(Roles = "Moderator,Admin")]
    public class CategoriesController : Controller
    {
        // Database connection
        private EcoConnectDbContext db = new EcoConnectDbContext();

        // Shows all categories
        public ActionResult Index()
        {
            var categories = db.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View(categories);
        }

        // Loads the create category page
        public ActionResult Create()
        {
            return View();
        }

        // Saves a new category
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // Loads the edit category page
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Category category = db.Categories.Find(id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // Saves category changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(category);
        }

        // Loads the delete confirmation page
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Category category = db.Categories
                .Include(c => c.BlogPosts)
                .FirstOrDefault(c => c.CategoryId == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // Deletes the selected category if it has no posts
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category category = db.Categories
                .Include(c => c.BlogPosts)
                .FirstOrDefault(c => c.CategoryId == id);

            if (category == null)
            {
                return HttpNotFound();
            }

            // Prevent deleting categories that are already being used
            if (category.BlogPosts != null && category.BlogPosts.Any())
            {
                ModelState.AddModelError("", "This category cannot be deleted because it is linked to existing posts.");
                return View(category);
            }

            db.Categories.Remove(category);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Dispose of the database connection when the controller is disposed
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