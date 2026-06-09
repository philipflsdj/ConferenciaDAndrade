using Domain.Models;


namespace Domain.Interface
{
    public interface IMarcarConferencia
    {
        Conferencia Marcar(IReadOnlyList<Palestra> palestras);
    }
}
