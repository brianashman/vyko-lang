using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Vyko.Lang.AST.Expressions;

namespace Vyko.Lang.AST.Statements
{
	internal record VariableDeclarationNode(string identifier, ExpressionNode node): StatementNode;
}
