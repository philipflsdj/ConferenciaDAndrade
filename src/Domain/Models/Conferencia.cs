using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public sealed class Conferencia
    {
        public IReadOnlyList<Acompanhamento> Acompanhamentos { get; }
        
        public Conferencia(IEnumerable<Acompanhamento> tracks)
        {
            Acompanhamentos = tracks?.ToList() ?? throw new ArgumentNullException(nameof(tracks));

            if (Acompanhamentos.Count == 0)
                throw new ArgumentException("A conferência deve possuir ao menos uma trilha.", nameof(tracks));
        }

    }
}
