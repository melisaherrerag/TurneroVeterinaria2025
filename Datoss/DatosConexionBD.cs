using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datoss
{
    using System;
    using System.Data;
    using System.Data.SqlClient;

    namespace Datoss
    {
        public class DatosConexionBD
        {
            // Cadena de conexión
            private const string cadenaConexion = @"Server=DESKTOP-JIC85HA\SQLEXPRESS;Database=TurneroVeterinaria;Trusted_Connection=True;";



            // Objeto para manejar la conexión
            protected SqlConnection conexion;



            // Constructor: inicializa la conexión con la cadena
            public DatosConexionBD()
            {
                conexion = new SqlConnection(cadenaConexion);
            }



            // Método para abrir la conexión a la base de datos
            public void AbrirConexion()
            {
                try
                {
                    if (conexion.State == ConnectionState.Broken || conexion.State == ConnectionState.Closed)
                        conexion.Open();
                }
                catch (Exception e)
                {
                    throw new Exception("Error al tratar de abrir la conexión", e);
                }
            }

            // Método para cerrar conexión
            public void CerrarConexion()
            {
                try
                {
                    if (conexion.State == ConnectionState.Open)
                        conexion.Close();
                }
                catch (Exception e)
                {
                    throw new Exception("Error al tratar de cerrar la conexión", e);
                }
            }
        }
    }

}



