using Antlr4.Runtime;
using System.IO;

namespace Vyko.Lang.Parsing
{
	public class VykoParserService
	{
		//Temporary method to print the contents of a file in a boxed format for debugging purposes
		private void PrintBoxedFileContents(string filePath, string content)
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
			PrintBoxedFileContents(sourceFile, sourceText);

			var lexer = new VykoLexer(new AntlrInputStream(sourceText));
			var tokens = new CommonTokenStream(lexer);
			var parser = new VykoParser(tokens);

			var tree = parser.program();

			Console.WriteLine();

			Console.WriteLine(tree.ToStringTree(parser));
			Console.WriteLine($"Syntax errors: {parser.NumberOfSyntaxErrors}");

			return tree;

		}
	}
}
