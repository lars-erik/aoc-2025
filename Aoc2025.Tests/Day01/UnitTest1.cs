namespace Aoc2025.Tests.Day01
{
    public class Cracking_Safe
    {
        private const int StartValue = 50;

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        [TestCaseSource(nameof(TestCases))]
        public int Counts_Zeroes_In_Sequence(string input)
        {
            var value = StartValue;
            var zeroes = 0;
            var operators = new Dictionary<char, Func<int, int>>
            {
                {'L', v => (value - v) % 100},
                {'R', v => (value + v) % 100}
            };
            var ops = input
                .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => (operators[line[0]], int.Parse(line[1..])))
                .ToArray();
            foreach (var op in ops)
            {
                value = op.Item1(op.Item2);
                if (value == 0) zeroes++;
            }
            
            return zeroes;
        }

        static IEnumerable<TestCaseData> TestCases()
        {
            yield return new TestCaseData(
                """
                L68
                L30
                R48
                L5
                R60
                L55
                L1
                L99
                R14
                L82
                """)
                .SetName("SampleInput")
                .Returns(3);

            yield return new TestCaseData(
                new StreamReader(typeof(Cracking_Safe).Assembly.GetManifestResourceStream("Aoc2025.Tests.Day01.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult()
                )
                .SetName("RealInput")
                .Returns(1055);
        }
    }
}
