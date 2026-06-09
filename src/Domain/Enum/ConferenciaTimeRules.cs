using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enum
{
    public static class ConferenciaTimeRules
    {
        public static readonly TimeOnly InicioManha = new(9, 0);
        public static readonly TimeOnly HoraAlmoco = new(12, 0);
        public static readonly TimeOnly InicioTarde = new(13, 0);
        public static readonly TimeOnly EarliestNetworking = new(16, 0);
        public static readonly TimeOnly LatestNetworking = new(17, 0);

        public const int DuracaoManhaEmMinutos = 180;
        public const int DuracaoMinimaTardeEmMinutos = 180; 
        public const int DuracaoMaximaTardeEmMinutos = 240;  
        public const int TrackDuracaoMaximaPalestraEmMinutos = DuracaoManhaEmMinutos + DuracaoMaximaTardeEmMinutos; 
    }
}
