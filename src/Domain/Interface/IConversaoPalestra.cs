using Domain.Models;

namespace Domain.Interface
{
    public interface IConversaoPalestra
    {
        IReadOnlyList<Palestra> Converter(IEnumerable<string> linhas);
    }
}
