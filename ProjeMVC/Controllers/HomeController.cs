using ProjeMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjeMVC.Controllers
{
    public class HomeController : Controller
    {
        EntityContext entityContext = new EntityContext();
        Urun urun = new Urun();
        
        // GET: Home
        
        public ActionResult Index()
        {
            return View();
        }

        
        public ActionResult About()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Products(string UrunAdi, string Aciklama, double Fiyat)
        {
            urun.UrunAdi = UrunAdi;
            urun.Aciklama = Aciklama;
            urun.Fiyat = Fiyat;

            entityContext.Urunler.Add(urun);
            entityContext.SaveChanges();
            return Redirect("/Home/Products");
        }

        public ActionResult Products()
        {
            return View();
        }

        public ActionResult Store()
        {
            List<Urun> urunler = entityContext.Urunler.ToList();

            return View(urunler);
        }

        public ActionResult UrunDetay(int id)
        {
            var urun = entityContext.Urunler.Where(u => u.Id == id).FirstOrDefault();
            return View(urun);
        }

        public ActionResult Contact()
        {
            return View();
        }
    }
}