namespace EmpleadosAPI.Models
{
    public class PaginadoDto
    {
        public List<EmpleadoDto> Items { get; set; } = new();
        public int TotalRegistros { get; set; }
        public int NumeroPagina { get; set; }
        public int TamanoPagina { get; set; }
        public int TotalPaginas => TamanoPagina > 0
            ? (int)Math.Ceiling((double)TotalRegistros / TamanoPagina)
            : 0;
    }
}
