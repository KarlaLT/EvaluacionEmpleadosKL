namespace EmpleadosWeb.Models
{
    public class EmpleadosFiltradosViewModel
    {
        public int? IdEmpleado { get; set; }
        public string? Nombre { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
        public string? Sucursal { get; set; }
        public int NumeroPagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 5;

        public List<SucursalItem> Sucursales { get; set; } = new();
        public List<EmpleadoItem> Empleados { get; set; } = new();
        public int TotalRegistros { get; set; }
        public int TotalPaginas => TamanoPagina > 0
            ? (int)Math.Ceiling((double)TotalRegistros / TamanoPagina)
            : 0;
    }
}
