using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public sealed class PalestraMarcada
    {
        public TimeOnly Inicio { get; }
        public Palestra? Palestra { get; }

        public PalestraMarcada(TimeOnly inicio, Palestra palestra)
        {
            Inicio = inicio;
            Palestra = palestra ?? throw new ArgumentNullException(nameof(palestra));
        }


    }
}
