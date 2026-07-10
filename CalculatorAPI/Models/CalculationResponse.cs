namespace CalculatorAPI.Models;

public class CalculationResponse
{
    public double Result { get; set; }
    public string Operation { get; set; } = string.Empty;
    public List<double> Numbers { get; set; } = new();
    public bool Success { get; set; } = true;
    public string? ErrorMessage { get; set; }
}
