using System;
using System.Collections.Generic;

namespace Utilidades
{
    public class ValidadorEntrada
    {
        public static bool ValidarLugar(string lugar, Dictionary<string, int> lugaresValidos)
        {
            return lugaresValidos.ContainsKey(lugar);
        }

        public static bool ValidarOpcionMenu(string entrada, out int opcion)
        {
            return int.TryParse(entrada, out opcion) && opcion >= 1 && opcion <= 5;
        }

        public static bool ValidarOrigenDestinoDiferentes(string origen, string destino)
        {
            return !origen.Equals(destino, StringComparison.OrdinalIgnoreCase);
        }
    }
}