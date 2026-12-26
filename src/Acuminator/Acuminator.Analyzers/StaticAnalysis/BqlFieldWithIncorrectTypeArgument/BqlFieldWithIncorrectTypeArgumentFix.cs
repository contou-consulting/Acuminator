using System.Collections.Immutable;
using System.Composition;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Acuminator.Analyzers.StaticAnalysis.BqlFieldWithIncorrectTypeArgument;

[ExportCodeFixProvider(LanguageNames.CSharp), Shared]
public class BqlFieldWithIncorrectTypeArgumentFix : PXCodeFixProvider
{
	public override ImmutableArray<string> FixableDiagnosticIds { get; } =
		ImmutableArray.Create(Descriptors.PX1104_BqlFieldWithIncorrectTypeArgument.Id);

	protected override async Task RegisterCodeFixesForDiagnosticAsync(CodeFixContext context, Diagnostic diagnostic)
	{
		context.CancellationToken.ThrowIfCancellationRequested();

		var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken)
										 .ConfigureAwait(false);

		// The diagnostic is reported on the type argument in the base list of the BQL field
		if (root?.FindNode(context.Span) is not TypeSyntax typeArgumentNode)
			return;

		var bqlFieldNode = typeArgumentNode.FirstAncestorOrSelf<ClassDeclarationSyntax>();

		if (bqlFieldNode == null)
			return;

		context.CancellationToken.ThrowIfCancellationRequested();

		string title = nameof(Resources.PX1104Fix).GetLocalized().ToString();
		context.RegisterCodeFix(
			CodeAction.Create(title,
							  _ => Task.FromResult(ReplaceTypeArgument(context.Document, root, typeArgumentNode, bqlFieldNode)),
							  equivalenceKey: title),
			diagnostic);
	}

	private Document ReplaceTypeArgument(Document document, SyntaxNode root, TypeSyntax typeArgumentNode, ClassDeclarationSyntax bqlFieldNode)
	{
		var newTypeArgumentNode = IdentifierName(bqlFieldNode.Identifier.WithoutTrivia())
									.WithTriviaFrom(typeArgumentNode);
		var newRoot = root.ReplaceNode(typeArgumentNode, newTypeArgumentNode);

		return document.WithSyntaxRoot(newRoot);
	}
}
