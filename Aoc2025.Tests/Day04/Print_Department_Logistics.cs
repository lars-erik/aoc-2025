namespace Aoc2025.Tests.Day04;

public class Print_Department_Logistics : AocTestBase
{
    private char[][] matrix = null!;
    private char[][] resultMatrix = null!;
    private int height;
    private int width;

    [Test]
    [TestCaseSource(nameof(Part_One_Test_Cases))]
    public int Determines_Accessible_Rolls_Of_Paper(string input)
    {
        InitializeMatrix(input);

        var available = IdentifyAvailable();

        resultMatrix.ToList().ForEach(row => TestContext.Progress.WriteLine(new String(row)));

        return available;
    }

    [Test]
    [TestCaseSource(nameof(Part_Two_Test_Cases))]
    public int Determines_Total_Removable_Rolls_Of_Paper(string input)
    {
        InitializeMatrix(input);

        int available;
        int total = 0;
        while ((available = IdentifyAvailable()) > 0)
        {
            total += available;
            matrix = RemoveAvailable(resultMatrix);
        };

        matrix.ToList().ForEach(row => TestContext.Progress.WriteLine(new String(row)));

        return total;
    }

    private int IdentifyAvailable()
    {
        resultMatrix = new char[height][];

        var available = 0;

        for (var y = 0; y < height; y++)
        {
            resultMatrix[y] = new char[width];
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
                        resultMatrix[y][x] = 'x';
                        available++;
                    }
                }

                if (resultMatrix[y][x] != 'x')
                {
                    resultMatrix[y][x] = slot;
                }
            }
        }

        return available;
    }

    private char[][] RemoveAvailable(char[][] identifiedMatrix)
    {
        var clearedMatrix = new char[height][];
        for (var y = 0; y < height; y++)
        {
            clearedMatrix[y] = new char[width];
            for (var x = 0; x < width; x++)
            {
                clearedMatrix[y][x] = identifiedMatrix[y][x] == 'x' ? '.' : identifiedMatrix[y][x];
            }
        }

        return clearedMatrix;
    }

    private void InitializeMatrix(string input)
    {
        matrix = input
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.ToArray()).ToArray();
        height = matrix.Length;
        width = matrix[0].Length;
    }

    private const string SampleInput = 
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
        """;

    public static IEnumerable<TestCaseData> Part_One_Test_Cases() => CreateTestCases(typeof(Print_Department_Logistics), SampleInput, 13, 1409);

    public static IEnumerable<TestCaseData> Part_Two_Test_Cases() => CreateTestCases(typeof(Print_Department_Logistics), SampleInput, 43, 8366);
}
