using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ProjeMVC.Models
{
    public class EntityContext : DbContext
    {
        public DbSet<Urun> Urunler { get; set; }
    }
}       