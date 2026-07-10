namespace CalculatorAPI.Models;

public class CalculationRequest
{
    public string Operation { get; set; } = string.Empty;
    public List<double> Numbers { get; set; } = new();
}
