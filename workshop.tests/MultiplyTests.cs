using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using workshop.calculator;

namespace workshop.tests
{
    public class MultiplyTests
    {
        [Test]
        public void TwoTimesTwoEqualsFour()
        {
            //arrange
            Calculator calculator = new Calculator();

            //act
            var result = calculator.Multiply(2, 2);
            //assert
            Assert.That(result, Is.EqualTo(4));
        }
    }
}
