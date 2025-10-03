using api1002.Models.catEmpleados;
using System.Data;
using System.Data.SqlClient;

namespace api1002.Data
{
    public class clsCatEmpleadosData
    {
        private readonly string conexion;
        public clsCatEmpleadosData(IConfiguration configuration)
        {
            conexion = configuration.GetConnectionString("CadenaSQL")!;
        }

        public async Task<List<clsCatEmpleados>> ListaEmpleados()
        {
            List<clsCatEmpleados> lista = new List<clsCatEmpleados>();
            using (var con = new SqlConnection(conexion))
            {
                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_listaEmpleados", con);
                cmd.CommandType = CommandType.StoredProcedure;
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        lista.Add(new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                            strEstatus = reader["ESTATUS"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public async Task<clsCatEmpleados> ObtenerEmpleado(int pintIdEmpleado)
        {

            clsCatEmpleados objEmpleado = new clsCatEmpleados();

            using (var con = new SqlConnection(conexion))
            {

                await con.OpenAsync();
                SqlCommand cmd = new SqlCommand("sp_obtenerEmpleado", con);
                cmd.Parameters.AddWithValue("@IdEmpleado", pintIdEmpleado);

                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        objEmpleado = new clsCatEmpleados
                        {
                            intIdEmpleado = Convert.ToInt32(reader["IDEMPLEADO"]),
                            strNombreCompleto = reader["NOMBRECOMPLETO"].ToString(),
                            strCorreo = reader["CORREO"].ToString(),
                            dblSueldo = Convert.ToDouble(reader["SUELDO"]),
                            strFechaContratacion = reader["FECHACONTRATO"].ToString(),
                            strEstatus = reader["ESTATUS"].ToString()
                        };
                    }
                };
            }
            return objEmpleado;
        }
    }
}
