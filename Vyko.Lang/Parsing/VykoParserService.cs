using Antlr4.Runtime;
using Antlr4.Runtime.Tree;
using System.IO;
using Vyko.Lang.AST.Statements;

namespace Vyko.Lang.Parsing
{
	public class VykoParserService
	{
		//Temporary method to print the contents of a file in a boxed format for debugging purposes
		public void PrintBoxedFileContents(string filePath, string content)
		{
			Console.WriteLine();
			var lines = content
				.Replace("\r\n", "\n")
				.Replace("\r", "\n")
				.Replace("\t", "    ")
				.Split('\n');

			var label = $" {filePath} ";
			var innerWidth = Math.Max(label.Length, lines.Max(line => line.Length));
			var boxInnerWidth = innerWidth + 2;

			Console.WriteLine($"┌─{label}{new string('─', boxInnerWidth - 1 - label.Length)}┐");
			foreach (var line in lines)
			{
				Console.WriteLine($"│ {line.PadRight(innerWidth)} │");
			}
			Console.WriteLine($"└{new string('─', boxInnerWidth)}┘");

			Console.WriteLine();
		}

		public VykoParser.ProgramContext Parse(string sourceFile)
		{
			string sourceText = File.ReadAllText(sourceFile);

			var lexer = new VykoLexer(new AntlrInputStream(sourceText));
			var tokens = new CommonTokenStream(lexer);
			var parser = new VykoParser(tokens);

			var tree = parser.program();

			if (parser.NumberOfSyntaxErrors > 0)
			{
				throw new InvalidOperationException(
					$"Parsing failed with {parser.NumberOfSyntaxErrors} syntax error(s)."
				);
			}
			return tree;
		}
		public void PrintTest(VykoParser.ProgramContext tree)
		{
			Run(tree.children, new Interpreter());
		}

		private void Run(IList<IParseTree>? children, Interpreter interpreter)
		{
			foreach (var child in children ?? [])
			{
				if (child is VykoParser.VariableDeclarationContext declaration)
				{
					var statement = (VariableDeclarationNode)new AstBuilder().VisitVariableDeclaration(declaration);
					var value = interpreter.Evaluate(statement.node);
					interpreter.Variables[statement.identifier] = value;
					Console.WriteLine($"{statement.identifier} = {value}");
				}
				else if (child is VykoParser.IntegrityCommandContext command)
				{
					// the block gets its own copy of the variables
					var inner = new Interpreter { Variables = new(interpreter.Variables) };
					Run(command.statement().children, inner);   // calls itself
				}
			}
		}
	}
}
