namespace Modelos
{
    public class Conexiones
    {
        public int Origen { get; set; }
        public int Destino { get; set; }
        public int Distancia { get; set; }

        public Conexiones(int origen, int destino, int distancia)
        {
            Origen = origen;
            Destino = destino;
            Distancia = distancia;
        }

        public override string ToString()
        {
            return $"Conexión: {Origen} -> {Destino} (Distancia: {Distancia})";
        }
    }
}