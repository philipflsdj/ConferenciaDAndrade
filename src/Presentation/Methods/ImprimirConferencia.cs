using Domain.Enum;
using Domain.Interface;
using Domain.Models;
using System.Text;


namespace Presentation.Methods
{
    public sealed class ImprimirConferencia : IImprimirConferencia
    {
        private static string FormatTime(TimeOnly time) => $"{time:HH:mm}H";

        public string Imprimir(Conferencia conferencia)
        {
            ArgumentNullException.ThrowIfNull(conferencia);

            var builder = new StringBuilder();

            foreach (var track in conferencia.Acompanhamentos)
            {
                builder.AppendLine($"Trilha {track.Numero}:");
                AppendSessao(builder, track.SessaoManha);
                builder.AppendLine($"{FormatTime(ConferenciaTimeRules.HoraAlmoco)} Almoço");
                AppendSessao(builder, track.SessaoTarde);
                builder.AppendLine($"{FormatTime(track.NetworkingInicio)} Networking Event");
                builder.AppendLine();
            }

            return builder.ToString().TrimEnd();
        }
        private static void AppendSessao(StringBuilder builder, Sessao session)
        {
            foreach (var scheduledTalk in session.GetPalestrasMarcadas())
                builder.AppendLine($"{FormatTime(scheduledTalk.Inicio)} {scheduledTalk.Palestra}");
        }
    }
}
