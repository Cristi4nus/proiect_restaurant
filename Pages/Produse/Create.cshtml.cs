using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using proiect_restaurant.Data;
using proiect_restaurant.Models;

namespace proiect_restaurant.Pages.Produse
{
    public class CreateModel : CategoriiProdusePageModel
    {
        private readonly proiect_restaurant.Data.proiect_restaurantContext _context;

        public CreateModel(proiect_restaurant.Data.proiect_restaurantContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            var produs = new Produs();
            produs.CategoriiProduse = new List<CategorieProdus>();
            PopulateAssignedCategorieData(_context, produs);
            return Page();
        }

        [BindProperty]
        public Produs Produs { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(string[] categoriiSelectate)
        {
            var produs = new Produs
            {
                Nume = Produs.Nume,
                Descriere = Produs.Descriere,
                Pret = Produs.Pret,
                Alergeni = Produs.Alergeni
            };

            _context.Produs.Add(produs);
            await _context.SaveChangesAsync();
            if (categoriiSelectate != null)
            {
                produs.CategoriiProduse = new List<CategorieProdus>();

                foreach (var categorie in categoriiSelectate)
                {
                    produs.CategoriiProduse.Add(new CategorieProdus
                    {
                        ProdusID = produs.Id,
                        CategorieID = int.Parse(categorie)
                    });
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }

    }
}

