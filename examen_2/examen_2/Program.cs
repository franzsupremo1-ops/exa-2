using System;
using System.Collections.Generic;
using System.Text;
using static examen_2.Entidades;
using static examen_2.Negocio;


namespace examen_2
{
    internal class Presentacion
    {
        static ServicioReserva servicio = new ServicioReserva();

        static void Main()
        {
            Console.WriteLine("Sistema de Reservas de Mesas\n");
            while (true)
            {
                Console.WriteLine("Opciones: 1-Crear Reserva, 2-Listar Reservas, 3-Ver Mesas Disponibles, 4-Salir");
                string opcion = Console.ReadLine();
                if (opcion == "1") CrearReserva();
                else if (opcion == "2") ListarReservas();
                else if (opcion == "3") ListarMesas();
                else break;
            }
        }

        static void CrearReserva()
        {
            Console.WriteLine("Ingrese Id de la Mesa:");
            int idMesa = int.Parse(Console.ReadLine());

            Console.WriteLine("Cliente:");
            string cliente = Console.ReadLine();

            Console.WriteLine("Fecha (yyyy-MM-dd):");
            DateTime fecha = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Hora (HH:mm):");
            TimeSpan hora = TimeSpan.Parse(Console.ReadLine());

            Reserva reserva = new Reserva
            {
                IdMesa = idMesa,
                Cliente = cliente,
                Fecha = fecha,
                Hora = hora
            };

            bool creada = servicio.CrearReserva(reserva);
            Console.WriteLine(creada ? "Reserva creada." : "Mesa ocupada en ese horario.");
        }

        static void ListarReservas()
        {
            var reservas = servicio.ListarReservas();
            Console.WriteLine("Listado de Reservas:");
            foreach (var r in reservas)
            {
                Console.WriteLine($"IdReserva: {r.Id}, Mesa: {r.IdMesa}, Cliente: {r.Cliente}, Fecha: {r.Fecha.ToShortDateString()}, Hora: {r.Hora}");
            }
        }

        static void ListarMesas()
        {
            var mesas = servicio.ObtenerMesas();
            Console.WriteLine("Mesas:");
            foreach (var m in mesas)
            {
                Console.WriteLine($"Id: {m.Id}, Capacidad: {m.Capacidad}, Estado: {m.Estado}");
            }
        }
    }
}
