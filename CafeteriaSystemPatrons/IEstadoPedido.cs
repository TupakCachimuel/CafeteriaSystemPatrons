using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing; //Colores

namespace CafeteriaSystemPatrons
{
    public interface IEstadoPedido
    {
        void Siguiente(Pedido contexto);
        void Cancelar(Pedido contexto);
        string ObtenerNombre();
        Color ObtenerColor();
    }
}
