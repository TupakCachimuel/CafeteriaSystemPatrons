using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class MenuItalianoFactory : IGastronomiaFactory
    {
        public Cafe CrearCafe(ILeche leche) { return new Cappuccino(leche); }
        public IPostre CrearPostre() { return new Tiramisu(); }
    }
}