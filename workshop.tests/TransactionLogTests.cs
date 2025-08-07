using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using workshop.calculator;

namespace workshop.tests
{
    public class TransactionLogTests
    {
        [Test]
        public void TransactionTest()
        {
            //arrange
            int a = 1;
            int b = 2;
            int result = 0;
            int expectedResult = 3;
            Calculator calculator = new Calculator();

            //act
            result = calculator.Add(a, b);

            //assert
            Assert.That(result, Is.EqualTo(expectedResult));
            Assert.That(calculator.Transactions.Count, Is.EqualTo(1));
        }
    }
}
