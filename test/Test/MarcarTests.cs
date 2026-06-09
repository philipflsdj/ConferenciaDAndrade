
using Domain.Models;
using Presentation.Methods;

namespace ConferenceScheduler.Tests;

public sealed class MarcarTests
{
    [Fact]
    public void Marcar_ShouldCriarConferenciaValida_ParaInput()
    {
        var palestras = new ConversaoPalestra().Converter(Input.Lines);
        var conferencia = new AgendadorConferenciaRetrocesso().Marcar(palestras);

        Assert.Equal(2, conferencia.Acompanhamentos.Count);
        Assert.Equal(palestras.Count, conferencia.Acompanhamentos.SelectMany(t => t.SessaoManha.Palestras.Concat(t.SessaoTarde.Palestras)).Count());

        foreach (var track in conferencia.Acompanhamentos)
        {
            Assert.Equal(180, track.SessaoManha.TotalDurationInMinutes);
            Assert.InRange(track.SessaoTarde.TotalDurationInMinutes, 180, 240);
            Assert.InRange(track.NetworkingInicio, new TimeOnly(16, 0), new TimeOnly(17, 0));
        }
    }

    [Fact]
    public void Marcar_ShouldThrowException_QuandoAgendaNaoExist()
    {
        var palestras = new List<Palestra>
        {
            new("Palestra inválida", 500, "500min")
        };

        Assert.Throws<InvalidOperationException>(() => new AgendadorConferenciaRetrocesso().Marcar(palestras));
    }
}
