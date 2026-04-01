namespace FarmaciaWeb.Models
{
    public class Estante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ubicacion { get; set; }

        public ICollection<Medicamento> Medicamentos { get; set; }
    }
}
