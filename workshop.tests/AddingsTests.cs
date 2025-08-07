using workshop.calculator;

namespace workshop.tests;

public class Tests
{
    

    [Test]
    public void OneAddTwoEqualsThree()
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

    }
    [TestCase(1,2,3)]
    [TestCase(2, 2, 4)]
    [TestCase(2, 3, 5)]
    public void AddingTests(int a, int b, int expectedResult)
    {
        //arrange
        Calculator calculator = new Calculator();

        //act
        var result = calculator.Add(a, b);

        //assert
        Assert.That(result, Is.EqualTo(expectedResult));
    }
}
