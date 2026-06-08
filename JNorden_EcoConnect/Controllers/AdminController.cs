using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using JNorden_EcoConnect.Models;
using JNorden_EcoConnect.Models.ViewModels;

namespace JNorden_EcoConnect.Controllers
{
    // Only admin users can access this controller
    [Authorize(Roles = "Admin")]
    public class AdminController : AccountController
    {
        // Database connection for accessing users
        private EcoConnectDbContext db = new EcoConnectDbContext();

        public AdminController() : base()
        {
        }

        public AdminController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
            : base(userManager, signInManager)
        {
        }

        // Shows all users on the admin dashboard
        public ActionResult Index()
        {
            var users = db.Users.OrderBy(u => u.RegisteredAt).ToList();
            return View(users);
        }

        // Loads the form for creating a new staff account
        [HttpGet]
        public ActionResult CreateEmployee()
        {
            CreateEmployeeViewModel employee = new CreateEmployeeViewModel
            {
                Roles = GetStaffRoleList()
            };

            return View(employee);
        }

        // Creates a new staff, moderator or admin account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateEmployee(CreateEmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Create a new employee using the details entered by the admin
                Employee employee = new Employee
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Street = model.Street,
                    City = model.City,
                    PostCode = model.PostCode,
                    PhoneNumber = model.PhoneNumber,
                    RegisteredAt = DateTime.Now,
                    EmailConfirmed = true,
                    IsActive = true,
                    IsSuspended = false,
                    EmploymentStatus = GetEmploymentStatusFromRole(model.Role)
                };

                var result = UserManager.Create(employee, model.Password);

                if (result.Succeeded)
                {
                    // Add the new employee to the selected role
                    UserManager.AddToRole(employee.Id, model.Role);
                    return RedirectToAction("Index", "Admin");
                }

                // Show identity errors if account creation fails
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error);
                }
            }

            model.Roles = GetStaffRoleList();
            return View(model);
        }

        // Loads the edit page for staff, moderator or admin users
        [HttpGet]
        public ActionResult EditStaff(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee staff = db.Users.Find(id) as Employee;

            if (staff == null)
            {
                return HttpNotFound();
            }

            return View(new EditEmployeeViewModel
            {
                Id = staff.Id,
                FirstName = staff.FirstName,
                LastName = staff.LastName,
                Street = staff.Street,
                City = staff.City,
                PostCode = staff.PostCode,
                EmailAddress = staff.Email,
                PhoneNumber = staff.PhoneNumber,
                EmploymentStatus = staff.EmploymentStatus,
                Suspended = staff.IsSuspended
            });
        }
        // Saves changes made to a staff account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditStaff(EditEmployeeViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Find the staff member using their unique ID
                Employee staff = db.Users.Find(model.Id) as Employee;

                if (staff == null)
                {
                    return HttpNotFound();
                }

                // Update staff details
                staff.FirstName = model.FirstName;
                staff.LastName = model.LastName;
                staff.Street = model.Street;
                staff.City = model.City;
                staff.PostCode = model.PostCode;
                staff.Email = model.EmailAddress;
                staff.UserName = model.EmailAddress;
                staff.PhoneNumber = model.PhoneNumber;
                staff.EmploymentStatus = model.EmploymentStatus;
                staff.IsSuspended = model.Suspended;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // Loads the edit page for customer users
        [HttpGet]
        public ActionResult EditCustomer(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Customer customer = db.Users.Find(id) as Customer;

            if (customer == null)
            {
                return HttpNotFound();
            }

            return View(customer);
        }

        // Saves changes made to a customer account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCustomer(Customer model)
        {
            if (ModelState.IsValid)
            {
                Customer customer = db.Users.Find(model.Id) as Customer;

                if (customer == null)
                {
                    return HttpNotFound();
                }

                // Update customer details
                customer.FirstName = model.FirstName;
                customer.LastName = model.LastName;
                customer.Street = model.Street;
                customer.City = model.City;
                customer.PostCode = model.PostCode;
                customer.PhoneNumber = model.PhoneNumber;
                customer.IsActive = model.IsActive;
                customer.IsSuspended = model.IsSuspended;
                customer.CustomerType = CustomerType.Customer;

                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }

        // Suspends a user but still allows them to log in and read posts
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuspendUser(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            // Move the user into the Suspended role
            RemoveAllRoles(id);
            UserManager.AddToRole(id, "Suspended");

            user.IsActive = true;
            user.IsSuspended = true;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Removes suspension and returns the user to Customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UnsuspendUser(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            RemoveAllRoles(id);
            UserManager.AddToRole(id, "Customer");

            user.IsActive = true;
            user.IsSuspended = false;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Promotes a staff user to moderator
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PromoteToModerator(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee employee = db.Users.Find(id) as Employee;

            if (employee == null)
            {
                return HttpNotFound();
            }

            // Staff can become Moderator
            RemoveAllRoles(id);
            UserManager.AddToRole(id, "Moderator");

            employee.IsActive = true;
            employee.IsSuspended = false;
            employee.EmploymentStatus = EmploymentStatus.Moderator;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Promotes a moderator user to admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PromoteToAdmin(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee employee = db.Users.Find(id) as Employee;

            if (employee == null)
            {
                return HttpNotFound();
            }

            // Moderator can become Admin
            RemoveAllRoles(id);
            UserManager.AddToRole(id, "Admin");

            employee.IsActive = true;
            employee.IsSuspended = false;
            employee.EmploymentStatus = EmploymentStatus.Admin;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Demotes an admin back to moderator
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DemoteToModerator(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee employee = db.Users.Find(id) as Employee;

            if (employee == null)
            {
                return HttpNotFound();
            }

            // Admin can be moved back to Moderator
            RemoveAllRoles(id);
            UserManager.AddToRole(id, "Moderator");

            employee.IsActive = true;
            employee.IsSuspended = false;
            employee.EmploymentStatus = EmploymentStatus.Moderator;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Demotes a moderator back to staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DemoteToStaff(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Employee employee = db.Users.Find(id) as Employee;

            if (employee == null)
            {
                return HttpNotFound();
            }

            // Moderator can be moved back to Staff
            RemoveAllRoles(id);
            UserManager.AddToRole(id, "Staff");

            employee.IsActive = true;
            employee.IsSuspended = false;
            employee.EmploymentStatus = EmploymentStatus.Staff;

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Shows the delete confirmation page
        [HttpGet]
        public ActionResult DeleteUser(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            return View(user);
        }

        // Deletes the selected user after confirmation
        [HttpPost, ActionName("DeleteUser")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteUserConfirmed(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            // Remove role links before deleting the user account
            RemoveAllRoles(id);

            db.Users.Remove(user);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Removes every role currently linked to a user
        private void RemoveAllRoles(string userId)
        {
            var roles = UserManager.GetRoles(userId);

            foreach (var role in roles.ToList())
            {
                UserManager.RemoveFromRole(userId, role);
            }
        }

        // Matches the selected role to the employee status enum
        private EmploymentStatus GetEmploymentStatusFromRole(string role)
        {
            if (role == "Admin")
            {
                return EmploymentStatus.Admin;
            }

            if (role == "Moderator")
            {
                return EmploymentStatus.Moderator;
            }

            return EmploymentStatus.Staff;
        }

        // Only staff-level roles can be created by admin
        private ICollection<SelectListItem> GetStaffRoleList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Staff", Value = "Staff" },
                new SelectListItem { Text = "Moderator", Value = "Moderator" },
                new SelectListItem { Text = "Admin", Value = "Admin" }
            };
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