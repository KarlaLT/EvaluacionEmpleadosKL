using EmpleadosAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmpleadosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        // Inyectar el repositorio de empleados
        private readonly EmpleadoRepository _repository;

        public EmpleadosController(EmpleadoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? idEmpleado,[FromQuery] string? nombre,[FromQuery] DateTime? fechaInicio,[FromQuery] DateTime? fechaFin,[FromQuery] string? sucursal,
            [FromQuery] int numeroPagina = 1,[FromQuery] int tamanoPagina = 5)
        {
            // Llamar al método del repositorio para obtener los empleados con paginación y filtros
            var data = await _repository.ConsultarPaginadoAsync(idEmpleado, nombre, fechaInicio, fechaFin, sucursal, numeroPagina, tamanoPagina);

            return Ok(data);
        }
    }
}
