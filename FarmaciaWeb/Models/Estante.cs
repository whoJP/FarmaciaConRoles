using System.ComponentModel.DataAnnotations;

namespace FarmaciaWeb.Models
{
    public class Estante
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [Display(Name = "Nombre del estante")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La ubicación es obligatoria")]
        [Display(Name = "Ubicación")]
        public string Ubicacion { get; set; }

        public ICollection<Medicamento> Medicamentos { get; set; } = new List<Medicamento>();
    }
}