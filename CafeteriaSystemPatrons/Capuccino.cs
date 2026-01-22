    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class Cappuccino : Cafe
    {
        public Cappuccino(ILeche leche) : base(leche) { }
        public override string Preparar()
        {
            return "Cappuccino espumoso con " + leche.ObtenerTipo();
        }
    }
}