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
           
            private List<Mesa> mesas = new List<Mesa>();

            public RepositorioMesas()
            {
             
                mesas.Add(new Mesa { Id = 1, Capacidad = 4, Estado = "Disponible" });
                mesas.Add(new Mesa { Id = 2, Capacidad = 2, Estado = "Disponible" });
            }

            
            public List<Mesa> ObtenerMesas()
            {
                return mesas;
            }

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
         
            private List<Reserva> reservas = new List<Reserva>();

         
            public void GuardarReserva(Reserva reserva)
            {
                reserva.Id = reservas.Count + 1;
                reservas.Add(reserva);
            }

       
            public List<Reserva> ObtenerReservas()
            {
                return reservas;
            }

         
            public bool EstaDisponible(int idMesa, DateTime fecha, TimeSpan hora)
            {
                foreach (var reserva in reservas)
                {
                    bool mismaMesa = reserva.IdMesa == idMesa;
                    bool mismaFecha = reserva.Fecha.Date == fecha.Date;
                    bool mismaHora = reserva.Hora == hora;

                    if (mismaMesa && mismaFecha && mismaHora)
                        return false; 
                }
                return true;
            }
        }
    }
}
