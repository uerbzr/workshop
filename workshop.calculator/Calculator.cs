

namespace workshop.calculator;

public class Calculator
{
    private List<string> _transactions = new List<string>();

    public int Add(int a, int b)
    {
        _transactions.Add($"{a}+{b}={a+b}");
        return a + b;
    }

    public int Multiply(int a, int b)
    {
        return a * b;
    }
    public List<string> Transactions { get { return _transactions; } }
}
