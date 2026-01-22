using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace CafeteriaSystemPatrons
{
    public class EstadoPendiente : IEstadoPedido
    {
        public void Siguiente(Pedido contexto)
        {
            contexto.Log("--> Cocina: Pedido recibido. Iniciando preparación...");
            contexto.SetEstado(new EstadoPreparando());
        }

        public void Cancelar(Pedido contexto)
        {
            contexto.Log("--> Pedido Cancelado.");
            contexto.Reiniciar();
        }

        public string ObtenerNombre() { return "PENDIENTE"; }
        public Color ObtenerColor() { return Color.Red; }
    }
}