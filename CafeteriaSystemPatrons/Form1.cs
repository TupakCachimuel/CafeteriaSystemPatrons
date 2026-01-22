using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CafeteriaSystemPatrons
{
    public partial class Form1 : Form
    {
        private Pedido pedido;
        private IGastronomiaFactory fabricaActual;
        private ILeche lecheActual;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicializar el objeto Pedido conectándolo a la interfaz
            pedido = new Pedido(txtLog, lblEstado);

         
            cmbEstilo.SelectedIndex = -1;
            cmbLeche.SelectedIndex = -1;

            cmbEstilo.Text = "...";
            cmbLeche.Text = "...";
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            // VALIDACIÓN DE SEGURIDAD
            // Si el índice es -1, significa que no eligió nada.
            if (cmbEstilo.SelectedIndex == -1 || cmbLeche.SelectedIndex == -1)
            {
                MessageBox.Show("¡Ojo! Debes seleccionar un Estilo y un Tipo de Leche primero.",
                                "Faltan datos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; // Detiene la ejecución aquí para que no falle abajo
            }
            // 1. Limpieza y Reinicio (Patrón State: Volvemos a PENDIENTE)
            txtLog.Clear();
            pedido.Reiniciar();

            // ---------------------------------------------------------
            // PATRÓN ABSTRACT FACTORY: Selección de la Familia de Productos
            // ---------------------------------------------------------

            // Verificamos que haya algo seleccionado para evitar errores
            if (cmbEstilo.SelectedItem == null || cmbLeche.SelectedItem == null)
            {
                MessageBox.Show("Por favor selecciona un estilo y un tipo de leche.");
                return;
            }

            string estilo = cmbEstilo.SelectedItem.ToString();

            if (estilo == "Italiano")
            {
                fabricaActual = new MenuItalianoFactory();
            }
            else if (estilo == "Americano")
            {
                fabricaActual = new MenuAmericanoFactory();
            }
            else if (estilo == "Colombiano")
            {
                // Esto solo funciona si creaste la clase MenuColombianoFactory
                fabricaActual = new MenuColombianoFactory();
            }
            else
            {
                // Por defecto (si hubiera algún error)
                fabricaActual = new MenuItalianoFactory();
            }

            // ---------------------------------------------------------
            // PATRÓN BRIDGE: Selección de la Implementación (Ingrediente)
            // ---------------------------------------------------------
            string tipoLeche = cmbLeche.SelectedItem.ToString();

            if (tipoLeche == "Leche Entera")
            {
                lecheActual = new LecheEntera();
            }
            else if (tipoLeche == "Leche de Almendras")
            {
                lecheActual = new LecheAlmendras();
            }
            else
            {
                lecheActual = new LecheEntera(); // Default
            }

            // ---------------------------------------------------------
            // EJECUCIÓN: Creación de objetos desacoplados
            // ---------------------------------------------------------

            Cafe miCafe = fabricaActual.CrearCafe(lecheActual);
            IPostre miPostre = fabricaActual.CrearPostre();

            // Mostrar en pantalla
            pedido.Log("=== PEDIDO INICIADO ===");
            pedido.Log("Estilo seleccionado: " + estilo);
            pedido.Log("------------------------------");
            pedido.Log("BEBIDA: " + miCafe.Preparar());
            pedido.Log("POSTRE: " + miPostre.Comer());
            pedido.Log("------------------------------");
            pedido.Log("Estado actual: PENDIENTE (Espera a que cocina lo tome)");
        }
        private void btnAvanzar_Click(object sender, EventArgs e)
        {
            // Delegamos al patrón State
            pedido.Avanzar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Delegamos al patrón State
            pedido.Cancelar();
        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblEstado_Click(object sender, EventArgs e)
        {

        }

        private void cmbLeche_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbEstilo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
