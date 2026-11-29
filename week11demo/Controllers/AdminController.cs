using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AuthorizationAndAuthentication.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            //HttpCookie StudentCookies = new HttpCookie("StudentCookies");
            //StudentCookies.Value = "hello";
            //StudentCookies.Expires = DateTime.Now.AddHours(1);
            //Response.Cookies.Add(StudentCookies);
            return View();
        }
    }
}