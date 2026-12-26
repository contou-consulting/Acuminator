using System.Collections.Immutable;
using System.Linq;

using Acuminator.Analyzers.StaticAnalysis.Dac;
using Acuminator.Utilities.DiagnosticSuppression;
using Acuminator.Utilities.Roslyn.Semantic;
using Acuminator.Utilities.Roslyn.Semantic.Dac;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Acuminator.Analyzers.StaticAnalysis.BqlFieldWithIncorrectTypeArgument;

public class BqlFieldWithIncorrectTypeArgumentAnalyzer : DacAggregatedAnalyzerBase
{
	public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
		ImmutableArray.Create(Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument);

	public override void Analyze(SymbolAnalysisContext symbolContext, PXContext pxContext, DacSemanticModel dac)
	{
		foreach (DacBqlFieldInfo bqlField in dac.DeclaredBqlFields)
		{
			symbolContext.CancellationToken.ThrowIfCancellationRequested();

			// Skip weakly typed BQL fields and BQL fields that are not derived directly from the strongly typed Field<TSelf> class
			if (bqlField.BqlFieldDataTypeDeclared == null)
				continue;

			// Skip type parameters, they are used by generic base classes for BQL fields
			if (bqlField.Symbol.BaseType!.TypeArguments[0] is not INamedTypeSymbol typeArgument ||
				SymbolEqualityComparer.Default.Equals(typeArgument, bqlField.Symbol))
			{
				continue;
			}

			Location? location = GetTypeArgumentLocation(bqlField);

			if (location == null)
				continue;

			string typeArgumentName = typeArgument.ToDisplayString(SymbolDisplayFormat.CSharpShortErrorMessageFormat);
			symbolContext.ReportDiagnosticWithSuppressionCheck(
				Diagnostic.Create(Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument, location, bqlField.Name, typeArgumentName),
				pxContext.CodeAnalysisSettings);
		}
	}

	private static Location? GetTypeArgumentLocation(DacBqlFieldInfo bqlField)
	{
		TypeSyntax? baseTypeNode = bqlField.Node?.BaseList?.Types[0].Type;

		if (baseTypeNode is QualifiedNameSyntax qualifiedBaseTypeNode)
			baseTypeNode = qualifiedBaseTypeNode.Right;

		return (baseTypeNode as GenericNameSyntax)?.TypeArgumentList.Arguments.FirstOrDefault()?.GetLocation();
	}
}
