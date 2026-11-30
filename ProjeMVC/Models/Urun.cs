using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjeMVC.Models
{
    public class Urun
    {
        public int Id { get; set; }
        public string UrunAdi { get; set; }
        public string Aciklama { get; set; }
        public double Fiyat { get; set; }

    }
}