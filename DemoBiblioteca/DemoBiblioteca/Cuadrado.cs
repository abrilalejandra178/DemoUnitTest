using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoBiblioteca
{
    public class Cuadrado : Figura
    {
        public decimal lado { get; set; }

        public Cuadrado(decimal lado)
        {
            this.lado = lado;
        }
        public override decimal area() => lado * lado;
        public override decimal perimetro() => lado * 4;
    }
}