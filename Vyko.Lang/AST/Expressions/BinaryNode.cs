using System;
using System.Collections.Generic;
using System.Text;

namespace Vyko.Lang.AST.Expressions
{
	internal record BinaryNode(ExpressionNode Left, string Operator, ExpressionNode Right) : ExpressionNode;
}
