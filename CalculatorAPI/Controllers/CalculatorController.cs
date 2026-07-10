using Microsoft.AspNetCore.Mvc;
using CalculatorAPI.Models;
using CalculatorAPI.Services;

namespace CalculatorAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculatorController : ControllerBase
{
    private readonly ICalculatorService _calculatorService;

    public CalculatorController(ICalculatorService calculatorService)
    {
        _calculatorService = calculatorService;
    }

    [HttpPost("calculate")]
    public ActionResult<CalculationResponse> Calculate([FromBody] CalculationRequest request)
    {
        try
        {
            if (request.Numbers == null || request.Numbers.Count < 2)
            {
                return BadRequest(new CalculationResponse
                {
                    Success = false,
                    ErrorMessage = "At least 2 numbers are required"
                });
            }

            var numbers = request.Numbers.ToArray();
            double result = 0;

            switch (request.Operation?.ToLower())
            {
                case "add":
                case "+":
                    result = _calculatorService.Add(numbers);
                    break;
                case "subtract":
                case "-":
                    result = _calculatorService.Subtract(numbers);
                    break;
                case "multiply":
                case "*":
                    result = _calculatorService.Multiply(numbers);
                    break;
                case "divide":
                case "/":
                    result = _calculatorService.Divide(numbers);
                    break;
                default:
                    return BadRequest(new CalculationResponse
                    {
                        Success = false,
                        ErrorMessage = "Invalid operation. Supported: add, subtract, multiply, divide"
                    });
            }

            return Ok(new CalculationResponse
            {
                Result = result,
                Operation = request.Operation ?? "",
                Numbers = request.Numbers,
                Success = true
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new CalculationResponse
            {
                Success = false,
                ErrorMessage = ex.Message
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new CalculationResponse
            {
                Success = false,
                ErrorMessage = "An unexpected error occurred: " + ex.Message
            });
        }
    }

    [HttpGet("health")]
    public ActionResult<object> Health()
    {
        return Ok(new { status = "healthy" });
    }
}
