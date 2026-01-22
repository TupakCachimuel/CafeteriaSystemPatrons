using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace CafeteriaSystemPatrons
{
    public class EstadoServido : IEstadoPedido
    {
        public void Siguiente(Pedido contexto)
        {
            contexto.Log("--> Cliente: Gracias, estaba delicioso. (Fin del proceso)");
        }

        public void Cancelar(Pedido contexto)
        {
            contexto.Log("ERROR: Ya te lo comiste, no se puede cancelar.");
        }

        public string ObtenerNombre() { return "SERVIDO"; }
        public Color ObtenerColor() { return Color.Green; }
    }
}
