using Microsoft.VisualStudio.TestTools.UnitTesting;
using DemoBiblioteca; // Esto conecta con tu otra librería

namespace DemoPruebaUnitaria
{
    [TestClass]
    public class TestUnitCuadrado
    {
        [TestMethod]
        public void TestAreaCuadrado()
        {
            // 1. Arrange (Organizar): Preparamos los datos
            decimal lado = 10;
            decimal esperado = 100;
            var cuadrado = new Cuadrado(lado);

            // 2. Act (Actuar): Ejecutamos el método
            decimal resultado = cuadrado.area();

            // 3. Assert (Verificar): Comprobamos si es 100
            Assert.AreEqual(esperado, resultado, "El cálculo del área es incorrecto.");
        }
    }
}