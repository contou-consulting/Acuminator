#nullable enable

using System.Threading.Tasks;

using Acuminator.Analyzers.StaticAnalysis;
using Acuminator.Analyzers.StaticAnalysis.BqlFieldWithIncorrectTypeArgument;
using Acuminator.Analyzers.StaticAnalysis.Dac;
using Acuminator.Tests.Helpers;
using Acuminator.Tests.Verification;
using Acuminator.Utilities;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using Xunit;

namespace Acuminator.Tests.Tests.StaticAnalysis.BqlFieldWithIncorrectTypeArgument;

public class BqlFieldWithIncorrectTypeArgumentTests : CodeFixVerifier
{
	protected override DiagnosticAnalyzer GetCSharpDiagnosticAnalyzer() =>
		new DacAnalyzersAggregator(
			CodeAnalysisSettings.Default.WithStaticAnalysisEnabled()
										.WithSuppressionMechanismDisabled(),
			new BqlFieldWithIncorrectTypeArgumentAnalyzer());

	protected override CodeFixProvider GetCSharpCodeFixProvider() => new BqlFieldWithIncorrectTypeArgumentFix();

	[Theory]
	[EmbeddedFileData("DacWithIncorrectTypeArguments.cs")]
	public Task Dac_FieldsFromOtherDacAndFromSameDac(string source) =>
		VerifyCSharpDiagnosticAsync(source,
			Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument.CreateFor(12, 66, "sublocationID", "ATMSublocation.sublocationID"),
			Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument.CreateFor(26, 51, "terminalID", "ATMTerminal.branchID"));

	[Theory]
	[EmbeddedFileData("DacExtensionWithIncorrectTypeArguments.cs")]
	public Task DacExtension_FieldsFromBaseDacAndFromSameExtension(string source) =>
		VerifyCSharpDiagnosticAsync(source,
			Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument.CreateFor(11, 54, "sublocationID", "ATMTerminal.sublocationID"),
			Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument.CreateFor(25, 57, "usrSublocationID", "ATMTerminalExt.usrBranchID"));

	[Theory]
	[EmbeddedFileData("DerivedDacWithIncorrectTypeArgument.cs")]
	public Task DerivedDac_RedeclaredFieldWithFieldFromBaseDac(string source) =>
		VerifyCSharpDiagnosticAsync(source,
			Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument.CreateFor(11, 58, "sublocationID", "ATMTerminal.sublocationID"));

	[Theory]
	[EmbeddedFileData("CorrectTypeArguments.cs")]
	public Task DacsAndDacExtension_CorrectTypeArguments_NoDiagnostic(string source) =>
		VerifyCSharpDiagnosticAsync(source);

	[Theory]
	[EmbeddedFileData("GenericBqlFields.cs")]
	public Task GenericDac_GenericBaseBqlField_NoDiagnostic(string source) =>
		VerifyCSharpDiagnosticAsync(source);

	[Theory]
	[EmbeddedFileData("DacWithIncorrectTypeArguments_Expected.cs")]
	public Task Dac_AfterCodeFix_NoDiagnostic(string source) =>
		VerifyCSharpDiagnosticAsync(source);

	[Theory]
	[EmbeddedFileData("DacExtensionWithIncorrectTypeArguments_Expected.cs")]
	public Task DacExtension_AfterCodeFix_NoDiagnostic(string source) =>
		VerifyCSharpDiagnosticAsync(source);

	[Theory]
	[EmbeddedFileData("DerivedDacWithIncorrectTypeArgument_Expected.cs")]
	public Task DerivedDac_AfterCodeFix_NoDiagnostic(string source) =>
		VerifyCSharpDiagnosticAsync(source);

	#region Code Fix Tests
	[Theory]
	[EmbeddedFileData("DacWithIncorrectTypeArguments.cs", "DacWithIncorrectTypeArguments_Expected.cs")]
	public Task Dac_CodeFix_ReplaceTypeArgument(string source, string expected) =>
		VerifyCSharpFixAsync(source, expected);

	[Theory]
	[EmbeddedFileData("DacExtensionWithIncorrectTypeArguments.cs", "DacExtensionWithIncorrectTypeArguments_Expected.cs")]
	public Task DacExtension_CodeFix_ReplaceTypeArgument(string source, string expected) =>
		VerifyCSharpFixAsync(source, expected);

	[Theory]
	[EmbeddedFileData("DerivedDacWithIncorrectTypeArgument.cs", "DerivedDacWithIncorrectTypeArgument_Expected.cs")]
	public Task DerivedDac_CodeFix_ReplaceTypeArgument(string source, string expected) =>
		VerifyCSharpFixAsync(source, expected);
	#endregion
}
