using System.Threading.Tasks;

using Acuminator.Analyzers.StaticAnalysis;
using Acuminator.Analyzers.StaticAnalysis.Localization;
using Acuminator.Tests.Helpers;
using Acuminator.Tests.Verification;
using Acuminator.Utilities;

using Microsoft.CodeAnalysis.Diagnostics;

using Xunit;

namespace Acuminator.Tests.Tests.StaticAnalysis.Localization
{
	public class NonStringConstantInLocalizableClassTests : DiagnosticVerifier
	{
		protected override DiagnosticAnalyzer GetCSharpDiagnosticAnalyzer() =>
			new NonStringConstantInLocalizableClassAnalyzer(
				CodeAnalysisSettings.Default.WithStaticAnalysisEnabled()
											.WithSuppressionMechanismDisabled());

		[Theory]
		[EmbeddedFileData(@"NonStringConstantInLocalizableClass\NonStringConstants.cs")]
		public Task LocalizableClasses_WithNonStringConstants(string source) =>
			VerifyCSharpDiagnosticAsync(source,
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(10, 20),
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(11, 20),
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(11, 31),
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(20, 24),
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(21, 27),
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(30, 24));

		[Theory]
		[EmbeddedFileData(@"NonStringConstantInLocalizableClass\PartialClass.cs",
						  @"NonStringConstantInLocalizableClass\PartialClass.OtherDeclaration.cs")]
		public Task PartialLocalizableClass_WithAttributeOnOtherDeclaration(string source, string otherDeclaration) =>
			VerifyCSharpDiagnosticAsync(source, otherDeclaration,
				Descriptors.PX1105_NonStringConstantInLocalizableClass.CreateFor(5, 20));

		[Theory]
		[EmbeddedFileData(@"NonStringConstantInLocalizableClass\StringConstantsAndNonConstants.cs")]
		public Task LocalizableClasses_WithStringConstantsAndNonConstantMembers_NoDiagnostic(string source) =>
			VerifyCSharpDiagnosticAsync(source);

		[Theory]
		[EmbeddedFileData(@"NonStringConstantInLocalizableClass\ConstantsNotCollectedByPlatform.cs")]
		public Task NonStringConstants_NotCollectedByPlatform_NoDiagnostic(string source) =>
			VerifyCSharpDiagnosticAsync(source);
	}
}