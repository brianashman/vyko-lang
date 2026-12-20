using System;
using System.Collections.Generic;
using System.Text;
using Vyko.Lang.AST.Expressions;

namespace Vyko.Lang.Parsing
{
	internal class Interpreter
	{
		public Dictionary<string, object> Variables = new();

		public object Evaluate(ExpressionNode node) => node switch
		{
			NumberNode numberNode => numberNode.value,
			StringNode stringNode => stringNode.value,
			IdentifierNode identifierNode => Variables[identifierNode.Name],
			BinaryNode binaryNode => MathOperation(
				Convert.ToDouble(Evaluate(binaryNode.Left)),
				binaryNode.Operator,
				Convert.ToDouble(Evaluate(binaryNode.Right))
			),
			_ => throw new NotImplementedException($"Evaluation not implemented for node type {node.GetType().Name}.")
		};
		public static double MathOperation(double left, string op, double right) => op switch
		{
			"+" => left + right,
			"-" => left - right,
			"*" => left * right,
			"/" => left / right,
			_ => throw new NotImplementedException($"Operator {op} is not implemented.")
		};
	}
}
