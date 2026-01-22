using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeteriaSystemPatrons
{
    public class Tinto : Cafe
    {
        // El Bridge sigue funcionando: ¡El tinto puede ser con leche de almendras!
        public Tinto(ILeche leche) : base(leche) { }

        public override string Preparar()
        {
            return "Tinto cargado (Colombiano) con un toque de " + leche.ObtenerTipo();
        }
    }
}