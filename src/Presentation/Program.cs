using Presentation.Methods;

namespace Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                var inputLines = args.Length > 0
                    ? File.ReadAllLines(args[0])
                    : ReadLinesFromConsole();

                var conversor = new ConversaoPalestra();
                var marcar = new AgendadorConferenciaRetrocesso ();
                var imprimir = new ImprimirConferencia();

                var palestras = conversor.Converter(inputLines);
                var conferencia = marcar.Marcar(palestras);
                var output = imprimir.Imprimir(conferencia);

                Console.WriteLine(output);
            }
            catch (Exception ex) when (ex is FormatException or InvalidOperationException or ArgumentException or FileNotFoundException)
            {
                Console.Error.WriteLine($"Erro: {ex.Message}");
                Environment.ExitCode = 1;
            }
        }
        static IReadOnlyList<string> ReadLinesFromConsole()
        {
            var lines = new List<string>();
            string? line;

            while ((line = Console.ReadLine()) is not null)
                lines.Add(line);

            return lines;
        }
    }
}
