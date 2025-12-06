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
            var joltage = FindHighestNumber(bank);
            LogAttempt(bankIndex, bank, joltage);

            sum += joltage;
        }

        return sum;
    }

    [Test]
    [TestCase("987654321111111", ExpectedResult = 987654321111)]
    [TestCase("811111111111119", ExpectedResult = 811111111119)]
    [TestCase("234234234234278", ExpectedResult = 434234234278)]
    [TestCase("818181911112111", ExpectedResult = 888911112111)]
    [TestCase(
        "2373132532343213331342343333323324363713834443362242454554343333223332333335533234623223382233732244", 
        ExpectedResult = 882233732244
    )]
    public long Finds_Best_Twelve_Individual(string input)
    {
        var result = FindHighestNumber(input);
        LogAttempt(0, input, result);
        return result;
    }

    private static long FindHighestNumber(string bank)
    {
        var digits = new char[12];
        var remainingBatteries = bank.Length;
        var digitsLeft = 12;
        var currentIndex = 0;

        while(digitsLeft > 0)
        {
            var currentOptionsCount = remainingBatteries - digitsLeft + 1;
            var currentOptions = bank.Substring(0, currentOptionsCount).Select(c => c - 48).ToArray();
            var max = currentOptions.Max();
            var maxIndex = currentOptions.IndexOf(max);
            digits[currentIndex++] = (char)(max + 48);
            digitsLeft--;
            bank = bank.Substring(maxIndex + 1);
            remainingBatteries = bank.Length;
        }

        return Convert.ToInt64(new string(digits));
    }

    private static void LogAttempt(int bankIndex, string bank, long joltage)
    {
        var joltageString = joltage.ToString();
        TestContext.Progress.WriteLine($"{bankIndex, 3}: {bank} => {joltage}");
        var pointerString = "     ";
        for (var i = 0; i < 12; i++)
        {
            var firstIndex = bank.IndexOf(joltageString[i]);
            pointerString += new string(' ', firstIndex) + "^";
            bank = bank.Substring(firstIndex + 1);
        }
        TestContext.Progress.WriteLine(pointerString);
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
        .Returns(176582889354075);

    }
}
