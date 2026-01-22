using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public abstract class Cafe
    {
        protected ILeche leche;
        public Cafe(ILeche leche) { this.leche = leche; }
        public abstract string Preparar();
    }
}
