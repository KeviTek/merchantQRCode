using MechantQRCode.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MechantQRCode.Data
{
    public class Bddcontext : DbContext
    {
        public DbSet<adminUser> userAdmin { get; set; }
        public DbSet<userMarchant> utilisateur { get; set; }
    }
}