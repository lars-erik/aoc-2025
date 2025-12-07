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
        var beams = new[]{ lines[0].IndexOf('S') };
        var steps = new List<int[]> { beams };
        for (var y = 2; y < lines.Length; y+=2)
        {
            var line = lines[y];

            var splitBeams = beams
                .Where(b => line[b] == '^')
                .ToArray();

            var unsplitBeams = beams
                .Where(x => !splitBeams.Contains(x))
                .ToArray();

            var newBeams = splitBeams
                .SelectMany(x => new []{x - 1, x + 1})
                .Concat(unsplitBeams)
                .ToArray();

            beams = newBeams.ToArray();

            logger.WriteLine($"{y}: Split: {String.Join(", ", splitBeams)} ({splitBeams.Length}) Unsplit: {String.Join(", ", unsplitBeams)} ({unsplitBeams.Length}) New: {String.Join(", ", beams)} ({beams.Length})");

            steps.Add(beams);
        }

        foreach (var step in steps)
        {
            logger.WriteLine(String.Join(", ", step));
        }

        return beams.Length;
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
        => CreateTestCases(typeof(Teleporter_Room), SampleInput, 40, 42, true);
}
