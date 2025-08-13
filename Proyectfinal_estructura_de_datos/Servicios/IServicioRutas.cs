using System.Collections.Generic;

namespace Servicios
{
    public interface IServicioRutas
    {
        void Dijkstra(string origen, string destino);
        void Floyd();
        void Warshall(string origen, string destino);
        Dictionary<string, int> ObtenerMapaIndices();
        Dictionary<int, string> ObtenerMapaNombres();
        void MostrarMatrizAdyacencia();
        void MostrarLugares();
    }
}