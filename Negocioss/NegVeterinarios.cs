using Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocioss
{
    public class NegVeterinarios
    {
        private DatosVeterinarios datos = new DatosVeterinarios();

        public DataSet ListarVeterinario()
        {
            return datos.ListarVeterinarios();
        }
    }
}
