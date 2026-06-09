
using Domain.Enum;
using System.Threading.Tasks;

namespace Domain.Models
{
    public sealed class Sessao
    {
        private readonly List<Palestra> _palestras = [];
        public TipoSessao Tipo { get; }
        public TimeOnly Inicio { get; }
        public int DuracaoMinimaEmMinutos { get; }
        public int DuracaoMaximaEmMinutos { get; }
        public IReadOnlyList<Palestra> Conversas => _palestras;
        public int TotalDurationInMinutes => _palestras.Sum(t => t.DuracaoEmMinutos);
        public TimeOnly EndTime => Inicio.AddMinutes(TotalDurationInMinutes);

        public Sessao(TipoSessao tipo, TimeOnly inicio, int duracaoMinimaEmMinutos, int duracaoMaximaEmMinutos)
        {
            if (duracaoMinimaEmMinutos < 0)
                throw new ArgumentException("A duração mínima não pode ser negativa.", nameof(duracaoMinimaEmMinutos));

            if (duracaoMaximaEmMinutos < duracaoMinimaEmMinutos)
                throw new ArgumentException("A duração máxima deve ser maior ou igual à duração mínima.", nameof(duracaoMaximaEmMinutos));

            Tipo = tipo;
            Inicio = inicio;
            DuracaoMinimaEmMinutos = duracaoMinimaEmMinutos;
            DuracaoMaximaEmMinutos = duracaoMaximaEmMinutos;
        }

        public void AddPalestra(Palestra palestra)
        {
            ArgumentNullException.ThrowIfNull(palestra);

            if (TotalDurationInMinutes + palestra.DuracaoEmMinutos > DuracaoMaximaEmMinutos)
                throw new InvalidOperationException("A palestra excede o limite de tempo da sessão.");

            _palestras.Add(palestra);
        }

        public IReadOnlyList<PalestraMarcada> GetPalestrasMarcadas()
        {
            var currentTime = Inicio;
            var result = new List<PalestraMarcada>();

            foreach (var palestra in _palestras)
            {
                result.Add(new PalestraMarcada(currentTime, palestra));
                currentTime = currentTime.AddMinutes(palestra.DuracaoEmMinutos);
            }

            return result;
        }
    }
}
