namespace proiect_restaurant.Models
{
    public class ProdusData
    {
        public IEnumerable<Produs> Produse { get; set;}
        public IEnumerable<Categorie> Categorii { get; set; }
        public IEnumerable<CategorieProdus> CategoriiProduse { get; set; }
    }
}
