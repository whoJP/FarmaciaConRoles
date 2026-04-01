namespace FarmaciaWeb.Models
{
    public class DashboardViewModel
    {
        public int TotalMedicamentos { get; set; }
        public int MedicamentosVencidos { get; set; }
        public int MedicamentosPorVencer30 { get; set; }
        public int MedicamentosPorVencer60 { get; set; }
        public int MedicamentosPorVencer90 { get; set; }
        public int ProductosBajoStock { get; set; }
        public int TotalCategorias { get; set; }
        public int TotalEstantes { get; set; }
        public int MedicamentosActivos { get; set; }
        public int MedicamentosInactivos { get; set; }

        // Para gráficos
        public List<MedicamentoPorCategoria> MedicamentosPorCategoria { get; set; }
        public List<MedicamentoPorEstante> MedicamentosPorEstante { get; set; }
    }

    public class MedicamentoPorCategoria
    {
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
    }

    public class MedicamentoPorEstante
    {
        public string Estante { get; set; }
        public int Cantidad { get; set; }
    }
}