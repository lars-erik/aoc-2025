using Aoc2025.Tests.Day03;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2025.Tests.Day04;

public class Print_Department_Logistics
{
    [Test]
    [TestCaseSource(nameof(Part_One_Test_Cases))]
    public int Determines_Accessible_Rolls_Of_Paper(string input)
    {
        var matrix = input
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.ToArray()).ToArray();

        var height = matrix.Length;
        var width = matrix[0].Length;

        var debugMatrix = new char[height][];

        var available = 0;

        for (var y = 0; y < height; y++)
        {
            debugMatrix[y] = new char[width];
            for (var x = 0; x < width; x++)
            {
                var slot = matrix[y][x];
                if (slot == '@')
                {
                    var neighbourRolls = 0;
                    for (var y2 = Math.Max(0, y - 1); y2 <= Math.Min(height - 1, y + 1); y2++)
                    {
                        for (var x2 = Math.Max(0, x - 1); x2 <= Math.Min(width - 1, x + 1); x2++)
                        {
                            if (!(y2 == y && x2 == x) && matrix[y2][x2] == '@')
                            {
                                neighbourRolls++;
                            }
                        }
                    }

                    if (neighbourRolls < 4)
                    {
                        debugMatrix[y][x] = 'x';
                        available++;
                    }
                }

                if (debugMatrix[y][x] != 'x')
                {
                    debugMatrix[y][x] = slot;
                }
            }
        }

        debugMatrix.ToList().ForEach(row => TestContext.Progress.WriteLine(new String(row)));

        return available;
    }

    public static IEnumerable<TestCaseData> Part_One_Test_Cases()
    {
        yield return new TestCaseData(
            """
            ..@@.@@@@.
            @@@.@.@.@@
            @@@@@.@.@@
            @.@@@@..@.
            @@.@@@@.@@
            .@@@@@@@.@
            .@.@.@.@@@
            @.@@@.@@@@
            .@@@@@@@@.
            @.@.@@@.@.
            """
        )
        {
            ExpectedResult = 13,
            TestName = "{m}_Example"
        };

        yield return new TestCaseData
        (
            new StreamReader(typeof(Print_Department_Logistics).Assembly.GetManifestResourceStream("Aoc2025.Tests.Day04.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult()
        )
        {
            ExpectedResult = 1409,
            TestName = "{m}_Input"
        };
    }
}
