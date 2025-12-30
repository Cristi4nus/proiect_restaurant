using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_restaurant.Data;
using proiect_restaurant.Models;

namespace proiect_restaurant.Pages.Produse
{
    public class IndexModel : PageModel
    {
        private readonly proiect_restaurant.Data.proiect_restaurantContext _context;

        public IndexModel(proiect_restaurant.Data.proiect_restaurantContext context)
        {
            _context = context;
        }

        public IList<Produs> Produs { get; set; } = default!;
        public ProdusData ProdusD { get; set; }
        public int ProdusID { get; set; }
        public int CategorieID { get; set; }


        public async Task OnGetAsync(int? id, int? categorieID)
        {
            ProdusD = new ProdusData();
            ProdusD.Produse = await _context.Produs.Include(b => b.CategoriiProduse)
                .ThenInclude(b => b.Categorie)
                .AsNoTracking()
                .OrderBy(b => b.Nume)
                .ToListAsync();
            if (id != null)
            {
                ProdusID = id.Value;
                Produs produs = ProdusD.Produse
                    .Where(i => i.Id == id.Value).Single();
                ProdusD.Categorii= produs.CategoriiProduse.Select(s => s.Categorie);
            }
        }
    }
}