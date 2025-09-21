using System.Data;
using System.Data.SqlClient;
namespace Datos
{
    public class DatosConexionBD
    { 
        protected SqlConnection conexion;
        
        public string cadenaConexion = @"Server=DESKTOP-JIC85HA\SQLEXPRESS (SQL Server 16.0.1000 - DESKTOP-JIC85HA\Meli Herrera)=TurneroVeterinaria;Trusted_Connection=True;";

        public DatosConexionBD()
        {
            conexion = new SqlConnection(cadenaConexion);
        }

        public void AbrirConexion()
        {
            if (conexion.State == ConnectionState.Closed || conexion.State == ConnectionState.Broken)
                conexion.Open();
        }

        public void CerrarConexion()
        {
            if (conexion.State == ConnectionState.Open)
                conexion.Close();
        }
    }
}
    

