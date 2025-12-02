using NUnit.Framework.Internal;

namespace Aoc2025.Tests.Day01
{
    public class Cracking_Entry_Password
    {
        private const int StartValue = 50;

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        [TestCaseSource(nameof(EndAtZeroTestCases))]
        public int Counts_Zeroes_In_Sequence(string input)
        {
            var value = StartValue;
            var zeroes = 0;
            var operators = new Dictionary<char, Func<int, int>>
            {
                {'L', v => (100 + value - v) % 100},
                {'R', v => (100 + value + v) % 100}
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

        [Test]
        [TestCaseSource(nameof(PassedZeroTestCases))]
        public int Counts_Passed_Zeroes_In_Sequence(string input, bool log = false)
        {
            // TODO: Rotates around 0 several times.

            var value = StartValue;
            var zeroes = 0;
            var ops = input
                .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
                .Select(line => (line[0], int.Parse(line[1..])))
                .ToArray();
            
            TestContext.Progress.WriteLine($"The dial starts by pointing at {value}");

            foreach (var op in ops)
            {
                var signedOperand = op.Item1 == 'L' ? -op.Item2 : op.Item2;
                var unscaledValue = value + signedOperand;
                var flooredDiv = (int)Math.Floor((double)unscaledValue / 100);
                var scaledValue = unscaledValue - 100 * flooredDiv;
                var leftZero = value == 0;
                var arrivedAtZero = scaledValue == 0;

                var countArriveAtZero = arrivedAtZero ? 1 : 0;
                var totalPasses = Math.Abs(flooredDiv);
                totalPasses -= countArriveAtZero;
                totalPasses -= leftZero && op.Item1 == 'L' ? 1 : 0;
                totalPasses += arrivedAtZero && op.Item1 == 'L' ? 1 : 0;
                var totalZeroes = totalPasses + countArriveAtZero;

                if (log)
                {
                    var output = "";
                    output += $"The dial is rotated {op.Item1}{op.Item2} to point at {(scaledValue == 0 ? "*0*" : scaledValue)}";
                    if (countArriveAtZero == 0 && totalPasses > 0 && !(value == 0 && op.Item1 == 'L'))
                    {
                        output += $"; during this rotation, it points at 0 {(Math.Abs(flooredDiv) == 1 ? "once" : Math.Abs(flooredDiv) + " times")}";
                    }
                    output += $". ({totalZeroes} / {zeroes + totalZeroes})";

                    TestContext.Progress.WriteLine($"{output,-100} [so:{signedOperand}, uv:{unscaledValue}, fd:{flooredDiv}, sv:{scaledValue}, caz:{countArriveAtZero}, tp:{totalPasses}, tz:{totalZeroes}]");
                }

                zeroes += totalZeroes;
                value = scaledValue;
            }

            return zeroes;
        }
        
        static IEnumerable<TestCaseData> EndAtZeroTestCases()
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
                .SetName("{m}-Example")
                .Returns(3);

            yield return new TestCaseData(
                new StreamReader(typeof(Cracking_Entry_Password).Assembly.GetManifestResourceStream("Aoc2025.Tests.Day01.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult()
                )
                .SetName("{m}-Input")
                .Returns(1055);
        }
        static IEnumerable<TestCaseData> PassedZeroTestCases()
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
                """,
                true
                )
                .SetName("{m}-Example")
                .Returns(6);

            yield return new TestCaseData(
                new StreamReader(typeof(Cracking_Entry_Password).Assembly.GetManifestResourceStream("Aoc2025.Tests.Day01.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult(),
                true
                )
                .SetName("{m}-Input")
                .Returns(6386);
        }
    }
}
