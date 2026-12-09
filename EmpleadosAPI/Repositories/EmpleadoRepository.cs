using EmpleadosAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EmpleadosAPI.Repositories
{
        public class EmpleadoRepository
        {
            private readonly string _connectionString;

            public EmpleadoRepository(IConfiguration configuration)
            {
            // Obtener cadena de conexión desde appsettings.json
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Falta DefaultConnection");
            }

        // Obtener la lista de sucursales desde la base de datos
        public async Task<List<SucursalDto>> GetSucursalesAsync()
            {
                var lista = new List<SucursalDto>();

                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand("sp_GetSucursales", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                await conn.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    lista.Add(new SucursalDto
                    {
                        IdSucursal = reader.GetInt32(reader.GetOrdinal("IdSucursal")),
                        Clave = reader.GetString(reader.GetOrdinal("Clave")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre"))
                    });
                }

                return lista;
            }

        // Consultar empleados con paginación y filtros
        public async Task<PaginadoDto> ConsultarPaginadoAsync(int? idEmpleado,string? nombre,DateTime? fechaInicio,DateTime? fechaFin,string? sucursal,int numeroPagina = 1,int tamanoPagina = 5)
            {
            // Validar parámetros de paginación
            var resultado = new PaginadoDto
                {
                    NumeroPagina = numeroPagina < 1 ? 1 : numeroPagina,
                    TamanoPagina = tamanoPagina < 1 ? 5 : tamanoPagina
                };

                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand("sp_GetEmpleadosPaginado", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.Add("@IdEmpleado", SqlDbType.Int).Value = (object?)idEmpleado ?? DBNull.Value;
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = string.IsNullOrWhiteSpace(nombre) ? DBNull.Value : nombre.Trim();
                cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = (object?)fechaInicio?.Date ?? DBNull.Value;
                cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = (object?)fechaFin?.Date ?? DBNull.Value;
                cmd.Parameters.Add("@Sucursal", SqlDbType.NVarChar, 20).Value = string.IsNullOrWhiteSpace(sucursal) ? DBNull.Value : sucursal.Trim();
                cmd.Parameters.Add("@NumeroPagina", SqlDbType.Int).Value = resultado.NumeroPagina;
                cmd.Parameters.Add("@TamanoPagina", SqlDbType.Int).Value = resultado.TamanoPagina;

                await conn.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    if (resultado.TotalRegistros == 0)
                    {
                        resultado.TotalRegistros = reader.GetInt32(reader.GetOrdinal("TotalRegistros"));
                    }

                    resultado.Items.Add(new EmpleadoDto
                    {
                        IdEmpleado = reader.GetInt32(reader.GetOrdinal("IdEmpleado")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Apellidos = reader.GetString(reader.GetOrdinal("Apellidos")),
                        Direccion = reader.GetString(reader.GetOrdinal("Direccion")),
                        Edad = reader.GetInt32(reader.GetOrdinal("Edad")),
                        Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                        Sexo = reader.GetString(reader.GetOrdinal("Sexo")),
                        FechaIngreso = reader.GetDateTime(reader.GetOrdinal("FechaIngreso")),
                        Salario = reader.GetDecimal(reader.GetOrdinal("Salario")),
                        Sucursal = reader.GetString(reader.GetOrdinal("Sucursal"))
                    });
                }

                return resultado;
            }
        }
    }
