using CompilerLabs.Core.Lexer;
using CompilerLabs.Core.Parser;

namespace Lab02.ParserDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string source = @"var limit = 10;
var current = 0;

while (current < limit) {
   if (current == 5) {
       print current * 100;
   } else {
       print current;
   }
   current = current + 1;
}";

            Console.WriteLine("=== ИСХОДНЫЙ КОД ===");
            Console.WriteLine(source);
            Console.WriteLine("====================\n");

            try
            {
                var lexer = new Lexer(source);
                var tokens = lexer.Tokenize().ToList();

                Console.WriteLine("=== ТОКЕНЫ ===");
                foreach (var token in tokens)
                {
                    Console.WriteLine(token);
                }
                Console.WriteLine("===============\n");

                var parser = new CompilerLabs.Core.Parser.Parser(tokens);
                var ast = parser.Parse();

                Console.WriteLine("=== AST ===");
                var printer = new AstPrinter(Console.Out);
                printer.Print(ast);
                Console.WriteLine("===========\n");

                Console.WriteLine("Парсинг завершён успешно.");
            }
            catch (ParseException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Ошибка] {ex.Message}");
            }
        }
    }
}
