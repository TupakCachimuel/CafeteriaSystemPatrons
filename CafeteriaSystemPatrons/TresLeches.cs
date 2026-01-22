using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class TresLeches : IPostre
    {
        public string Comer() { return "Pastel de Tres Leches (Estilo Colombiano)"; }
    }
}