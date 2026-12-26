using System.Collections.Immutable;
using System.Linq;

using Acuminator.Utilities;
using Acuminator.Utilities.DiagnosticSuppression;
using Acuminator.Utilities.Roslyn.Semantic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Acuminator.Analyzers.StaticAnalysis.Localization
{
	/// <summary>
	/// The analyzer reports public non-string constants declared in classes with the <c>PXLocalizable</c> attribute.
	/// </summary>
	/// <remarks>
	/// The checks repeat the way the platform's <c>PXMessages</c> class collects messages. It takes only externally visible types that have the attribute themselves,
	/// and casts to <see cref="string"/> values of their public static fields.
	/// </remarks>
	[DiagnosticAnalyzer(LanguageNames.CSharp)]
	public class NonStringConstantInLocalizableClassAnalyzer : PXDiagnosticAnalyzer
	{
		public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
			ImmutableArray.Create(Descriptors.PX1105_NonStringConstantInLocalizableClass);

		public NonStringConstantInLocalizableClassAnalyzer() : this(null)
		{ }

		public NonStringConstantInLocalizableClassAnalyzer(CodeAnalysisSettings? codeAnalysisSettings) : base(codeAnalysisSettings)
		{ }

		protected override void AnalyzeCompilation(CompilationStartAnalysisContext compilationStartContext, PXContext pxContext) =>
			compilationStartContext.RegisterSymbolAction(c => AnalyzeField(c, pxContext), SymbolKind.Field);

		private static void AnalyzeField(SymbolAnalysisContext context, PXContext pxContext)
		{
			context.CancellationToken.ThrowIfCancellationRequested();

			if (context.Symbol is not IFieldSymbol { IsConst: true, DeclaredAccessibility: Accessibility.Public } constant ||
				constant.Type.SpecialType == SpecialType.System_String ||
				!constant.ContainingType.HasAttribute(pxContext.Localization.PXLocalizableAttribute, checkOverrides: false) ||
				!IsExternallyVisible(constant.ContainingType))
			{
				return;
			}

			Location? location = constant.Locations.FirstOrDefault();

			if (location != null)
			{
				context.ReportDiagnosticWithSuppressionCheck(
					Diagnostic.Create(Descriptors.PX1105_NonStringConstantInLocalizableClass, location),
					pxContext.CodeAnalysisSettings);
			}
		}

		private static bool IsExternallyVisible(INamedTypeSymbol type)
		{
			for (INamedTypeSymbol? current = type; current != null; current = current.ContainingType)
			{
				if (current.DeclaredAccessibility != Accessibility.Public)
					return false;
			}

			return true;
		}
	}
}