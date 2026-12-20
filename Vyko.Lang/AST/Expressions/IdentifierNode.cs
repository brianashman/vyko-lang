using System;
using System.Collections.Generic;
using System.Text;

namespace Vyko.Lang.AST.Expressions
{
	internal record IdentifierNode(string Name) : ExpressionNode;
}
