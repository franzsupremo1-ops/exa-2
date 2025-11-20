using System;
using System.Collections.Generic;
using System.Text;

namespace examen_2
{
    internal class Entidades
    {
        public class Mesa
        {
            public int Id { get; set; }
            public int Capacidad { get; set; }
            public string Estado { get; set; } 
        }

        public class Reserva
        {
            public int Id { get; set; }
            public int IdMesa { get; set; }
            public string Cliente { get; set; }
            public DateTime Fecha { get; set; }
            public TimeSpan Hora { get; set; }
        }
    }
}
