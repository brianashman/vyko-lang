using Vyko.Lang.AST;
using Vyko.Lang.AST.Expressions;
using Vyko.Lang.AST.Statements;

namespace Vyko.Lang.Parsing
{
	internal class AstBuilder: VykoBaseVisitor<AstNode>
	{
		public override StatementNode VisitVariableDeclaration(VykoParser.VariableDeclarationContext context)
		{
			var identifier = context.IDENTIFIER().GetText();
			var expressionNode = (ExpressionNode)Visit(context.expression());
			return new VariableDeclarationNode(identifier, expressionNode);
		}
	}
}
