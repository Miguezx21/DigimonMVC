using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace DigimonMVC.Models
{
    public class DigimonContext: DbContext
    {
        public DigimonContext() : base("name=DigimonContext")
        {
        }
        public DbSet<Digimon> Digimons { get; set; }
        public DbSet<Ataque> Ataques { get; set; }
    }
}