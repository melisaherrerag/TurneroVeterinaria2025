using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Turno
        {
            private int idTurno;
            private int idVeterinario;
            private int idPaciente;
            private int idCliente;
            private DateTime fechaHora;
            private string motivo;
            private string estado;

            public int IdTurno { get => idTurno; set => idTurno = value; }
            public int IdVeterinario { get => idVeterinario; set => idVeterinario = value; }
            public int IdPaciente { get => idPaciente; set => idPaciente = value; }
            public int IdCliente { get => idCliente; set => idCliente = value; }
            public DateTime FechaHora { get => fechaHora; set => fechaHora = value; }
            public string Motivo { get => motivo; set => motivo = value; }
            public string Estado { get => estado; set => estado = value; }
        }
    }

