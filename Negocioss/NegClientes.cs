using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Datos;

namespace Negocios
{
    public class NegClientes
    {
        private DatosClientes datos = new DatosClientes();

        public DataSet ListarClientes()
        {
            return datos.ListarClientes();
        }
    }
}

