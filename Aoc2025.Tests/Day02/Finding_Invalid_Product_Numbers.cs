namespace Aoc2025.Tests.Day02;

public class Finding_Invalid_Product_Numbers
{
    [Test]
    [TestCaseSource(nameof(Part_One_Test_Cases))]
    public long For_Part_One_Yields_Sum_Of_Sequence_Pairs(string input, bool log)
    {
        var ranges = ParseInput(input);

        var invalids = new List<long>();
        foreach (var range in ranges)
        {
            for (var number = range[0]; number <= range[1]; number++)
            {
                var length = Math.Floor(Math.Log10(number)) + 1;
                if (length % 2 == 0)
                {
                    var halfLength = length / 2;
                    var divisor = (int)Math.Pow(10, halfLength);
                    var quotient = number / divisor;
                    var remainder = number % divisor;
                    if (quotient == remainder)
                    {
                        invalids.Add(number);

                        if (log)
                        {
                            TestContext.Progress.WriteLine($"{number,16}: {length,2} {length % 2,1} {divisor,6} {quotient,8} {remainder,8} INVALID!");
                        }
                    }
                    else if (log)
                    {
                        TestContext.Progress.WriteLine($"{number,16}: {length,2} {length % 2,1} {divisor,6} {quotient,8} {remainder,8}");
                    }
                }
            }
        }

        return invalids.Sum();
    }

    [Test]
    [TestCaseSource(nameof(Part_Two_Test_Cases))]
    public long For_Part_Two_Yields_Sum_Of_Sequences(string input)
    {
        var ranges = ParseInput(input);
        var logger = ranges.Length <= 11 ? TestContext.Progress : TextWriter.Null;
        var invalids = new List<long>();

        var intervals = new Dictionary<int, int[]>
        {
            { 1, [] },
            { 2, [1] },
            { 3, [1] },
            { 4, [1, 2] },
            { 5, [1] },
            { 6, [1, 2, 3] },
            { 7, [1] },
            { 8, [1, 2, 4] },
            { 9, [1, 2, 3] },
            { 10, [1, 2, 5] },
        };
        
        foreach (var range in ranges)
        {
            for (var number = range[0]; number <= range[1]; number++)
            {
                var rangeIntervals = intervals[DigitCount(number)];
                foreach (var interval in rangeIntervals)
                {
                    var isSequence = true;
                    var asString = number.ToString();
                    for (var x = 0; x < asString.Length - interval; x++)
                    {
                        isSequence = asString[x] == asString[x + interval];
                        if (!isSequence)
                        {
                            break;
                        }
                    }

                    if (isSequence)
                    {
                        invalids.Add(number);
                        logger.WriteLine($"{number,16}: {interval} {asString.Substring(0, interval)} INVALID! {invalids.Count}");
                        break;
                    }
                }
            }
        }

        return invalids.Sum();
    }

    private static int DigitCount(long number)
    {
        return (int)Math.Floor(Math.Log10(number)) + 1;
    }

    private static long[][] ParseInput(string input)
    {
        var ranges = input
            .Split(',')
            .Select(x => 
                x
                    .Split('-')
                    .Select(y => Convert.ToInt64(y)).ToArray()
            )
            .ToArray();
        return ranges;
    }

    public static IEnumerable<TestCaseData> Part_One_Test_Cases()
    {
        yield return new TestCaseData(
            """
            11-22,95-115,998-1012,1188511880-1188511890,222220-222224,
            1698522-1698528,446443-446449,38593856-38593862,565653-565659,
            824824821-824824827,2121212118-2121212124
            """.ReplaceLineEndings(""), true)
            .SetName("{m}-Example")
            .Returns(1227775554);

        yield return new TestCaseData(
            """
            2157315-2351307,9277418835-9277548385,4316210399-4316270469,5108-10166,872858020-872881548,
            537939-575851,712-1001,326613-416466,53866-90153,907856-1011878,145-267,806649-874324,
            6161532344-6161720341,1-19,543444404-543597493,35316486-35418695,20-38,84775309-84908167,
            197736-309460,112892-187377,336-552,4789179-4964962,726183-793532,595834-656619,1838-3473,
            3529-5102,48-84,92914229-92940627,65847714-65945664,64090783-64286175,419838-474093,
            85-113,34939-52753,14849-30381
            """.ReplaceLineEndings(""), false)
            .SetName("{m}-Input")
            .Returns(29818212493);
    }

    public static IEnumerable<TestCaseData> Part_Two_Test_Cases()
    {
        yield return new TestCaseData(
            """
            11-22,95-115,998-1012,1188511880-1188511890,222220-222224,
            1698522-1698528,446443-446449,38593856-38593862,565653-565659,
            824824821-824824827,2121212118-2121212124
            """.ReplaceLineEndings(""))
            .SetName("{m}-Example")
            .Returns(4174379265);

        yield return new TestCaseData(
            """
            2157315-2351307,9277418835-9277548385,4316210399-4316270469,5108-10166,872858020-872881548,
            537939-575851,712-1001,326613-416466,53866-90153,907856-1011878,145-267,806649-874324,
            6161532344-6161720341,1-19,543444404-543597493,35316486-35418695,20-38,84775309-84908167,
            197736-309460,112892-187377,336-552,4789179-4964962,726183-793532,595834-656619,1838-3473,
            3529-5102,48-84,92914229-92940627,65847714-65945664,64090783-64286175,419838-474093,
            85-113,34939-52753,14849-30381
            """.ReplaceLineEndings(""))
            .SetName("{m}-Input")
            .Returns(37432260594);
    }
}
