using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Bootcamp2_AspMVC.Controllers
{
    public class AccountController : Controller
    {
        // GET: /<controller>/
        public IActionResult Logout()
        {
            return View("Login");
        }

        public IActionResult Login()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Login(string username,string password)
        {


            if (username == "osama" && password == "777")
            {
                return RedirectToAction("Index", "Home");

            }

            ViewBag.Error = "لاء انت بتهزر تاكد اسم المستخدم وكلمه السر وماتقودتشمره تانيه ";
                return View();



        }


    }
}

