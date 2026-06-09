using Presentation.Methods;

namespace ConferenceScheduler.Tests;

public sealed class PalestraConversaoTests
{
    [Fact]
    public void Converter_ShouldConvertLightningPalestraPara5Minutos()
    {
        var conversao = new ConversaoPalestra();

        var palestras = conversao.Converter(["Python for .Net Developers relâmpago"]);

        Assert.Single(palestras);
        Assert.Equal("Python for .Net Developers", palestras[0].Titulo);
        Assert.Equal(5, palestras[0].DuracaoEmMinutos);
        Assert.Equal("relâmpago", palestras[0].DuracaoOriginalEmTexto);
    }

    [Fact]
    public void Conveter_ShouldThrowException_QuandoLinhaInvalida()
    {
        var parser = new ConversaoPalestra();

        Assert.Throws<FormatException>(() => parser.Converter(["Palestra sem duração"]));
    }
}
