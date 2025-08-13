using System;
using Servicios;
using Utilidades;

namespace Interfaz
{
    public class MenuConsola : IMenuPrincipal
    {
        private readonly IServicioRutas servicioRutas;

        public MenuConsola(IServicioRutas servicio)
        {
            servicioRutas = servicio;
        }

        public void MostrarMenu()
        {
            Console.WriteLine("Sistema de Rutas Inteligentes en una Ciudad Simulada");
            Console.WriteLine("=====================================================");

            servicioRutas.MostrarLugares();

            while (true)
            {
                Console.WriteLine("\nOpciones:");
                Console.WriteLine("1. Encontrar la ruta más corta entre dos lugares (Dijkstra)");
                Console.WriteLine("2. Mostrar todas las rutas más cortas (Floyd)");
                Console.WriteLine("3. Verificar si existe un camino entre dos lugares (Warshall)");
                Console.WriteLine("4. Mostrar matriz de adyacencia");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                string entrada = Console.ReadLine();

                if (!ValidadorEntrada.ValidarOpcionMenu(entrada, out int opcion))
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        EjecutarDijkstra();
                        break;
                    case 2:
                        EjecutarFloyd();
                        break;
                    case 3:
                        EjecutarWarshall();
                        break;
                    case 4:
                        MostrarMatrizAdyacencia();
                        break;
                    case 5:
                        Console.WriteLine("¡Gracias por usar el Sistema de Rutas Inteligentes!");
                        return;
                }
            }
        }

        public void EjecutarDijkstra()
        {
            Console.Write("Ingrese lugar de origen: ");
            string origen = Console.ReadLine();
            Console.Write("Ingrese lugar de destino: ");
            string destino = Console.ReadLine();

            if (!ValidadorEntrada.ValidarLugar(origen, servicioRutas.ObtenerMapaIndices()))
            {
                Console.WriteLine($"El lugar '{origen}' no existe en el mapa.");
                return;
            }

            if (!ValidadorEntrada.ValidarLugar(destino, servicioRutas.ObtenerMapaIndices()))
            {
                Console.WriteLine($"El lugar '{destino}' no existe en el mapa.");
                return;
            }

            if (!ValidadorEntrada.ValidarOrigenDestinoDiferentes(origen, destino))
            {
                Console.WriteLine("El origen y destino deben ser diferentes.");
                return;
            }

            servicioRutas.Dijkstra(origen, destino);
        }

        public void EjecutarFloyd()
        {
            servicioRutas.Floyd();
        }

        public void EjecutarWarshall()
        {
            Console.Write("Ingrese lugar de origen: ");
            string origen = Console.ReadLine();
            Console.Write("Ingrese lugar de destino: ");
            string destino = Console.ReadLine();

            if (!ValidadorEntrada.ValidarLugar(origen, servicioRutas.ObtenerMapaIndices()))
            {
                Console.WriteLine($"El lugar '{origen}' no existe en el mapa.");
                return;
            }

            if (!ValidadorEntrada.ValidarLugar(destino, servicioRutas.ObtenerMapaIndices()))
            {
                Console.WriteLine($"El lugar '{destino}' no existe en el mapa.");
                return;
            }

            servicioRutas.Warshall(origen, destino);
        }

        public void MostrarMatrizAdyacencia()
        {
            servicioRutas.MostrarMatrizAdyacencia();
        }
    }
}