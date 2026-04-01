namespace FarmaciaWeb.Models
{
    public class Medicamento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Descripcion { get; set; }
        public bool Estado { get; set; } // Activo/Inactivo

        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public int EstanteId { get; set; }
        public Estante Estante { get; set; }
    }
}
