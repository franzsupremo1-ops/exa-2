using System;
using System.Collections.Generic;
using System.Text;
using static examen_2.Datos;
using static examen_2.Entidades;

namespace examen_2
{
    internal class Negocio
    {
        public class ServicioReserva
        {
            private RepositorioMesas repoMesas = new RepositorioMesas();
            private RepositorioReservas repoReservas = new RepositorioReservas();

            public bool CrearReserva(Reserva reserva)
            {
                if (repoReservas.EstaDisponible(reserva.IdMesa, reserva.Fecha, reserva.Hora))
                {
                    repoReservas.GuardarReserva(reserva);
                    return true;
                }
                return false;
            }

            public List<Reserva> ListarReservas()
            {
                return repoReservas.ObtenerReservas();
            }

            public List<Mesa> ObtenerMesas()
            {
                return repoMesas.ObtenerMesas();
            }
        }
    }
}
