using Vyko.Lang.Parsing;

var service = new VykoParserService();
try
{
	service.PrintBoxedFileContents(@"E:\Test\test.vko", File.ReadAllText(@"E:\Test\test.vko"));
	var tree = service.Parse(@"E:\Test\test.vko");

	Console.WriteLine("If nothing shows up under this line, the parsing failed or there are no variable declarations.");
	Console.WriteLine();
	service.PrintTest(tree);
}
catch (InvalidOperationException ex)
{
	Console.Error.WriteLine($"Vyko: {ex.Message}");
	return;
}
