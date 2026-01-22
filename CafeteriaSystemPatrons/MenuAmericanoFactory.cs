using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class MenuAmericanoFactory : IGastronomiaFactory
    {
        public Cafe CrearCafe(ILeche leche) { return new Latte(leche); }
        public IPostre CrearPostre() { return new Cheesecake(); }
    }
}