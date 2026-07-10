namespace CalculatorAPI.Services;

public interface ICalculatorService
{
    double Add(params double[] numbers);
    double Subtract(params double[] numbers);
    double Multiply(params double[] numbers);
    double Divide(params double[] numbers);
}

public class CalculatorService : ICalculatorService
{
    public double Add(params double[] numbers)
    {
        return numbers.Sum();
    }

    public double Subtract(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;
        return numbers.Aggregate((a, b) => a - b);
    }

    public double Multiply(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;
        return numbers.Aggregate((a, b) => a * b);
    }

    public double Divide(params double[] numbers)
    {
        if (numbers.Length == 0) return 0;
        
        var result = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] == 0)
                throw new ArgumentException("Division by zero is not allowed");
            result /= numbers[i];
        }
        return result;
    }
}
