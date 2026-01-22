using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace CafeteriaSystemPatrons
{
    public class EstadoPreparando : IEstadoPedido
    {
        public void Siguiente(Pedido contexto)
        {
            contexto.Log("--> Mesero: El pedido está listo y servido en la mesa.");
            contexto.SetEstado(new EstadoServido());
        }

        public void Cancelar(Pedido contexto)
        {
            contexto.Log("ERROR: ¡Ya está en el horno! No se puede cancelar.");
        }

        public string ObtenerNombre() { return "COCINANDO..."; }
        public Color ObtenerColor() { return Color.Orange; }
    }
}
