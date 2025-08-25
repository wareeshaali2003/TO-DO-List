using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        ZABCEntities db = new ZABCEntities();

        public ActionResult Index()
        {
            var tasks = db.Tasks.ToList();
            return View(tasks);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }
        
        [HttpPost]
        public ActionResult Complete(int id)
        {
            var task = db.Tasks.FirstOrDefault(x => x.Id == id);
            if (task != null)
            {
                task.IsCompleted = "YES";
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Task task)
        {
                db.Tasks.Add(task);
                db.SaveChanges();
                return RedirectToAction("Index");
           
        }
        [HttpPost]
        public ActionResult Delete(int id)
        {
            var task = db.Tasks.Find(id);
            if (task != null)
            {
                db.Tasks.Remove(task);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}