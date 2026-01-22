using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class MenuColombianoFactory : IGastronomiaFactory
    {
        public Cafe CrearCafe(ILeche leche)
        {
            return new Tinto(leche); // Retorna la versión colombiana
        }

        public IPostre CrearPostre()
        {
            return new TresLeches(); // Retorna el postre colombiano
        }
    }
}