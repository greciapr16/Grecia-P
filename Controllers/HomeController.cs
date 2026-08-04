using diagrama3.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace Proyectoweb3C.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Página de descripcion para tu aplicación";
            ViewBag.Count = 10;

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult LogIn()
        {
            return View();
        }

        public ActionResult UserList()
        {
            Model1 db = new Model1();
            return View(db.Users.ToList());
        }

        public ActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public ActionResult LogIn(User user)
        {
            List<User> users = new List<User>();

            Model1 db = new Model1();

            users = db.Users.ToList();

            if (users.Any(x => x.Email == user.Email && x.Password == user.Password))
            {
                // ViewBag.Response = "Inicio de sesion exitoso";
                Session["Email"] = user.Email;
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Response = "Correo o contrasena incorrectos";
                return View();
            }
        }
        [HttpPost]
        public ActionResult SignUp(User user)
        {
            Model1 db = new Model1();

            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("LogIn", "Home");
            }

            return View();
        }

        public ActionResult LogOut()
        {
            Session["Email"] = null;
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Delete(int Id)
        {
            Model1 db = new Model1();
            User user = db.Users.Find(Id);
            db.Users.Remove(user);
            db.SaveChanges();

            return RedirectToAction("UserList", "Home");
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(User user)
        {
            Model1 db = new Model1();

            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("UserList", "Home");
            }

            return View();
        }

        public ActionResult Details(int Id)
        {
            Model1 db = new Model1();

            User user = db.Users.Find(Id);

            return View(user);
        }

        public ActionResult Edit(int Id)
        {
            Model1 db = new Model1();

            User user = db.Users.Find(Id);

            return View(user);
        }

        [HttpPost]
        public ActionResult Edit(User user)
        {
            Model1 db = new Model1();

            if (ModelState.IsValid)
            {
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("UserList", "Home");
            }

            return View(user);
        }
    }
}