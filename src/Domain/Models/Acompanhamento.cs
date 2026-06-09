using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Domain.Models
{
    public sealed class Acompanhamento
    {
        public int Numero { get; }
        public Sessao? SessaoManha { get; }
        public Sessao? SessaoTarde { get; }

        public Acompanhamento(int numero, Sessao sessaoManha, Sessao sessaoTarde)
        {
            if (numero <= 0)
                throw new ArgumentException("O número da trilha deve ser maior que zero.", nameof(numero));

            Numero = numero;
            SessaoManha = sessaoManha ?? throw new ArgumentNullException(nameof(sessaoManha));
            SessaoTarde = sessaoTarde ?? throw new ArgumentNullException(nameof(sessaoTarde));
        }

        public TimeOnly NetworkingInicio
        {
            get
            {
                var Pm = new TimeOnly(16, 0);
                return SessaoTarde.EndTime < Pm ? Pm : SessaoTarde.EndTime;
            }
        }
    }
}
