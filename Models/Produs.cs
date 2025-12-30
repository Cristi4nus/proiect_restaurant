using System.ComponentModel.DataAnnotations;

namespace proiect_restaurant.Models
{
    public class Produs
    {
        public int Id { get; set; }
        [Display(Name = "Denumire")]
        public string Nume { get; set; }
        public string Descriere { get; set; }
        public int Pret { get; set; }
        public string Alergeni { get; set; }
        public ICollection<CategorieProdus>? CategoriiProduse { get; set; }
    }
}
