using System;
using System.Data;

namespace ConsoleCalculator
{
    internal class Program
    {
        static double memory = 0;

        static void Main(string[] args)
        {
            Console.Title = "Console Calculator";
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("   =======================");
            Console.WriteLine("     Console Calculator  ");
            Console.WriteLine("   =======================");
            Console.WriteLine("Type 'exit' to quit.");
            Console.WriteLine("Memory commands: M+, M-, MR, MC");
            Console.WriteLine("==================================\n");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter expression: ");
                Console.ForegroundColor = ConsoleColor.White;

                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                // Memory commands
                if (input.Equals("MC", StringComparison.OrdinalIgnoreCase))
                {
                    memory = 0;
                    Console.WriteLine("Memory cleared.");
                    continue;
                }
                if (input.Equals("MR", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Memory recall: {memory}");
                    continue;
                }
                if (input.Equals("M+", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Enter value to add to memory: ");
                    string val = Console.ReadLine();
                    if (TryCalculate(val, out double mAdd))
                    {
                        memory += mAdd;
                        Console.WriteLine($"Memory = {memory}");
                    }
                    continue;
                }
                if (input.Equals("M-", StringComparison.OrdinalIgnoreCase))
                {
                    Console.Write("Enter value to subtract from memory: ");
                    string val = Console.ReadLine();
                    if (TryCalculate(val, out double mSub))
                    {
                        memory -= mSub;
                        Console.WriteLine($"Memory = {memory}");
                    }
                    continue;
                }

                // Normal calculations
                if (input.Contains("MR"))
                {
                    // Replace MR with memory value if used in expression
                    input = input.Replace("MR", memory.ToString());
                }

                if (TryCalculate(input, out double result))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"= {result}\n");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid expression.\n");
                }

                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine("Goodbye!");
        }

        static bool TryCalculate(string expression, out double result)
        {
            result = 0;
            try
            {
                
                var dt = new DataTable();
                var value = dt.Compute(expression, null);
                result = Convert.ToDouble(value);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

