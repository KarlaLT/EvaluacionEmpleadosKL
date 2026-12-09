namespace EmpleadosWeb.Models
{
    public class EmpleadoItem
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public int Edad { get; set; }
        public string Telefono { get; set; } = string.Empty;
        public string Sexo { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public decimal Salario { get; set; }
        public string Sucursal { get; set; } = string.Empty;
    }
}
