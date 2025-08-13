using InterfazGrafica;
using Servicios;
using System;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Crear instancia del servicio
        IServicioRutas servicioRutas = new ServicioRutas();

        // Iniciar la aplicación con el formulario principal
        Application.Run(new FormularioPrincipal(servicioRutas));
    }
}