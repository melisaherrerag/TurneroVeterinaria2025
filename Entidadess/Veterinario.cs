using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidadess
{
    public class Veterinario : Persona
    {
        #region Atributos
        private int idVeterinario;
        private string cuil;
        private string especialidad;
        private bool activo;
        #endregion

        #region Constructor
        public Veterinario()
        {
            idVeterinario = 0;
            cuil = string.Empty;
            especialidad = string.Empty;
            activo = true;
        }
        #endregion

        #region Propiedades
        public int IdVeterinario
        {
            get { return idVeterinario; }
            set { idVeterinario = value; }
        }

        public string CUIL
        {
            get { return cuil; }
            set { cuil = value; }
        }

        public string Especialidad
        {
            get { return especialidad; }
            set { especialidad = value; }
        }

        public bool Activo
        {
            get { return activo; }
            set { activo = value; }
        }
        #endregion
    }

}


