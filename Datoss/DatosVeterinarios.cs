using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DatosVeterinarios
    {
        private string cadenaConexion = @"Server=DESKTOP-JIC85HA\SQLEXPRESS;Database=TurneroVeterinaria;Integrated Security=True;";

        public DataSet ListarVeterinarios()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            SqlDataAdapter adaptador = new SqlDataAdapter(
                "SELECT IdVeterinario, NombreCompleto, CUIL, Especialidad, Telefono, Activo FROM Veterinarios",
                conexion
            );
            DataSet ds = new DataSet();
            adaptador.Fill(ds);
            return ds;
        }
    }
}
