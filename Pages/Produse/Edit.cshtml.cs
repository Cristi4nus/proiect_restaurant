using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proiect_restaurant.Data;
using proiect_restaurant.Models;

namespace proiect_restaurant.Pages.Produse
{
    public class EditModel : CategoriiProdusePageModel
    {
        private readonly proiect_restaurant.Data.proiect_restaurantContext _context;

        public EditModel(proiect_restaurant.Data.proiect_restaurantContext context)
        {
            _context = context;
        }

        [BindProperty]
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
            PopulateAssignedCategorieData(_context, produs);
            Produs = produs;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int? id,string[] selectedCategorii)
        {
            if (id == null)
            {
                return NotFound();
            }
            var produsToUpdate = await _context.Produs
            .Include(i => i.CategoriiProduse)
            .ThenInclude(i => i.Categorie)
            .FirstOrDefaultAsync(s => s.Id == id);
            if (produsToUpdate == null)
            {
                return NotFound();
            }
            if (await TryUpdateModelAsync<Produs>(
            produsToUpdate,
            "Produs",
            i => i.Nume,
            i => i.Pret,i =>i.Descriere, i =>i.Alergeni))
            {
                UpdateProdusCategorii(_context, selectedCategorii, produsToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            UpdateProdusCategorii(_context, selectedCategorii, produsToUpdate);
            PopulateAssignedCategorieData(_context, produsToUpdate);
            return Page();
        }
    }
}
