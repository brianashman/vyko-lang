using Antlr4.Runtime;
using System.IO;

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
			AstBuilder astBuilder = new();
			foreach (var declaration in tree.variableDeclaration())
			{
				var statement = astBuilder.VisitVariableDeclaration(declaration);
				Console.WriteLine("Statement: " + statement);
			}
		}
	}
}
