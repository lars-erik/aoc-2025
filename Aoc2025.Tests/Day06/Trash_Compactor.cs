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

    const string SampleInput =
        """
        123 328  51 64 
         45 64  387 23 
          6 98  215 314
        *   +   *   +  
        """;

    public static IEnumerable<TestCaseData> Part_01_Cases() => CreateTestCases(typeof(Trash_Compactor), SampleInput, 4277556, 42);
}
