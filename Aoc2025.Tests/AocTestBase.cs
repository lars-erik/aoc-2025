namespace Aoc2025.Tests;

public class AocTestBase
{
    protected static IEnumerable<TestCaseData> CreateTestCases(Type type, string sampleInput, long expectedSampleResult, long expectedInputResult)
    {
        yield return new TestCaseData(sampleInput)
            .SetName("{m}_Example")
            .Returns(expectedSampleResult);

        var fullInput = GetFullInput(type);
        yield return new TestCaseData(fullInput)
        {
            ExpectedResult = expectedInputResult,
            TestName = "{m}_Input"
        };
    }

    protected static string GetFullInput(Type type)
    {
        var @namespace = type.Namespace;
        var fullInput = new StreamReader(type.Assembly.GetManifestResourceStream($"{@namespace}.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult();
        return fullInput;
    }
}