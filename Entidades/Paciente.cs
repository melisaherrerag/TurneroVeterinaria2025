using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Paciente
        {
            private int idPaciente;
            private string nombreAnimal;
            private DateTime fechaNacimiento;
            private string raza;
            private decimal peso;
            private int idCliente;

            public int IdPaciente { get => idPaciente; set => idPaciente = value; }
            public string NombreAnimal { get => nombreAnimal; set => nombreAnimal = value; }
            public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
            public string Raza { get => raza; set => raza = value; }
            public decimal Peso { get => peso; set => peso = value; }
            public int IdCliente { get => idCliente; set => idCliente = value; }
        }
    }


