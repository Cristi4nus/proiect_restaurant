using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using proiect_restaurant.Data;
using proiect_restaurant.Models;

namespace proiect_restaurant.Pages.Categorii
{
    public class IndexModel : PageModel
    {
        private readonly proiect_restaurant.Data.proiect_restaurantContext _context;

        public IndexModel(proiect_restaurant.Data.proiect_restaurantContext context)
        {
            _context = context;
        }

        public IList<Categorie> Categorie { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Categorie = await _context.Categorie.ToListAsync();
        }
    }
}
