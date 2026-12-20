using Antlr4.Runtime.Misc;
using Vyko.Lang.AST;
using Vyko.Lang.AST.Expressions;
using Vyko.Lang.AST.Statements;

namespace Vyko.Lang.Parsing
{
	internal class AstBuilder: VykoBaseVisitor<AstNode>
	{
		public override StatementNode VisitVariableDeclaration(VykoParser.VariableDeclarationContext context)
		{
			var identifier = context.identifier().GetText();
			var expressionNode = (ExpressionNode)Visit(context.expression());
			return new VariableDeclarationNode(identifier, expressionNode);
		}
		public override AstNode VisitExpression(VykoParser.ExpressionContext context)
		{
			if (context.NUMBER() != null)
			{
				return new NumberNode(int.Parse(context.NUMBER().GetText()));
			}
			throw new NotImplementedException("Only number literals are supported.");
		}
	}
}
