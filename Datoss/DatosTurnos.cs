using Datoss.Datoss;
using Entidadess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Datos
{
    public class DatosTurnos
    {
        private string cadenaConexion = @"Server=DESKTOP-JIC85HA\SQLEXPRESS;Database=TurneroVeterinaria;Integrated Security=True;";

        public DataSet ListarTurnos()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            SqlDataAdapter adaptador = new SqlDataAdapter("SELECT IdTurno, FechaHora, Motivo, Estado FROM Turnos", conexion);
            DataSet ds = new DataSet();
            adaptador.Fill(ds);
            return ds;
        }

        //Agregar turno
        public void AgregarTurno(Turno turno)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                string query = @"INSERT INTO Turnos (IdVeterinario, IdPaciente, IdCliente, FechaHora, Motivo, Estado)
                             VALUES (@IdVeterinario, @IdPaciente, @IdCliente, @FechaHora, @Motivo, @Estado)";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@IdVeterinario", turno.IdVeterinario);
                cmd.Parameters.AddWithValue("@IdPaciente", turno.IdPaciente);
                cmd.Parameters.AddWithValue("@IdCliente", turno.IdCliente);
                cmd.Parameters.AddWithValue("@FechaHora", turno.FechaHora);
                cmd.Parameters.AddWithValue("@Motivo", turno.Motivo);
                cmd.Parameters.AddWithValue("@Estado", turno.Estado);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //Cancelar turno 
        public void CancelarTurno(int idTurno)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                string query = "UPDATE Turnos SET Estado = 'Cancelado' WHERE IdTurno = @IdTurno";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@IdTurno", idTurno);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //Eliminar turno
        public void EliminarTurno(int idTurno)
        {
            using (SqlConnection conexion = new SqlConnection(cadenaConexion))
            {
                string query = "DELETE FROM Turnos WHERE IdTurno = @IdTurno";

                SqlCommand cmd = new SqlCommand(query, conexion);
                cmd.Parameters.AddWithValue("@IdTurno", idTurno);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
