using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Aoc2025.Tests.Day07;

public class Teleporter_Room : AocTestBase
{
    [TestCaseSource(nameof(Part_01_Cases))]
    public long Needs_Count_Of_Tachyon_Splits(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var beamPositions = new[]{ lines[0].IndexOf('S') };
        var splits = 0;
        for (var y = 2; y < lines.Length; y++)
        {
            var hitSplitters = lines[y]
                .Select((c, x) => (c, x))
                .Where(p => p.c == '^' && beamPositions.Contains(p.x))
                .ToArray();

            splits += hitSplitters.Length;

            var unsplitBeams = beamPositions
                .Except(hitSplitters.Select(p => p.x));

            var newBeams = hitSplitters
                .SelectMany(p => new []{p.x - 1, p.x + 1})
                .Union(unsplitBeams)
                .Distinct();

            beamPositions = newBeams.ToArray();
        }

        return splits;
    }

    private const string SampleInput =
        """
        .......S.......
        ...............
        .......^.......
        ...............
        ......^.^......
        ...............
        .....^.^.^.....
        ...............
        ....^.^...^....
        ...............
        ...^.^...^.^...
        ...............
        ..^...^.....^..
        ...............
        .^.^.^.^.^...^.
        ...............
        """;

    public static IEnumerable<TestCaseData> Part_01_Cases()
        => CreateTestCases(typeof(Teleporter_Room), SampleInput, 21, 42);
}
