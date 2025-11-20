using System;
using System.Collections.Generic;
using System.Text;
using static examen_2.Entidades;

namespace examen_2
{
    internal class Datos
    {
        public class RepositorioMesas
        {
            // Lista donde guardamos las mesas
            private List<Mesa> mesas = new List<Mesa>();

            public RepositorioMesas()
            {
                // Agregamos dos mesas al iniciar
                mesas.Add(new Mesa { Id = 1, Capacidad = 4, Estado = "Disponible" });
                mesas.Add(new Mesa { Id = 2, Capacidad = 2, Estado = "Disponible" });
            }

            // Devuelve todas las mesas
            public List<Mesa> ObtenerMesas()
            {
                return mesas;
            }

            // Busca una mesa por su Id y la devuelve. Si no existe, devuelve null
            public Mesa ObtenerMesaPorId(int id)
            {
                foreach (var mesa in mesas)
                {
                    if (mesa.Id == id)
                        return mesa;
                }
                return null;
            }
        }

        public class RepositorioReservas
        {
            // Lista donde guardamos las reservas
            private List<Reserva> reservas = new List<Reserva>();

            // Guarda una reserva y le asigna un Id automático
            public void GuardarReserva(Reserva reserva)
            {
                reserva.Id = reservas.Count + 1;
                reservas.Add(reserva);
            }

            // Devuelve todas las reservas
            public List<Reserva> ObtenerReservas()
            {
                return reservas;
            }

            // Comprueba si una mesa está disponible para la fecha y hora indicadas
            public bool EstaDisponible(int idMesa, DateTime fecha, TimeSpan hora)
            {
                foreach (var reserva in reservas)
                {
                    bool mismaMesa = reserva.IdMesa == idMesa;
                    bool mismaFecha = reserva.Fecha.Date == fecha.Date;
                    bool mismaHora = reserva.Hora == hora;

                    if (mismaMesa && mismaFecha && mismaHora)
                        return false; // No está disponible
                }
                return true; // Está disponible
            }
        }
    }
}
