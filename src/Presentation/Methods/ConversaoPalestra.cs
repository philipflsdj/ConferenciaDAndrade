using Domain.Interface;
using Domain.Models;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Presentation.Methods
{
    public class ConversaoPalestra : IConversaoPalestra
    {
        private static readonly Regex PalestraRegex = new(
            @"^(?<titulo>.+)\s(?<duracao>(\d+min|relâmpago|relampago|lightning))$",
            RegexOptions.IgnoreCase | RegexOptions.Compiled
        );

        public IReadOnlyList<Palestra> Converter(IEnumerable<string> linhas)
        {
            ArgumentNullException.ThrowIfNull(linhas);

            var palestras = new List<Palestra>();
            var numeroLinha = 0;

            foreach (var rawLinha in linhas)
            {
                numeroLinha++;
                var linha = rawLinha?.Trim();

                if (string.IsNullOrWhiteSpace(linha))
                    continue;

                var match = PalestraRegex.Match(linha);
                if (!match.Success)
                    throw new FormatException($"Linha {numeroLinha} inválida: '{linha}'. Use o formato 'Título 60min' ou 'Título relâmpago'.");

                var titulo = match.Groups["titulo"].Value.Trim();
                var duracaoText = match.Groups["duracao"].Value.Trim();
                var duracaoemMinutos = ConverterDuracao(duracaoText);

                palestras.Add(new Palestra(titulo, duracaoemMinutos, NormalizeDurationText(duracaoText)));
            }

            if (palestras.Count == 0)
                throw new InvalidOperationException("Nenhuma palestra válida foi informada.");

            return palestras;
        }
        

        private static int ConverterDuracao(string duracaoText)
        {
            if (duracaoText.Equals("relâmpago", StringComparison.OrdinalIgnoreCase) ||
                duracaoText.Equals("relampago", StringComparison.OrdinalIgnoreCase) ||
                duracaoText.Equals("lightning", StringComparison.OrdinalIgnoreCase))
                return 5;

            return int.Parse(duracaoText[..^3]);
        }

        private static string NormalizeDurationText(string duracaoText)
        {
            if (duracaoText.Equals("relampago", StringComparison.OrdinalIgnoreCase) ||
                duracaoText.Equals("relâmpago", StringComparison.OrdinalIgnoreCase) ||
                duracaoText.Equals("lightning", StringComparison.OrdinalIgnoreCase))
                return "relâmpago";

            return duracaoText.ToLowerInvariant();
        }

    }
}
