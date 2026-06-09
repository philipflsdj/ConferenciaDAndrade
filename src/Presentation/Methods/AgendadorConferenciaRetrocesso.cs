using Domain.Enum;
using Domain.Interface;
using Domain.Models;
using System.Threading.Tasks;

namespace Presentation.Methods
{
    public sealed class AgendadorConferenciaRetrocesso : IMarcarConferencia
    {
        public Conferencia Marcar(IReadOnlyList<Palestra> palestras)
        {
            ArgumentNullException.ThrowIfNull(palestras);

            if (palestras.Count == 0)
                throw new InvalidOperationException("Não existem palestras para agendar.");

            if (palestras.Any(t => t.DuracaoEmMinutos > ConferenciaTimeRules.DuracaoMaximaTardeEmMinutos))//AfternoonMaximumDurationInMinutes))
                throw new InvalidOperationException("Existe palestra com duração maior que o limite máximo de uma sessão.");

            var orderedTalks = palestras
                .OrderByDescending(t => t.DuracaoEmMinutos)
                .ThenBy(t => t.Titulo, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var minimumTracks = Math.Max(1, (int)Math.Ceiling(orderedTalks.Sum(t => t.DuracaoEmMinutos) / (double)ConferenciaTimeRules.TrackDuracaoMaximaPalestraEmMinutos));

            for (var trackCount = minimumTracks; trackCount <= orderedTalks.Count; trackCount++)
            {
                if (TryBuildConferencia(orderedTalks, trackCount, out var conference))
                    return conference;
            }

            throw new InvalidOperationException("Não foi possível montar uma agenda válida com as palestras informadas.");
        }
        private static bool TryBuildConferencia(IReadOnlyList<Palestra> palestras, int trackCount, out Conferencia conferencia)
        {
            conferencia = null!;

            var restante = palestras.ToList();
            var morningGroups = new List<List<Palestra>>();

            for (var i = 0; i < trackCount; i++)
            {
                if (!TryTakeSubsetWithExactSum(restante, ConferenciaTimeRules.DuracaoManhaEmMinutos, out var group))
                    return false;

                morningGroups.Add(group);
                RemovePalestras(restante, group);
            }

            var afternoonGroups = new List<List<Palestra>>();

            if (!TrySplitSessaoTarde(restante, trackCount, afternoonGroups))
                return false;

            var tracks = new List<Acompanhamento>();

            for (var i = 0; i < trackCount; i++)
            {
                var morning = new Sessao(
                    TipoSessao.Morning,
                    ConferenciaTimeRules.InicioManha,
                    ConferenciaTimeRules.DuracaoManhaEmMinutos,
                    ConferenciaTimeRules.DuracaoManhaEmMinutos);

                foreach (var talk in morningGroups[i])
                    morning.AddPalestra(talk);

                var afternoon = new Sessao(
                    TipoSessao.Afternoon,
                    ConferenciaTimeRules.InicioTarde,
                    ConferenciaTimeRules.DuracaoMinimaTardeEmMinutos,
                    ConferenciaTimeRules.DuracaoMaximaTardeEmMinutos);

                foreach (var talk in afternoonGroups[i])
                    afternoon.AddPalestra(talk);

                tracks.Add(new Acompanhamento(i + 1, morning, afternoon));
            }

            conferencia = new Conferencia(tracks);
            return true;
        }

        private static bool TrySplitSessaoTarde(List<Palestra> restante, int sessaoParaCriar, List<List<Palestra>> resultado)
        {
            if (sessaoParaCriar == 0)
            {
                return restante.Count == 0;
            }

            var totalrestante = restante.Sum(t => t.DuracaoEmMinutos);
            var minRequired = sessaoParaCriar * ConferenciaTimeRules.DuracaoMinimaTardeEmMinutos;
            var maxAllowed = sessaoParaCriar * ConferenciaTimeRules.DuracaoMaximaTardeEmMinutos;

            if (totalrestante < minRequired || totalrestante > maxAllowed)
                return false;

            if (sessaoParaCriar == 1)
            {
                if (totalrestante is >= ConferenciaTimeRules.DuracaoMinimaTardeEmMinutos and <= ConferenciaTimeRules.DuracaoMaximaTardeEmMinutos)
                {
                    resultado.Add([.. restante]);
                    restante.Clear();
                    return true;
                }

                return false;
            }

            for (var target = ConferenciaTimeRules.DuracaoMaximaTardeEmMinutos; target >= ConferenciaTimeRules.DuracaoMinimaTardeEmMinutos; target -= 5)
            {
                if (!TryTakeSubsetWithExactSum(restante, target, out var group))
                    continue;

                var nextRestante = restante.ExceptByReference(group).ToList();
                var nextResultado = new List<List<Palestra>>(resultado) { group };

                if (TrySplitSessaoTarde(nextRestante, sessaoParaCriar - 1, nextResultado))
                {
                    resultado.Clear();
                    resultado.AddRange(nextResultado);
                    restante.Clear();
                    restante.AddRange(nextRestante);
                    return true;
                }
            }

            return false;
        }

        private static bool TryTakeSubsetWithExactSum(IReadOnlyList<Palestra> palestras, int target, out List<Palestra> selected)
        {
            selected = [];
            return ProcurarSubset(palestras, target, 0, [], selected, new HashSet<string>());
        }

        private static bool ProcurarSubset(
            IReadOnlyList<Palestra> palestras,
            int restanteTarget,
            int startIndex,
            List<Palestra> atual,
            List<Palestra> selecionado,
            HashSet<string> failedStates)
        {
            if (restanteTarget == 0)
            {
                selecionado.AddRange(atual);
                return true;
            }

            if (restanteTarget < 0)
                return false;

            var stateKey = $"{startIndex}:{restanteTarget}";
            if (failedStates.Contains(stateKey))
                return false;

            for (var i = startIndex; i < palestras.Count; i++)
            {
                var talk = palestras[i];
                if (talk.DuracaoEmMinutos > restanteTarget)
                    continue;

                atual.Add(talk);

                if (ProcurarSubset(palestras, restanteTarget - talk.DuracaoEmMinutos, i + 1, atual, selecionado, failedStates))
                    return true;

                atual.RemoveAt(atual.Count - 1);
            }

            failedStates.Add(stateKey);
            return false;
        }

        private static void RemovePalestras(List<Palestra> source, IEnumerable<Palestra> palestrasPraRemover)
        {
            foreach (var palestra in palestrasPraRemover)
                source.Remove(palestra);
        }
    }
    internal static class PalestraEnumerableExtensions
    {
        public static IEnumerable<Palestra> ExceptByReference(this IEnumerable<Palestra> source, IEnumerable<Palestra> itemsToRemove)
        {
            var removeSet = new HashSet<Palestra>(itemsToRemove, ReferenceEqualityComparer.Instance);
            return source.Where(t => !removeSet.Contains(t));
        }
    }
}
