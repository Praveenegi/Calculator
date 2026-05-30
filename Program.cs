using System;
using Calculator.Domain.Services;
using Calculator.Application.UseCases;
using Calculator.Utilities; 

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            
            ICalculatorService calculatorService = new CalculatorService();
            CalculateUseCase calculateUseCase = new CalculateUseCase(calculatorService);

            Console.WriteLine("=== Clean Architecture Calculator ===");

            while (true)
            {
                
                Console.WriteLine("\nEnter first number:");
                int num1 = InputHelper.ReadInt();

                Console.WriteLine("Enter an operation (+, -, *, /) or type 'exit':");
                string operation = InputHelper.ReadString();

                if (operation.ToLower() == "exit") break;

                Console.WriteLine("Enter second number:");
                int num2 = InputHelper.ReadInt();

                try
                {
                    
                    double result = calculateUseCase.Execute(operation, num1, num2);
                    Console.WriteLine($"\nResult: {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                }

                Console.WriteLine("\n-----------------------------------");
            }

            Console.WriteLine("Goodbye!");
        }
    }
}