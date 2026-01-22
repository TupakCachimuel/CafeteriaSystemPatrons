using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class LecheEntera : ILeche
    {
        public string ObtenerTipo() { return "Leche Entera"; }
    }
}