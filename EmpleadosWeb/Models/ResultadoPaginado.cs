namespace EmpleadosWeb.Models
{
    public class ResultadoPaginado
    {
        public List<EmpleadoItem> Items { get; set; } = new();
        public int TotalRegistros { get; set; }
        public int NumeroPagina { get; set; }
        public int TamanoPagina { get; set; }
    }
}
