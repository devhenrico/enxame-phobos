using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DTO
{
    public class FavoritoSerieDTO
    {
        public int UsuarioId { get; set; }
        public int SerieId { get; set; }
        public string UrlSerie { get; set; }
        public string TituloSerie { get; set; }
    }
}
