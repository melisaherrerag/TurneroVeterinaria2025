using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DatosClientes
    {
        private string cadenaConexion = @"Server=DESKTOP-JIC85HA\SQLEXPRESS;Database=TurneroVeterinaria;Integrated Security=True;";

        public DataSet ListarClientes()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            SqlDataAdapter adaptador = new SqlDataAdapter("SELECT IdCliente, NombreCompleto, DNI, Telefono, Email, Direccion, Activo FROM Clientes", conexion);
            DataSet ds = new DataSet();
            adaptador.Fill(ds);
            return ds;
        }
    }
}
