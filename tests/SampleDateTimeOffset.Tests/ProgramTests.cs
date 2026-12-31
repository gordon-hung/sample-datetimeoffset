using System.Reflection;
using System.Text.RegularExpressions;

namespace SampleDateTimeOffset.Tests;

public sealed partial class ProgramTests
{
	[GeneratedRegex(@"^(?<label>Time\d): .*\r?\nResult: (?<actual>-?\d) \(Expected: (?<expected>-?\d)\)", RegexOptions.Multiline)]
	private static partial Regex Comparison();

	[Fact]
	public void Every_Comparison_Matches_Its_Expected_Result()
	{
		var comparisons = Comparison().Matches(RunProgram());

		Assert.All(comparisons, x => Assert.Equal(x.Groups["expected"].Value, x.Groups["actual"].Value));
		Assert.Equal(
			[("Time1", "-1"), ("Time2", "0"), ("Time3", "1"), ("Time4", "0"), ("Time5", "1"), ("Time6", "1"), ("Time7", "-1")],
			comparisons.Select(x => (x.Groups["label"].Value, x.Groups["actual"].Value)));
	}

	/// <summary>Runs the top-level statements in src/Program.cs and returns what they print.</summary>
	private static string RunProgram()
	{
		var original = Console.Out;
		using var output = new StringWriter();
		Console.SetOut(output);
		try
		{
			Assembly.Load("SampleDateTimeOffset").EntryPoint!.Invoke(null, [Array.Empty<string>()]);
		}
		finally
		{
			Console.SetOut(original);
		}

		return output.ToString();
	}
}
