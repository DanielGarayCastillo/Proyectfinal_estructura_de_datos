using System;
using System.Collections.Generic;
using System.Linq;

namespace Servicios
{
    public class ServicioRutas : IServicioRutas
    {
        private readonly int[,] matrizAdyacencia;
        private readonly Dictionary<string, int> nombreAIndice;
        private readonly Dictionary<int, string> indiceANombre;
        private readonly int cantidadNodos;

        public ServicioRutas()
        {
            cantidadNodos = 20;

            // Inicializar diccionarios para mapear nombres a índices y viceversa
            nombreAIndice = new Dictionary<string, int>
            {
                {"Familia Rodriguez", 0},
                {"Familia Perez", 1},
                {"Familia Morales", 2},
                {"Familia Herrera", 3},
                {"Familia Lopez 1", 4},
                {"Familia Lopez 2", 5},
                {"Familia Lopez 3", 6},
                {"Familia Jimenez", 7},
                {"Parque Norte", 8},
                {"Parque Sur", 9},
                {"Parque Central", 10},
                {"Parque Este", 11},
                {"UPI", 12},
                {"UNA", 13},
                {"Clinica 1", 14},
                {"Clinica 2", 15},
                {"Iglesia", 16},
                {"Centro Comercial Este", 17},
                {"Centro Comercial Sur", 18},
                {"Centro Comercial Oeste", 19}
            };

            indiceANombre = nombreAIndice.ToDictionary(pair => pair.Value, pair => pair.Key);

            // Inicializar matriz de adyacencia
            matrizAdyacencia = new int[cantidadNodos, cantidadNodos];

            // Llenar la matriz con valores iniciales (0 significa sin conexión directa)
            for (int i = 0; i < cantidadNodos; i++)
            {
                for (int j = 0; j < cantidadNodos; j++)
                {
                    if (i == j)
                        matrizAdyacencia[i, j] = 0;  // Distancia a sí mismo es 0
                    else
                        matrizAdyacencia[i, j] = int.MaxValue;  // Inicialmente sin conexión
                }
            }

            // Establecer conexiones basadas en el mapa
            // Conexiones desde Familia Rodriguez
            matrizAdyacencia[0, 8] = 5;  // a Parque Norte
            matrizAdyacencia[0, 10] = 8; // a Parque Central

            // Conexiones desde Familia Perez
            matrizAdyacencia[1, 10] = 3; // a Parque Central
            matrizAdyacencia[1, 16] = 6; // a Iglesia

            // Conexiones desde Familia Morales
            matrizAdyacencia[2, 9] = 4;  // a Parque Sur
            matrizAdyacencia[2, 18] = 7; // a Centro Comercial Sur

            // Conexiones desde Familia Herrera
            matrizAdyacencia[3, 10] = 2; // a Parque Central
            matrizAdyacencia[3, 14] = 5; // a Clinica 1

            // Conexiones desde Familia Lopez 1
            matrizAdyacencia[4, 8] = 3;  // a Parque Norte
            matrizAdyacencia[4, 12] = 6; // a UPI

            // Conexiones desde Familia Lopez 2
            matrizAdyacencia[5, 11] = 4; // a Parque Este
            matrizAdyacencia[5, 17] = 5; // a Centro Comercial Este

            // Conexiones desde Familia Lopez 3
            matrizAdyacencia[6, 9] = 2;  // a Parque Sur
            matrizAdyacencia[6, 19] = 6; // a Centro Comercial Oeste

            // Conexiones desde Familia Jimenez
            matrizAdyacencia[7, 11] = 3; // a Parque Este
            matrizAdyacencia[7, 13] = 4; // a UNA

            // Conexiones desde Parque Norte
            matrizAdyacencia[8, 0] = 5;  // a Familia Rodriguez
            matrizAdyacencia[8, 4] = 3;  // a Familia Lopez 1
            matrizAdyacencia[8, 10] = 4; // a Parque Central

            // Conexiones desde Parque Sur
            matrizAdyacencia[9, 2] = 4;  // a Familia Morales
            matrizAdyacencia[9, 6] = 2;  // a Familia Lopez 3
            matrizAdyacencia[9, 10] = 5; // a Parque Central
            matrizAdyacencia[9, 18] = 3; // a Centro Comercial Sur

            // Conexiones desde Parque Central
            matrizAdyacencia[10, 0] = 8; // a Familia Rodriguez
            matrizAdyacencia[10, 1] = 3; // a Familia Perez
            matrizAdyacencia[10, 3] = 2; // a Familia Herrera
            matrizAdyacencia[10, 8] = 4; // a Parque Norte
            matrizAdyacencia[10, 9] = 5; // a Parque Sur
            matrizAdyacencia[10, 11] = 3; // a Parque Este
            matrizAdyacencia[10, 16] = 4; // a Iglesia

            // Conexiones desde Parque Este
            matrizAdyacencia[11, 5] = 4; // a Familia Lopez 2
            matrizAdyacencia[11, 7] = 3; // a Familia Jimenez
            matrizAdyacencia[11, 10] = 3; // a Parque Central
            matrizAdyacencia[11, 17] = 2; // a Centro Comercial Este

            // Conexiones desde UPI
            matrizAdyacencia[12, 4] = 6; // a Familia Lopez 1
            matrizAdyacencia[12, 14] = 3; // a Clinica 1

            // Conexiones desde UNA
            matrizAdyacencia[13, 7] = 4; // a Familia Jimenez
            matrizAdyacencia[13, 15] = 3; // a Clinica 2

            // Conexiones desde Clinica 1
            matrizAdyacencia[14, 3] = 5; // a Familia Herrera
            matrizAdyacencia[14, 12] = 3; // a UPI
            matrizAdyacencia[14, 16] = 2; // a Iglesia

            // Conexiones desde Clinica 2
            matrizAdyacencia[15, 13] = 3; // a UNA
            matrizAdyacencia[15, 16] = 4; // a Iglesia

            // Conexiones desde Iglesia
            matrizAdyacencia[16, 1] = 6; // a Familia Perez
            matrizAdyacencia[16, 10] = 4; // a Parque Central
            matrizAdyacencia[16, 14] = 2; // a Clinica 1
            matrizAdyacencia[16, 15] = 4; // a Clinica 2

            // Conexiones desde Centro Comercial Este
            matrizAdyacencia[17, 5] = 5; // a Familia Lopez 2
            matrizAdyacencia[17, 11] = 2; // a Parque Este

            // Conexiones desde Centro Comercial Sur
            matrizAdyacencia[18, 2] = 7; // a Familia Morales
            matrizAdyacencia[18, 9] = 3; // a Parque Sur

            // Conexiones desde Centro Comercial Oeste
            matrizAdyacencia[19, 6] = 6; // a Familia Lopez 3
        }

        // Implementación de métodos de la interfaz IServicioRutas
        public void Dijkstra(string origen, string destino)
        {
            if (!nombreAIndice.ContainsKey(origen) || !nombreAIndice.ContainsKey(destino))
            {
                Console.WriteLine("Uno o ambos lugares no existen en el mapa.");
                return;
            }

            int nodoOrigen = nombreAIndice[origen];
            int nodoDestino = nombreAIndice[destino];

            int[] distancias = new int[cantidadNodos];
            bool[] visitados = new bool[cantidadNodos];
            int[] predecesores = new int[cantidadNodos];

            for (int i = 0; i < cantidadNodos; i++)
            {
                distancias[i] = int.MaxValue;
                visitados[i] = false;
                predecesores[i] = -1;
            }

            distancias[nodoOrigen] = 0;

            for (int count = 0; count < cantidadNodos - 1; count++)
            {
                int u = MinDistancia(distancias, visitados);
                if (u == -1) break;

                visitados[u] = true;

                for (int v = 0; v < cantidadNodos; v++)
                {
                    if (!visitados[v] && matrizAdyacencia[u, v] != int.MaxValue &&
                        distancias[u] != int.MaxValue &&
                        distancias[u] + matrizAdyacencia[u, v] < distancias[v])
                    {
                        distancias[v] = distancias[u] + matrizAdyacencia[u, v];
                        predecesores[v] = u;
                    }
                }
            }

            Console.WriteLine($"\n[Dijkstra] Ruta más corta de {origen} a {destino}:");
            if (distancias[nodoDestino] == int.MaxValue)
            {
                Console.WriteLine("No existe ruta entre estos lugares.");
            }
            else
            {
                Console.WriteLine($"Distancia total: {distancias[nodoDestino]}");
                MostrarRuta(predecesores, nodoDestino);
            }
        }

        private int MinDistancia(int[] distancias, bool[] visitados)
        {
            int min = int.MaxValue;
            int minIndice = -1;

            for (int v = 0; v < cantidadNodos; v++)
            {
                if (!visitados[v] && distancias[v] <= min)
                {
                    min = distancias[v];
                    minIndice = v;
                }
            }

            return minIndice;
        }

        private void MostrarRuta(int[] predecesores, int destino)
        {
            if (predecesores[destino] == -1)
            {
                Console.WriteLine("No hay ruta.");
                return;
            }

            Stack<int> ruta = new Stack<int>();
            int actual = destino;

            while (actual != -1)
            {
                ruta.Push(actual);
                actual = predecesores[actual];
            }

            Console.Write("Ruta: ");
            while (ruta.Count > 0)
            {
                Console.Write(indiceANombre[ruta.Pop()]);
                if (ruta.Count > 0)
                    Console.Write(" -> ");
            }
            Console.WriteLine();
        }

        public void Floyd()
        {
            int[,] distancias = new int[cantidadNodos, cantidadNodos];
            int[,] siguientes = new int[cantidadNodos, cantidadNodos];

            // Inicializar matrices
            for (int i = 0; i < cantidadNodos; i++)
            {
                for (int j = 0; j < cantidadNodos; j++)
                {
                    distancias[i, j] = matrizAdyacencia[i, j];
                    if (matrizAdyacencia[i, j] != int.MaxValue && i != j)
                        siguientes[i, j] = j;
                    else
                        siguientes[i, j] = -1;
                }
            }

            // Aplicar algoritmo de Floyd
            for (int k = 0; k < cantidadNodos; k++)
            {
                for (int i = 0; i < cantidadNodos; i++)
                {
                    for (int j = 0; j < cantidadNodos; j++)
                    {
                        if (distancias[i, k] != int.MaxValue && distancias[k, j] != int.MaxValue &&
                            distancias[i, k] + distancias[k, j] < distancias[i, j])
                        {
                            distancias[i, j] = distancias[i, k] + distancias[k, j];
                            siguientes[i, j] = siguientes[i, k];
                        }
                    }
                }
            }

            Console.WriteLine("\n[Floyd] Todas las rutas más cortas entre todos los pares:");
            for (int i = 0; i < cantidadNodos; i++)
            {
                for (int j = 0; j < cantidadNodos; j++)
                {
                    if (i != j && distancias[i, j] != int.MaxValue)
                    {
                        Console.Write($"Ruta de {indiceANombre[i]} a {indiceANombre[j]} (dist: {distancias[i, j]}): ");
                        MostrarRutaFloyd(siguientes, i, j);
                    }
                }
            }
        }

        private void MostrarRutaFloyd(int[,] siguientes, int i, int j)
        {
            if (siguientes[i, j] == -1)
            {
                Console.WriteLine("No hay ruta.");
                return;
            }

            Console.Write(indiceANombre[i]);
            while (i != j)
            {
                i = siguientes[i, j];
                Console.Write(" -> " + indiceANombre[i]);
            }
            Console.WriteLine();
        }

        public void Warshall(string origen, string destino)
        {
            if (!nombreAIndice.ContainsKey(origen) || !nombreAIndice.ContainsKey(destino))
            {
                Console.WriteLine("Uno o ambos lugares no existen en el mapa.");
                return;
            }

            int nodoOrigen = nombreAIndice[origen];
            int nodoDestino = nombreAIndice[destino];

            bool[,] alcance = new bool[cantidadNodos, cantidadNodos];

            // Inicializar matriz de alcance
            for (int i = 0; i < cantidadNodos; i++)
            {
                for (int j = 0; j < cantidadNodos; j++)
                {
                    alcance[i, j] = (matrizAdyacencia[i, j] != int.MaxValue);
                }
            }

            // Aplicar algoritmo de Warshall
            for (int k = 0; k < cantidadNodos; k++)
            {
                for (int i = 0; i < cantidadNodos; i++)
                {
                    for (int j = 0; j < cantidadNodos; j++)
                    {
                        alcance[i, j] = alcance[i, j] || (alcance[i, k] && alcance[k, j]);
                    }
                }
            }

            Console.WriteLine($"\n[Warshall] ¿Existe camino entre {origen} y {destino}?");
            if (alcance[nodoOrigen, nodoDestino])
            {
                Console.WriteLine("Sí, existe un camino entre estos lugares.");
            }
            else
            {
                Console.WriteLine("No, no existe un camino entre estos lugares.");
            }
        }

        public Dictionary<string, int> ObtenerMapaIndices()
        {
            return nombreAIndice;
        }

        public Dictionary<int, string> ObtenerMapaNombres()
        {
            return indiceANombre;
        }

        public void MostrarMatrizAdyacencia()
        {
            Console.WriteLine("\nMatriz de Adyacencia:");
            Console.Write("       ");
            for (int i = 0; i < cantidadNodos; i++)
            {
                Console.Write($"{i,-6}");
            }
            Console.WriteLine();

            for (int i = 0; i < cantidadNodos; i++)
            {
                Console.Write($"{i,-2}: ");
                for (int j = 0; j < cantidadNodos; j++)
                {
                    if (matrizAdyacencia[i, j] == int.MaxValue)
                        Console.Write($"{"INF",-6}");
                    else
                        Console.Write($"{matrizAdyacencia[i, j],-6}");
                }
                Console.WriteLine();
            }
        }

        public void MostrarLugares()
        {
            Console.WriteLine("\nLugares disponibles:");
            foreach (var lugar in nombreAIndice)
            {
                Console.WriteLine($"{lugar.Key} (índice: {lugar.Value})");
            }
        }
    }
}