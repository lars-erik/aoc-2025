using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2025.Tests.Day06;

public class Trash_Compactor : AocTestBase
{
    [TestCaseSource(nameof(Part_01_Cases))]
    public long Have_Us_Solve_Math_Homework(string input)
    {
        var lines = input.Split(Environment.NewLine).Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries)).ToArray();
        var operands = lines[..^1].Select(row => row.Select(long.Parse).ToArray()).ToArray();
        var operators = lines[^1];
        var results = new long[operators.Length];
        for (var i = 0; i < operators.Length; i++) // Per regnestykke
        {
            var op = operators[i][0];
            var result = operands[0][i];
            for (var j = 1; j < operands.Length; j++) // Per linje
            {
                result = op switch
                {
                    '+' => result + operands[j][i],
                    '-' => result - operands[j][i],
                    '*' => result * operands[j][i],
                    '/' => result / operands[j][i],
                    _ => throw new Exception($"Unknown operator {op}.")
                };
            }
            results[i] = result;
        }

        return results.Sum();
    }

    [TestCaseSource(nameof(Part_02_Cases))]
    public long Have_Us_Solve_Math_Homework_Like_Cephalopods(string input)
    {
        var lines = input.Split(Environment.NewLine).ToArray();
        var operators = lines[^1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var operands = new long[operators.Length][];

        var digits = lines.Length - 2;
        var operandIndex = operands.Length - 1;
        var currentOperands = new List<long>();
        for (var x = lines[0].Length - 1; x >= 0; x--)
        {
            long operand = 0;
            var exp = 0;
            for (var y = digits; y >= 0; y--)
            {
                var @char = lines[y][x];
                if (@char != ' ')
                {
                    var multiplier = (long)Math.Pow(10, exp++);
                    var digit = @char - 48;
                    operand += digit * multiplier;
                }
            }

            if (operand > 0)
            {
                currentOperands.Add(operand);
            }
            else
            {
                operands[operandIndex--] = currentOperands.ToArray();
                currentOperands.Clear();
            }
        }
        operands[0] = currentOperands.ToArray();

        var results = new long[operators.Length];
        for (var i = 0; i < operators.Length; i++) // Per regnestykke
        {
            var op = operators[i][0];
            var result = operands[i][0];
            for (var j = 1; j < operands[i].Length; j++) // Per kolonne
            {
                result = op switch
                {
                    '+' => result + operands[i][j],
                    '-' => result - operands[i][j],
                    '*' => result * operands[i][j],
                    '/' => result / operands[i][j],
                    _ => throw new Exception($"Unknown operator {op}.")
                };
            }
            results[i] = result;
        }

        return results.Sum();
    }

    const string SampleInput =
        """
        123 328  51 64 
         45 64  387 23 
          6 98  215 314
        *   +   *   +  
        """;

    public static IEnumerable<TestCaseData> Part_01_Cases() => CreateTestCases(typeof(Trash_Compactor), SampleInput, 4277556, 4412382293768);
    public static IEnumerable<TestCaseData> Part_02_Cases() => CreateTestCases(typeof(Trash_Compactor), SampleInput, 3263827, 7858808482092);
}
