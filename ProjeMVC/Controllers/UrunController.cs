using ProjeMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProjeMVC.Controllers
{
    public class UrunController : Controller
    {
        // GET: Urun
        public ActionResult Urun()
        {
            //string[] urunler = { "Laptop","Klavye", "Mouse", "Kasa", "Tablet"};

            //List<Urun> urunler = new List<Urun>()
            //{
            //    new Urun(){UrunId = 1, UrunAdi="OPPO A81",Aciklama="Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since the 1500s, when an unknown printer took a galley of type and scrambled it to make a type specimen book.",Fiyat=10000,Satistami=true},
            //    new Urun(){UrunId = 2, UrunAdi="OPPO A52",Aciklama="Android Akıllı Telefon",Fiyat=12000,Satistami=true},
            //    new Urun(){UrunId = 3, UrunAdi="SAMSUNG A54",Aciklama="Android Akıllı Telefon",Fiyat=9000,Satistami=false},
            //    new Urun(){UrunId = 4, UrunAdi="IPHONE 6",Aciklama="IOS Akıllı Telefon",Fiyat=10000,Satistami=true},
            //    new Urun(){UrunId = 5, UrunAdi="IPHONE 7",Aciklama="IOS Akıllı Telefon",Fiyat=20000,Satistami=false},
            //    new Urun(){UrunId = 6, UrunAdi="IPHONE 13",Aciklama="IOS Akıllı Telefon",Fiyat=90000,Satistami=true},
            //    new Urun(){UrunId = 7, UrunAdi="OPPO A81",Aciklama="Android Akıllı Telefon",Fiyat=10000,Satistami=true},
            //    new Urun(){UrunId = 8, UrunAdi="OPPO A52",Aciklama="Android Akıllı Telefon",Fiyat=12000,Satistami=true},
            //    new Urun(){UrunId = 9, UrunAdi="SAMSUNG A54",Aciklama="Android Akıllı Telefon",Fiyat=9000,Satistami=false},
            //    new Urun(){UrunId = 10, UrunAdi="IPHONE 6",Aciklama="IOS Akıllı Telefon",Fiyat=10000,Satistami=true},
            //    new Urun(){UrunId = 11, UrunAdi="IPHONE 7",Aciklama="IOS Akıllı Telefon",Fiyat=20000,Satistami=false},
            //    new Urun(){UrunId = 12, UrunAdi="IPHONE 13",Aciklama="IOS Akıllı Telefon",Fiyat=90000,Satistami=true}

            //};

            //List<Kategori> kategoriler = new List<Kategori>() 
            //{ 
            //    new Kategori(){KategoriId=1, KategoriAdi="Telefon"},
            //    new Kategori(){KategoriId=2, KategoriAdi="Bilgisayar"},
            //    new Kategori(){KategoriId=3, KategoriAdi="Tablet"},
            //    new Kategori(){KategoriId=4, KategoriAdi="Televizyon"},
            //    new Kategori(){KategoriId=5, KategoriAdi="Beyaz Eşya"}
            //};

            //ViewBag.UrunSayisi = urunler.Count();
            //ViewBag.Kategoriler = kategoriler;

            return View();
        }
    }
}