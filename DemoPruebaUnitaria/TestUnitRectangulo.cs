using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using DemoBiblioteca;

namespace DemoPruebaUnitaria
{
    [TestClass]
    public class TestUnitRectangulo
    {
        [TestMethod]
        public void TestAreaRectangulo()
        {
            // Arrange
            decimal base_ = 10;
            decimal altura = 5;
            decimal esperado = 50;
            var rectangulo = new Rectangulo(base_, altura);

            // Act
            decimal resultado = rectangulo.area();

            // Assert
            Assert.AreEqual(esperado, resultado, "El área del rectángulo debería ser 50.");
        }
    }
}