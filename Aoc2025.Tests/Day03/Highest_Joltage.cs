using NUnit.Framework.Internal;

namespace Aoc2025.Tests.Day03;

public class Highest_Joltage
{
    [Test]
    [TestCaseSource(nameof(Part_One_Test_Cases))]
    public long Finds_Best_Pair_From_Left_To_Right(string input)
    {
        var banks = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        long sum = 0;

        foreach (var bank in banks)
        {
            var orderedDigitsWithIndex = bank
                .Take(bank.Length - 1)
                .Select((c, i) => (c, i))
                .OrderByDescending(x => x.c);
            var firstDigit = orderedDigitsWithIndex.First();
            var secondDigit = bank.Substring(firstDigit.i + 1).Max();
            var joltage = Convert.ToInt64(String.Concat(firstDigit.c, secondDigit));
            sum += joltage;
        }

        return sum;
    }

    [Test]
    [TestCaseSource(nameof(Part_Two_Test_Cases))]
    public long Finds_Best_Twelve_From_Left_To_Right(string input)
    {
        var banks = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        long sum = 0;

        for (var bankIndex = 0; bankIndex < banks.Length; bankIndex++)
        {
            var bank = banks[bankIndex];
            var digits = new char[12];
            var currentBatteryIndex = -1;
            var orderedDigitsWithIndex = bank
                .Take(bank.Length - 11)
                .Select((c, i) => (c, i))
                .OrderByDescending(x => x.c);
            var firstWithIndex = orderedDigitsWithIndex.First();
            (digits[0], currentBatteryIndex) = firstWithIndex;

            TestContext.Progress.WriteLine($"{bankIndex}: {bank} => {digits[0]} ");

            for (var digitIndex = 1; digitIndex < 12; digitIndex++)
            {
                var remainingBatteries = bank.Length - currentBatteryIndex - digitIndex;
                orderedDigitsWithIndex = bank
                    .Skip(currentBatteryIndex + 1)
                    .Take(remainingBatteries)
                    .Select((c, i) => (c, i))
                    .OrderByDescending(x => x.c);
                var nextDigitWithIndex = orderedDigitsWithIndex.First();
                digits[digitIndex] = nextDigitWithIndex.c;
                currentBatteryIndex += nextDigitWithIndex.i;

                TestContext.Progress.WriteLine($"  {digitIndex}: digit: {digits[digitIndex]} remaining: {remainingBatteries} current: {currentBatteryIndex}");
            }

            var joltage = Convert.ToInt64(String.Concat(digits));

            TestContext.Progress.WriteLine($" - Joltage {joltage}");

            sum += joltage;
        }

        return sum;
    }

    public static IEnumerable<TestCaseData> Part_One_Test_Cases()
    {
        yield return new TestCaseData
        (
            """
            987654321111111
            811111111111119
            234234234234278
            818181911112111
            """
        )
        .SetName("{m}-Example")
        .Returns(357);

        yield return new TestCaseData
        (
            new StreamReader(typeof(Highest_Joltage).Assembly.GetManifestResourceStream("Aoc2025.Tests.Day03.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult()
        )
        .SetName("{m}-Input")
        .Returns(17766);
    }

    public static IEnumerable<TestCaseData> Part_Two_Test_Cases()
    {
        yield return new TestCaseData
        (
            """
            987654321111111
            811111111111119
            234234234234278
            818181911112111
            """
        )
        .SetName("{m}-Example")
        .Returns(3121910778619);

        yield return new TestCaseData
        (
            new StreamReader(typeof(Highest_Joltage).Assembly.GetManifestResourceStream("Aoc2025.Tests.Day03.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult()
        )
        .SetName("{m}-Input")
        .Returns(42);

    }
}
