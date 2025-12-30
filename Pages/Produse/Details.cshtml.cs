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
    public class DetailsModel : PageModel
    {
        private readonly proiect_restaurant.Data.proiect_restaurantContext _context;

        public DetailsModel(proiect_restaurant.Data.proiect_restaurantContext context)
        {
            _context = context;
        }

        public Produs Produs { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var produs = await _context.Produs
                .Include(p => p.CategoriiProduse)
                .ThenInclude(cp => cp.Categorie)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (produs == null)
            {
                return NotFound();
            }
            else
            {
                Produs = produs;
            }
            return Page();
        }
    }
}
