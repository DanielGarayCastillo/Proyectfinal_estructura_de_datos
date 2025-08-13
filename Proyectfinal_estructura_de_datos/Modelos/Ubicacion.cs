namespace Modelos
{
    public class Ubicacion
    {
        public string Nombre { get; set; }
        public int Indice { get; set; }

        public Ubicacion(string nombre, int indice)
        {
            Nombre = nombre;
            Indice = indice;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}