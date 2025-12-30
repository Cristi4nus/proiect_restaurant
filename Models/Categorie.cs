namespace proiect_restaurant.Models
{
    public class Categorie
    {
        public int ID { get; set; }
        public string NumeCategorie { get; set; }
        public ICollection<CategorieProdus>? CategorieProduse { get; set; }
    }
}
