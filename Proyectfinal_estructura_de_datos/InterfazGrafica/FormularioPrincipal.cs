using Servicios;
using System;
using System.Drawing;
using System.IO;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace InterfazGrafica
{
    public partial class FormularioPrincipal : Form  // <-- Heredar de Form
    {
        private readonly IServicioRutas servicioRutas;

        // Controles del formulario
        private ComboBox comboBoxOrigen;
        private ComboBox comboBoxDestino;
        private Button btnDijkstra;
        private Button btnFloyd;
        private Button btnWarshall;
        private Button btnMatriz;
        private TextBox txtResultados;

        public FormularioPrincipal(IServicioRutas servicio)
        {
            servicioRutas = servicio;
            InitializeComponent();
            ConfigurarFormulario();
        }

        private void InitializeComponent()
        {
            this.comboBoxOrigen = new ComboBox();
            this.comboBoxDestino = new ComboBox();
            this.btnDijkstra = new Button();
            this.btnFloyd = new Button();
            this.btnWarshall = new Button();
            this.btnMatriz = new Button();
            this.txtResultados = new TextBox();
            this.SuspendLayout();

            // comboBoxOrigen
            this.comboBoxOrigen.FormattingEnabled = true;
            this.comboBoxOrigen.Location = new Point(120, 20);
            this.comboBoxOrigen.Size = new Size(200, 23);
            this.comboBoxOrigen.TabIndex = 1;

            // comboBoxDestino
            this.comboBoxDestino.FormattingEnabled = true;
            this.comboBoxDestino.Location = new Point(120, 60);
            this.comboBoxDestino.Size = new Size(200, 23);
            this.comboBoxDestino.TabIndex = 2;

            // btnDijkstra
            this.btnDijkstra.Location = new Point(20, 100);
            this.btnDijkstra.Size = new Size(100, 30);
            this.btnDijkstra.TabIndex = 3;
            this.btnDijkstra.Text = "Dijkstra";
            this.btnDijkstra.UseVisualStyleBackColor = true;
            this.btnDijkstra.Click += new EventHandler(this.BtnDijkstra_Click);

            // btnFloyd
            this.btnFloyd.Location = new Point(130, 100);
            this.btnFloyd.Size = new Size(100, 30);
            this.btnFloyd.TabIndex = 4;
            this.btnFloyd.Text = "Floyd";
            this.btnFloyd.UseVisualStyleBackColor = true;
            this.btnFloyd.Click += new EventHandler(this.BtnFloyd_Click);

            // btnWarshall
            this.btnWarshall.Location = new Point(240, 100);
            this.btnWarshall.Size = new Size(100, 30);
            this.btnWarshall.TabIndex = 5;
            this.btnWarshall.Text = "Warshall";
            this.btnWarshall.UseVisualStyleBackColor = true;
            this.btnWarshall.Click += new EventHandler(this.BtnWarshall_Click);

            // btnMatriz
            this.btnMatriz.Location = new Point(350, 100);
            this.btnMatriz.Size = new Size(100, 30);
            this.btnMatriz.TabIndex = 6;
            this.btnMatriz.Text = "Ver Matriz";
            this.btnMatriz.UseVisualStyleBackColor = true;
            this.btnMatriz.Click += new EventHandler(this.BtnMatriz_Click);

            // txtResultados
            this.txtResultados.Location = new Point(20, 150);
            this.txtResultados.Multiline = true;
            this.txtResultados.ScrollBars = ScrollBars.Vertical;
            this.txtResultados.Size = new Size(740, 400);
            this.txtResultados.TabIndex = 7;

            // FormularioPrincipal
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(782, 561);
            this.Controls.Add(this.txtResultados);
            this.Controls.Add(this.btnMatriz);
            this.Controls.Add(this.btnWarshall);
            this.Controls.Add(this.btnFloyd);
            this.Controls.Add(this.btnDijkstra);
            this.Controls.Add(this.comboBoxDestino);
            this.Controls.Add(this.comboBoxOrigen);
            this.Name = "FormularioPrincipal";
            this.Text = "Sistema de Rutas Inteligentes";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigurarFormulario()
        {
            // Agregar etiquetas
            var lblOrigen = new Label { Text = "Origen:", Location = new Point(20, 23), Width = 100 };
            var lblDestino = new Label { Text = "Destino:", Location = new Point(20, 63), Width = 100 };

            this.Controls.Add(lblOrigen);
            this.Controls.Add(lblDestino);

            // Llenar ComboBox con lugares
            var lugares = servicioRutas.ObtenerMapaIndices().Keys;
            comboBoxOrigen.Items.AddRange(lares.ToArray()); // Error: 'lares' no existe
            comboBoxDestino.Items.AddRange(lares.ToArray()); // Error: 'lares' no existe
        }

        private void BtnDijkstra_Click(object sender, EventArgs e)
        {
            if (comboBoxOrigen.SelectedItem == null || comboBoxDestino.SelectedItem == null)
            {
                MessageBox.Show("Seleccione origen y destino", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string origen = comboBoxOrigen.SelectedItem.ToString();
            string destino = comboBoxDestino.SelectedItem.ToString();

            // Redirigir la salida de consola al TextBox
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            servicioRutas.Dijkstra(origen, destino);
            txtResultados.Text = stringWriter.ToString();
        }

        private void BtnFloyd_Click(object sender, EventArgs e)
        {
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            servicioRutas.Floyd();
            txtResultados.Text = stringWriter.ToString();
        }

        private void BtnWarshall_Click(object sender, EventArgs e)
        {
            if (comboBoxOrigen.SelectedItem == null || comboBoxDestino.SelectedItem == null)
            {
                MessageBox.Show("Seleccione origen y destino", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string origen = comboBoxOrigen.SelectedItem.ToString();
            string destino = comboBoxDestino.SelectedItem.ToString();

            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            servicioRutas.Warshall(origen, destino);
            txtResultados.Text = stringWriter.ToString();
        }

        private void BtnMatriz_Click(object sender, EventArgs e)
        {
            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            servicioRutas.MostrarMatrizAdyacencia();
            txtResultados.Text = stringWriter.ToString();
        }
    }
}