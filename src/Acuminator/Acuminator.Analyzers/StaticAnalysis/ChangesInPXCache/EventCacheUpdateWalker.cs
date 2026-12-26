using System.Collections.Generic;
using System.Linq;

using Acuminator.Utilities.Roslyn;
using Acuminator.Utilities.Roslyn.Semantic;
using Acuminator.Utilities.Roslyn.Semantic.AcumaticaEvents;
using Acuminator.Utilities.Roslyn.Semantic.Dac;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Acuminator.Analyzers.StaticAnalysis.ChangesInPXCache
{
	/// <summary>
	/// Searches for calls to the <c>Update</c> method that update the cache which raised the FieldUpdated event.
	/// Updates of caches of other DACs, and of caches whose DAC can't be determined, are not reported.
	/// </summary>
	internal class EventCacheUpdateWalker : NestedInvocationWalker
	{
		private const string CachePropertyName = "Cache";	// Events.FieldUpdated<T>.Cache and PXSelectBase.Cache
		private const string CachesMethodName = "Caches";	// PXGraph.Caches<TDac>()

		private readonly SymbolAnalysisContext _context;

		/// <summary>
		/// The DAC of the event. It is available only for the generic event handlers.
		/// </summary>
		private readonly ITypeSymbol? _eventDac;

		/// <summary>
		/// The DAC name from the name of the classic event handler.
		/// </summary>
		private readonly string? _eventDacName;

		/// <summary>
		/// Parameters of the event handler and of the currently visited methods that store the cache of the event.
		/// </summary>
		private readonly HashSet<IParameterSymbol> _eventCacheParameters = new(SymbolEqualityComparer.Default);

		public EventCacheUpdateWalker(SymbolAnalysisContext context, PXContext pxContext, IMethodSymbol eventHandler,
									  EventHandlerSignatureType signatureType)
			: base(pxContext, context.CancellationToken)
		{
			_context = context;

			if (signatureType == EventHandlerSignatureType.Classic)
			{
				int underscoreIndex = eventHandler.Name.IndexOf('_');

				_eventDacName = underscoreIndex > 0 ? eventHandler.Name[..underscoreIndex] : null;
				_eventCacheParameters.Add(eventHandler.Parameters[0]);
			}
			else
			{
				// The first type argument is a DAC in Events.FieldUpdated<TDac, TField> and a DAC field in Events.FieldUpdated<TField>
				var dacOrDacField = (eventHandler.Parameters[0].Type as INamedTypeSymbol)?.TypeArguments.FirstOrDefault();

				_eventDac = dacOrDacField?.IsDacBqlField(pxContext) == true
					? dacOrDacField.ContainingType
					: dacOrDacField;
			}
		}

		public override void VisitInvocationExpression(InvocationExpressionSyntax node)
		{
			ThrowIfCancellationRequested();

			if (IsEventCacheUpdate(node))
			{
				ReportDiagnostic(_context.ReportDiagnostic, Descriptors.PX1103_CacheUpdateInFieldUpdatedEventHandler, node);
			}
			else
			{
				base.VisitInvocationExpression(node);
			}
		}

		protected override void BeforeRecursiveVisit(IMethodSymbol calledMethod, CSharpSyntaxNode calledMethodNode, ExpressionSyntax callSite)
		{
			var invocation = (callSite as ConditionalAccessExpressionSyntax)?.WhenNotNull ?? callSite;

			if (invocation is not InvocationExpressionSyntax { ArgumentList.Arguments: var arguments })
				return;

			var parameters = calledMethod.OriginalDefinition.Parameters;

			for (int i = 0; i < arguments.Count; i++)
			{
				string? argumentName = arguments[i].NameColon?.Name.Identifier.ValueText;
				var parameter = argumentName != null
					? parameters.FirstOrDefault(p => p.Name == argumentName)
					: parameters.ElementAtOrDefault(i);

				if (parameter != null && IsEventCache(arguments[i].Expression))
					_eventCacheParameters.Add(parameter);
			}
		}

		protected override void AfterRecursiveVisit(IMethodSymbol calledMethod, CSharpSyntaxNode calledMethodNode, ExpressionSyntax callSite,
													bool wasVisited)
		{
			_eventCacheParameters.ExceptWith(calledMethod.OriginalDefinition.Parameters);
		}

		private bool IsEventCacheUpdate(InvocationExpressionSyntax invocation)
		{
			var symbol = GetSymbol<IMethodSymbol>(invocation);
			var method = symbol?.OriginalDefinition.OverriddenMethod?.OriginalDefinition ?? symbol?.OriginalDefinition;

			if (method == null)
				return false;

			bool isCacheUpdate = PxContext.PXCache.Update.Contains(method, SymbolEqualityComparer.Default);

			if (!isCacheUpdate && !PxContext.PXSelectBaseGeneric.Update.Contains(method, SymbolEqualityComparer.Default))
				return false;

			var receiver = GetReceiver(invocation.Expression);

			if (receiver == null)
				return false;

			return isCacheUpdate
				? IsEventCache(receiver)
				: IsEventDac(GetTypeArgument(GetExpressionType(receiver), PxContext.PXSelectBaseGeneric.Type));
		}

		private bool IsEventCache(ExpressionSyntax expression)
		{
			if (IsEventDac(GetTypeArgument(GetExpressionType(expression), PxContext.PXCache.GenericType)))
				return true;

			switch (expression)
			{
				case ParenthesizedExpressionSyntax parenthesized:
					return IsEventCache(parenthesized.Expression);

				case CastExpressionSyntax cast:
					return IsEventCache(cast.Expression);

				case BinaryExpressionSyntax asExpression when asExpression.IsKind(SyntaxKind.AsExpression):
					return IsEventCache(asExpression.Left);

				// graph.Caches[typeof(TDac)]
				case ElementAccessExpressionSyntax { ArgumentList.Arguments: { Count: 1 } arguments }
				when arguments[0].Expression is TypeOfExpressionSyntax typeOf:
					return IsEventDac(GetExpressionType(typeOf.Type));
			}

			return GetSymbol<ISymbol>(expression) switch
			{
				IParameterSymbol parameter 								 => _eventCacheParameters.Contains(parameter.OriginalDefinition),
				ILocalSymbol variable 									 => IsVariableWithEventCache(variable, expression),
				IPropertySymbol { Name: CachePropertyName } 			 => IsCacheOfEventArgsOrEventDacView(expression),
				IMethodSymbol { Name: CachesMethodName } method 		 => IsEventDac(method.TypeArguments.FirstOrDefault()),
				_ 														 => false
			};
		}

		private bool IsVariableWithEventCache(ILocalSymbol variable, ExpressionSyntax variableUsage)
		{
			var declarator = variable.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(CancellationToken) as VariableDeclaratorSyntax;

			// Incorrect code may use a variable in its own initializer or before its declaration. 
			// The check of positions prevents infinite recursion in such cases.
			return declarator?.Initializer != null && declarator.Span.End <= variableUsage.SpanStart &&
				   IsEventCache(declarator.Initializer.Value);
		}

		private bool IsCacheOfEventArgsOrEventDacView(ExpressionSyntax cachePropertyAccess)
		{
			var receiver = GetReceiver(cachePropertyAccess);
			var receiverType = receiver != null 
				? GetExpressionType(receiver) 
				: null;

			if (receiverType == null)
				return false;

			if (PxContext.Events.EventArgTypeToEventTypeMap.TryGetValue(receiverType.OriginalDefinition, out EventType eventType))
				return eventType == EventType.FieldUpdated;

			return IsEventDac(GetTypeArgument(receiverType, PxContext.PXSelectBaseGeneric.Type));
		}

		private bool IsEventDac(ITypeSymbol? dac)
		{
			if (dac == null)
				return false;

			return _eventDac != null
				? _eventDac.Equals(dac, SymbolEqualityComparer.Default)
				: _eventDacName == dac.Name;
		}

		private ITypeSymbol? GetExpressionType(ExpressionSyntax expression) =>
			GetSemanticModel(expression.SyntaxTree)?.GetTypeInfo(expression, CancellationToken).Type;

		private static ITypeSymbol? GetTypeArgument(ITypeSymbol? type, INamedTypeSymbol genericBaseType) =>
			type?.GetBaseTypesAndThis()
				 .OfType<INamedTypeSymbol>()
				 .FirstOrDefault(baseType => genericBaseType.Equals(baseType.OriginalDefinition, SymbolEqualityComparer.Default))
				?.TypeArguments[0];

		private static ExpressionSyntax? GetReceiver(ExpressionSyntax memberAccess) =>
			memberAccess switch
			{
				MemberAccessExpressionSyntax access  => access.Expression,
				MemberBindingExpressionSyntax binding => binding.Ancestors()
																.OfType<ConditionalAccessExpressionSyntax>()
																.FirstOrDefault(access => access.WhenNotNull.Contains(binding))
															   ?.Expression,
				_ 									 => null
			};
	}
}
