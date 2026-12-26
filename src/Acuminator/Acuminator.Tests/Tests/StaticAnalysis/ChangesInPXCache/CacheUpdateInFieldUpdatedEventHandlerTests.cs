using System.Threading.Tasks;

using Acuminator.Analyzers.StaticAnalysis;
using Acuminator.Analyzers.StaticAnalysis.ChangesInPXCache;
using Acuminator.Analyzers.StaticAnalysis.EventHandlers;
using Acuminator.Tests.Helpers;
using Acuminator.Tests.Verification;
using Acuminator.Utilities;

using Microsoft.CodeAnalysis.Diagnostics;

using Xunit;

namespace Acuminator.Tests.Tests.StaticAnalysis.ChangesInPXCache
{
	public class CacheUpdateInFieldUpdatedEventHandlerTests : DiagnosticVerifier
	{
		protected override DiagnosticAnalyzer GetCSharpDiagnosticAnalyzer() =>
			new LooseEventHandlerAggregatorAnalyzer(
				CodeAnalysisSettings.Default
									.WithStaticAnalysisEnabled()
									.WithSuppressionMechanismDisabled()
									.WithRecursiveAnalysisEnabled(),
				new CacheUpdateInFieldUpdatedEventHandlerAnalyzer());

		[Theory]
		[EmbeddedFileData(@"FieldUpdatedEventHandler\EventCacheUpdate.cs")]
		public Task EventCache_Update(string source) =>
			VerifyCSharpDiagnosticAsync(source,
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(12, 21),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(17, 12),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(18, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(21, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(27, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(35, 4));

		[Theory]
		[EmbeddedFileData(@"FieldUpdatedEventHandler\EventDacCacheUpdateViaGraph.cs")]
		public Task EventDacCache_UpdateViaGraph(string source) =>
			VerifyCSharpDiagnosticAsync(source,
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(11, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(12, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(13, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(14, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(19, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(20, 4));

		[Theory]
		[EmbeddedFileData(@"FieldUpdatedEventHandler\EventCacheUpdateInCalledMethod.cs")]
		public Task EventCache_UpdateInCalledMethod(string source) =>
			VerifyCSharpDiagnosticAsync(source,
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(9, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(10, 4),
				Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler.CreateFor(15, 4));

		[Theory]
		[EmbeddedFileData(@"FieldUpdatedEventHandler\OtherDacCacheUpdate.cs")]
		public Task OtherDacCache_Update_NoDiagnostic(string source) =>
			VerifyCSharpDiagnosticAsync(source);

		[Theory]
		[EmbeddedFileData(@"FieldUpdatedEventHandler\NoEventCacheUpdate.cs")]
		public Task NoUpdateInFieldUpdated_NoDiagnostic(string source) =>
			VerifyCSharpDiagnosticAsync(source);
	}
}
