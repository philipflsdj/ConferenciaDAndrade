using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public sealed class Palestra
    {
        public string? Titulo { get; }
        public int DuracaoEmMinutos { get; }
        public string? DuracaoOriginalEmTexto { get; }

        public override string ToString() => $"{Titulo} {DuracaoOriginalEmTexto}";

        public Palestra(string titulo, int duracaoEmMinutos, string duracaoOriginalEmTexto)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O título da palestra é obrigatório.", nameof(titulo));

            if (duracaoEmMinutos <= 0)
                throw new ArgumentException("A duração da palestra deve ser maior que zero.", nameof(duracaoEmMinutos));

            Titulo = titulo.Trim();
            DuracaoEmMinutos = duracaoEmMinutos;
            DuracaoOriginalEmTexto = duracaoOriginalEmTexto.Trim();
        }
    }
}
