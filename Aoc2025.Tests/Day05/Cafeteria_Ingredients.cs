using Aoc2025.Tests.Day04;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aoc2025.Tests.Day05;

internal class Cafeteria_Ingredients
{
    [Test]
    [TestCaseSource(nameof(Part_One_Test_Cases))]
    public long Counts_Fresh_Ingredients(string input)
    {
        Console.WriteLine(nameof(Day05));

        var inputParts = input.Split(Environment.NewLine + Environment.NewLine);
        
        var ranges = inputParts[0]
            .Split(Environment.NewLine)
            .Select(x => x
                .Split('-')
                .Select(y => Convert.ToInt64(y))
                .ToArray()
            )
            .ToArray();
        
        var numbers = inputParts[1]
            .Split(Environment.NewLine)
            .Select(x => Convert.ToInt64(x))
            .ToArray();

        var fresh = numbers
            .Count(n => ranges.Any(r => n >= r[0] && n <= r[1]));

        return fresh;
    }

    public static IEnumerable<TestCaseData> Part_One_Test_Cases()
    {
        yield return new TestCaseData(SampleInput)
            .SetName("{m}_Example")
            .Returns(3);

        var type = typeof(Cafeteria_Ingredients);
        var @namespace = type.Namespace;
        yield return new TestCaseData(new StreamReader(type.Assembly.GetManifestResourceStream($"{@namespace}.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult())
        {
            ExpectedResult = 615,
            TestName = "{m}_Input"
        };
    }

    private const string SampleInput =
        """
        3-5
        10-14
        16-20
        12-18

        1
        5
        8
        11
        17
        32
        """;
}
