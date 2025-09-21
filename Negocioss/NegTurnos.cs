using Datos;
using Datoss;
using Entidadess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Negocios
{
    public class NegTurnos
    {
        private DatosTurnos datos = new DatosTurnos();

        public DataSet ListarTurnos()
        {
            return datos.ListarTurnos();
        }

        public void AgregarTurno(Turno turno)
        {
            datos.AgregarTurno(turno);
        }

        public void CancelarTurno(int idTurno)
        {
            datos.CancelarTurno(idTurno);
        }

        public void EliminarTurno(int idTurno)
        {
            datos.EliminarTurno(idTurno);
        }
    }
}


