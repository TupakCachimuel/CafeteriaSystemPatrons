using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class Latte : Cafe
    {
        public Latte(ILeche leche) : base(leche) { }
        public override string Preparar()
        {
            return "Latte suave con " + leche.ObtenerTipo();
        }
    }
}