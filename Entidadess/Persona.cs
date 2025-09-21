using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidadess
{
    public class Persona
    {
        #region Atributos
        private string nombreCompleto;
        private string telefono;
        #endregion

        #region Constructor
        public Persona()
        {
            nombreCompleto = string.Empty;
            telefono = string.Empty;
        }
        #endregion

        #region Propiedades / Encapsulamiento
        public string NombreCompleto
        {
            get { return nombreCompleto; }
            set { nombreCompleto = value; }
        }

        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }
        #endregion
    }

}

    

