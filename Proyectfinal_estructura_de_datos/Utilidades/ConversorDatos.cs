using System;
using System.Collections.Generic;

namespace Utilidades
{
    public class ConversorDatas
    {
        public static int NombreAIndice(string nombre, Dictionary<string, int> mapa)
        {
            if (mapa.TryGetValue(nombre, out int indice))
                return indice;
            throw new ArgumentException($"El lugar '{nombre}' no existe en el mapa.");
        }

        public static string IndiceANombre(int indice, Dictionary<int, string> mapa)
        {
            if (mapa.TryGetValue(indice, out string nombre))
                return nombre;
            throw new ArgumentException($"El índice '{indice}' no existe en el mapa.");
        }
    }
}