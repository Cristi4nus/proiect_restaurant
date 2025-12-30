using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using proiect_restaurant.Models;

namespace proiect_restaurant.Data
{
    public class proiect_restaurantContext : DbContext
    {
        public proiect_restaurantContext (DbContextOptions<proiect_restaurantContext> options)
            : base(options)
        {
        }

        public DbSet<proiect_restaurant.Models.Produs> Produs { get; set; } = default!;
        public DbSet<proiect_restaurant.Models.Categorie> Categorie { get; set; } = default!;
    }
}
