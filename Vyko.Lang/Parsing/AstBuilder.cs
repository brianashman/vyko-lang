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
			if (context.STRING() != null)
			{
				var text = context.STRING().GetText();
				return new StringNode(text[1..^1]);   // removes the quotes
			}
			if(context.expression().Length == 2)
			{
				var left = (ExpressionNode)Visit(context.expression(0));
				var op = context.GetChild(1).GetText();
				var right = (ExpressionNode)Visit(context.expression(1));
				return new BinaryNode(left, op, right);
			}
			if (context.expression().Length == 1)
			{
				return Visit(context.expression(0));
			}
			if (context.IDENTIFIER() != null)
			{
				return new IdentifierNode(context.IDENTIFIER().GetText());
			}
			throw new Exception("Unsupported expression format.");
		}
	}
}
