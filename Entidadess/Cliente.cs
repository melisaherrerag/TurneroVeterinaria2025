using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidadess
{
    public class Cliente
    {
        #region Atributos  
        private int idCliente;
        private string nombreCompleto;
        private string dni;
        private string telefono;
        private string email;
        private string direccion;
        private bool activo;
        #endregion

        #region Constructor  
        public Cliente()
        {
            idCliente = 0;
            nombreCompleto = string.Empty;
            dni = string.Empty;
            telefono = string.Empty;
            email = string.Empty;
            direccion = string.Empty;
            activo = true;
        }
        #endregion

        #region Propiedades / Encapsulamiento  
    public int IdCliente
    {
        get { return idCliente; }
        set { idCliente = value; }
    }

    public string NombreCompleto
    {
        get { return nombreCompleto; }
        set { nombreCompleto = value; }
    }

    public string DNI
    {
        get { return dni; }
        set { dni = value; }
    }

    public string Telefono
    {
        get { return telefono; }
        set { telefono = value; }
    }

    public string Email
    {
        get { return email; }
        set { email = value; }
    }

    public string Direccion
    {
        get { return direccion; }
        set { direccion = value; }
    }

    public bool Activo
    {
        get { return activo; }
        set { activo = value; }
    }

        
        
        #endregion
    }
}

    

