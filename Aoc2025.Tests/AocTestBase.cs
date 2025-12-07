using NUnit.Framework.Interfaces;

namespace Aoc2025.Tests;

public class AocTestBase
{
    protected static IEnumerable<TestCaseData> CreateTestCases(Type type, string sampleInput, long expectedSampleResult, long expectedInputResult, bool explicitInput = false)
    {
        yield return new TestCaseData(sampleInput)
            .SetName("{m}_Example")
            .Returns(expectedSampleResult);

        var fullInput = GetFullInput(type);
        yield return new TestCaseData(fullInput)
        {
            ExpectedResult = expectedInputResult,
            TestName = "{m}_Input",
            RunState = explicitInput ? RunState.Explicit : RunState.Runnable
        };
    }

    protected static string GetFullInput(Type type)
    {
        var @namespace = type.Namespace;
        var fullInput = new StreamReader(type.Assembly.GetManifestResourceStream($"{@namespace}.input.txt")!).ReadToEndAsync().GetAwaiter().GetResult();
        return fullInput;
    }
}