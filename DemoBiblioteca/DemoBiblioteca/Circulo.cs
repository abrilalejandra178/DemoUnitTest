using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace DemoBiblioteca
{
    public class Circulo : Figura
    {
        public decimal radio { get; set; }

        public Circulo(decimal radio)
        {
            this.radio = radio;
        }

        public override decimal area()
        {
            // Fórmula: π * r²
            // Usamos Math.PI y convertimos a decimal
            return (decimal)Math.PI * (radio * radio);
        }

        public override decimal perimetro()
        {
            // Fórmula: 2 * π * r
            return 2 * (decimal)Math.PI * radio;
        }
    }
}