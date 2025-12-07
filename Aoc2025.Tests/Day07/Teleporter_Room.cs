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
        for (var y = 2; y < lines.Length; y+=2)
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
                .Union(unsplitBeams);

            beamPositions = newBeams.ToArray();
        }

        return splits;
    }

    [TestCaseSource(nameof(Part_02_Cases))]
    public long Needs_Count_Of_Quantum_Tachyons(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var logger = lines.Length <= 16 ? TestContext.Progress : TextWriter.Null;
        var beamCounts = lines[0].Select(c => c == 'S' ? (long)1 : 0).ToArray();
        var steps = new List<long[]> { beamCounts };
        for (var y = 2; y < lines.Length; y+=2)
        {
            var line = lines[y];
            var newBeamCounts = new long[beamCounts.Length];
            beamCounts.CopyTo(newBeamCounts);

            for (var x = 0; x < beamCounts.Length; x++)
            {
                if (x < beamCounts.Length - 1 && line[x + 1] == '^')
                {
                    newBeamCounts[x] += beamCounts[x + 1];
                }

                if (x > 0 && line[x - 1] == '^')
                {
                    newBeamCounts[x] += beamCounts[x - 1];
                }

                if (line[x] == '^')
                {
                    newBeamCounts[x] = 0;
                }
            }

            steps.Add(newBeamCounts);
            beamCounts = newBeamCounts;
        }

        foreach (var step in steps)
        {
            logger.WriteLine(String.Join(", ", step) + " (" + step.Sum() + ")");
        }

        return beamCounts.Sum();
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
        => CreateTestCases(typeof(Teleporter_Room), SampleInput, 21, 1630);
    
    public static IEnumerable<TestCaseData> Part_02_Cases()
        => CreateTestCases(typeof(Teleporter_Room), SampleInput, 40, 47857642990160);
}
