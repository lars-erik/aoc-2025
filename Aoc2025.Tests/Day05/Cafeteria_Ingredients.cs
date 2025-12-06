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
        var puzzleSet = PuzzleSet.Parse(input);

        var fresh = puzzleSet.Numbers
            .Count(n => puzzleSet.Ranges.Any(r => n >= r[0] && n <= r[1]));

        return fresh;
    }

    [TestCaseSource(nameof(Part_Two_Test_Cases))]
    public static long Counts_Valid_Ingredients(string input)
    {
        var puzzleSet = PuzzleSet.Parse(input);
        var ranges = puzzleSet.Ranges.ToList();
        var logger = ranges.Count < 10 ? TestContext.Progress : TextWriter.Null;
        var foundOverlap = true;
        
        logger.WriteLine("Initial ranges");
        ranges.ForEach(r => logger.WriteLine($"[{r[0]}-{r[1]}]"));
        logger.WriteLine();

        while (foundOverlap)
        {
            foundOverlap = false;
            for (var i1 = ranges.Count - 1; i1 >= 0; i1--)
            {
                var rangeA = ranges[i1];
                for (var i2 = i1 - 1; i2 >= 0; i2--)
                {
                    var rangeB = ranges[i2];
                    var overlaps =
                        (rangeA[0] >= rangeB[0] && rangeA[0] <= rangeB[0]) ||
                        (rangeA[1] >= rangeB[0] && rangeA[1] <= rangeB[1]) ||
                        (rangeB[0] >= rangeA[0] && rangeB[0] <= rangeA[0]) ||
                        (rangeB[1] >= rangeA[0] && rangeB[1] <= rangeA[1]);

                    logger.WriteLine($"[{rangeA[0]}-{rangeA[1]} ∩ [{rangeB[0]}-{rangeB[1]}] {(overlaps ? "≠" : "≡")} Ø");

                    if (overlaps)
                    {
                        foundOverlap = true;
                        var newRange = new long[]
                        {
                            Math.Min(rangeA[0], rangeB[0]),
                            Math.Max(rangeA[1], rangeB[1])
                        };
                        ranges[i1] = newRange;
                        ranges.RemoveAt(i2);

                        logger.WriteLine("-> " + String.Join(", ", ranges.Select(r => $"[{r[0]}-{r[1]}]")));

                        break;
                    }
                }

                if (foundOverlap)
                {
                    break;
                }
            }
        }

        logger.WriteLine();
        logger.WriteLine("Final ranges");
        ranges.ForEach(r => logger.WriteLine($"[{r[0]}-{r[1]}]"));

        var rangesValueCounts = ranges.Select(r => r[1] - r[0] + 1);

        var totalIDs = rangesValueCounts.Sum();

        return totalIDs;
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

    public static IEnumerable<TestCaseData> Part_Two_Test_Cases()
    {
        yield return new TestCaseData(SampleInput)
            .SetName("{m}_Example")
            .Returns(14);

        var type = typeof(Cafeteria_Ingredients);
        var @namespace = type.Namespace;
        yield return new TestCaseData(new StreamReader(type.Assembly.GetManifestResourceStream($"{@namespace}.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult())
        {
            ExpectedResult = 42,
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

    private record PuzzleSet(long[][] Ranges, long[] Numbers)
    {
        public static PuzzleSet Parse(string input)
        {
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

            var puzzleSet = new PuzzleSet(ranges, numbers);
            return puzzleSet;
        }
    }
}
