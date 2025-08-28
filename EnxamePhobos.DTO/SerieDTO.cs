using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DTO
{
    public class SerieDTO
    {
        public int IdSerie { get; set; }
        public string TituloSerie { get; set; }
        public string ProdutoraSerie { get; set; }
        public int AnoSerie { get; set; }
        public string DuracaoSerie { get; set; }
        public string DescricaoSerie { get; set; }
        public string UrlSerie { get; set; }
        public string LinkSerie { get; set; }
        public string GeneroId { get; set; }
        public string ClassificacaoId { get; set; }
    }
}
