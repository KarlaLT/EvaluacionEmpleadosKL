using EmpleadosAPI.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmpleadosAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SucursalesController : ControllerBase
    {
        // Inyectar el repositorio de empleados 
        private readonly EmpleadoRepository _repository;

        public SucursalesController(EmpleadoRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            // Obtener la lista de sucursales desde el repositorio que se conecta a la DB
            var sucursales = await _repository.GetSucursalesAsync();
            return Ok(sucursales);
        }
    }
}