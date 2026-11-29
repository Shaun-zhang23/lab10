using AuthorizationAndAuthentication.Models;
using AuthorizationAndAuthentication.ViewModels;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace AuthorizationAndAuthentication.Controllers
{
    public class UsersAdminController : Controller
    {
        public UsersAdminController() { }

        public UsersAdminController(ApplicationUserManager userManager, ApplicationRoleManager roleManager)
        {
            UserManager = userManager;
            RoleManager = roleManager;
        }


        private ApplicationRoleManager _roleManager;
        private ApplicationUserManager _userManager;


        public ApplicationRoleManager RoleManager
        {
            get
            {
                return _roleManager ?? HttpContext.GetOwinContext().Get<ApplicationRoleManager>();
            }
            private set
            {
                _roleManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        // GET: UsersAdmin
        public async System.Threading.Tasks.Task<ActionResult> Index()
        {
            return View(await UserManager.Users.ToArrayAsync());
        }

        // GET: UsersAdmin/Details/5
        public async Task<ActionResult> Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var user = await UserManager.FindByIdAsync(id);
            ViewBag.RoleNames = await UserManager.GetRolesAsync(user.Id);
            return View(user);
        }

        // GET: UsersAdmin/Create
        public async Task<ActionResult> Create()
        {
            ViewBag.RoleId = new SelectList(await RoleManager.Roles.ToListAsync(), "Name", "Name");
            return View();
        }

        // POST: UsersAdmin/Create
        [HttpPost]
        public async Task<ActionResult> Create(ViewModels.RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                var user = UserManager.FindByEmail(registerViewModel.Email);
                if (user == null)
                {

                    user = new ApplicationUser
                    {
                        UserName = registerViewModel.Email,
                        Email = registerViewModel.Email,
                        FirstName = registerViewModel.FirstName,
                        LastName = registerViewModel.LastName,
                        DateOfBirth = registerViewModel.DateOfBirth,
                        Address = registerViewModel.Address,
                        SelectedRoles = registerViewModel.SelectedRoles
                    };
                    var result = UserManager.Create(user, registerViewModel.Password);
                    result = UserManager.SetLockoutEnabled(user.Id, false);
                }

                var rolesForUser = UserManager.GetRoles(user.Id);
                if (!rolesForUser.Contains(user.SelectedRoles))
                {
                    var roleresult = UserManager.AddToRole(user.Id, user.SelectedRoles);
                    if (!roleresult.Succeeded)
                    {
                        ModelState.AddModelError("", roleresult.Errors.First());
                        return View();
                    }
                }

                return RedirectToAction("Index");
            }
            return View();
        }

        // GET: UsersAdmin/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UsersAdmin/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: UsersAdmin/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UsersAdmin/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
