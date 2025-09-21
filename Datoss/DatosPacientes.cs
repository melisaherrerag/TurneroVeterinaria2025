using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class DatosPacientes
    {
        private string cadenaConexion = @"Server=DESKTOP-JIC85HA\SQLEXPRESS;Database=TurneroVeterinaria;Integrated Security=True;";

        public DataSet ListarPacientes()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            SqlDataAdapter adaptador = new SqlDataAdapter(
                "SELECT IdPaciente, NombreAnimal, FechaNacimiento, Raza, Peso, IdCliente FROM Pacientes",
                conexion
            );
            DataSet ds = new DataSet();
            adaptador.Fill(ds);
            return ds;
        }

        public DataSet ListarPacientesPorCliente(int idCliente)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                SqlDataAdapter adaptador = new SqlDataAdapter(
                    "SELECT IdPaciente, NombreAnimal FROM Pacientes WHERE IdCliente = @IdCliente",
                    conexion
                );

                adaptador.SelectCommand.Parameters.AddWithValue("@IdCliente", idCliente);

                DataSet ds = new DataSet();
                adaptador.Fill(ds, "Pacientes");

                return ds;
            }
        }
    }
}
