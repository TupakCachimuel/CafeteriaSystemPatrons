using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms; // Importante para controlar la GUI

namespace CafeteriaSystemPatrons
{
    public class Pedido
    {
        private IEstadoPedido estadoActual;

        // Referencias a los controles de la ventana para modificarlos desde aquí
        private TextBox txtLog;
        private Label lblEstadoVisual;

        public Pedido(TextBox log, Label estadoLabel)
        {
            this.txtLog = log;
            this.lblEstadoVisual = estadoLabel;
            Reiniciar();
        }

        public void SetEstado(IEstadoPedido nuevoEstado)
        {
            this.estadoActual = nuevoEstado;
            ActualizarVisuales();
        }

        public void Reiniciar()
        {
            this.estadoActual = new EstadoPendiente();
            ActualizarVisuales();
        }

        private void ActualizarVisuales()
        {
            // Verificamos que los controles existan antes de usarlos
            if (lblEstadoVisual != null)
            {
                lblEstadoVisual.Text = estadoActual.ObtenerNombre();
                lblEstadoVisual.BackColor = estadoActual.ObtenerColor();
            }
        }

        public void Avanzar() { estadoActual.Siguiente(this); }
        public void Cancelar() { estadoActual.Cancelar(this); }

        public void Log(string mensaje)
        {
            if (txtLog != null)
            {
                txtLog.AppendText(mensaje + "\r\n");
            }
        }
    }
}
