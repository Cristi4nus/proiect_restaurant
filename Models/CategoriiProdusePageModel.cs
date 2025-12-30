using Microsoft.AspNetCore.Mvc.RazorPages;
using proiect_restaurant.Data;
using proiect_restaurant.Models;

namespace proiect_restaurant.Models
{
    public class CategoriiProdusePageModel:PageModel
    {
        public List<CategorieAtribuita> CategorieAtribuitaDataList;
        public void PopulateAssignedCategorieData(proiect_restaurantContext context, Produs produs)
        {
            var allCategorii = context.Categorie;
            var produsCategorii = new HashSet<int>(produs.CategoriiProduse.Select(c => c.CategorieID));
            CategorieAtribuitaDataList = new List<CategorieAtribuita>();
            foreach (var categorie in allCategorii)
            {
                CategorieAtribuitaDataList.Add(new CategorieAtribuita
                {
                    CategorieID = categorie.ID,
                    Nume = categorie.NumeCategorie,
                    Atribuit = produsCategorii.Contains(categorie.ID)
                });
            }
        }
        public void UpdateProdusCategorii(proiect_restaurantContext context, string[] selectedCategorii, Produs produsToUpdate)
        {
            if (selectedCategorii == null)
            {
                produsToUpdate.CategoriiProduse = new List<CategorieProdus>();
                return;
            }
            var selectedCategoriiHS = new HashSet<string>(selectedCategorii);
            var produsCategorii = new HashSet<int>(produsToUpdate.CategoriiProduse.Select(c => c.Categorie.ID));
            foreach (var categorie in context.Categorie)
            {
                if (selectedCategoriiHS.Contains(categorie.ID.ToString()))
                {
                    if (!produsCategorii.Contains(categorie.ID))
                    {
                        produsToUpdate.CategoriiProduse.Add(new CategorieProdus
                        {
                            ProdusID = produsToUpdate.Id,
                            CategorieID = categorie.ID
                        });
                    }
                }
                else
                {
                    if (produsCategorii.Contains(categorie.ID))
                    {
                        CategorieProdus courseToRemove = produsToUpdate.CategoriiProduse.FirstOrDefault(i => i.CategorieID == categorie.ID)!;
                        context.Remove(courseToRemove);
                    }
                }
            }
        }
    }
}
