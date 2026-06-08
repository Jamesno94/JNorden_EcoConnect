using System;
using JNorden_EcoConnect.Models;
using System.Web.Mvc;

namespace JNorden_EcoConnect.Controllers
{
    public class ContactController : Controller
    {
        private EcoConnectDbContext db = new EcoConnectDbContext();

        // Loads the contact form
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // Saves the contact form message
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ContactForm model)
        {
            if (ModelState.IsValid)
            {
                // Save the message to the database
                db.ContactForms.Add(model);
                db.SaveChanges();

                return RedirectToAction("Confirmation");
            }

            return View(model);
        }

        // Shows a success message after submitting the form
        public ActionResult Confirmation()
        {
            return View();
        }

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