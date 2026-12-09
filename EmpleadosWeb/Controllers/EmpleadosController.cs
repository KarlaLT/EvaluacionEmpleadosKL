using EmpleadosWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;

namespace EmpleadosWeb.Controllers;

public class EmpleadosController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public EmpleadosController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    //index para get empleados con paginacion y filtros
    [HttpGet]
    public async Task<IActionResult> Index(EmpleadosFiltradosViewModel model)
    {
        model.TamanoPagina = 5;
        model.NumeroPagina = model.NumeroPagina < 1 ? 1 : model.NumeroPagina;

        var client = _httpClientFactory.CreateClient("EmpleadosApi");

        // primero cargar sucursales desde el api
        var sucursales = await client.GetFromJsonAsync<List<SucursalItem>>("api/sucursales") ?? new();
        model.Sucursales = sucursales;

        //construir select list para el dropdown de sucursales
        ViewBag.SucursalesSelect = new SelectList(
            sucursales,
            nameof(SucursalItem.Clave),
            nameof(SucursalItem.Nombre),
            model.Sucursal);

        // querystring con filtros y paginación
        var queryParams = new List<string>
        {
            $"numeroPagina={model.NumeroPagina}",
            $"tamanoPagina={model.TamanoPagina}"
        };

        if (model.IdEmpleado.HasValue)
            queryParams.Add($"idEmpleado={model.IdEmpleado.Value}");

        if (!string.IsNullOrWhiteSpace(model.Nombre))
            queryParams.Add($"nombre={Uri.EscapeDataString(model.Nombre.Trim())}");

        if (model.FechaInicio.HasValue)
            queryParams.Add($"fechaInicio={model.FechaInicio.Value:yyyy-MM-dd}");

        if (model.FechaFin.HasValue)
            queryParams.Add($"fechaFin={model.FechaFin.Value:yyyy-MM-dd}");

        if (!string.IsNullOrWhiteSpace(model.Sucursal))
            queryParams.Add($"sucursal={Uri.EscapeDataString(model.Sucursal.Trim())}");

        var url = "api/empleados?" + string.Join("&", queryParams);
        var resultado = await client.GetFromJsonAsync<ResultadoPaginado>(url);

        // asignar los resultados al modelo de vista
        if (resultado is not null)
        {
            model.Empleados = resultado.Items;
            model.TotalRegistros = resultado.TotalRegistros;
        }

        return View(model);
    }
}