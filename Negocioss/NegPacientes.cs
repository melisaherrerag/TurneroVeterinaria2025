using Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocioss
{
    public class NegPacientes
    {
        private DatosPacientes datos = new DatosPacientes();

        public DataSet ListarPacientes()
        {
            return datos.ListarPacientes();
        }

        public DataSet ListarPacientesPorCliente(int idCliente)
        {
            return datos.ListarPacientesPorCliente(idCliente);
        }
    }
}
