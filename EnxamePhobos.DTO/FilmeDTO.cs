using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DTO
{
    public class FilmeDTO
    {
        public int IdFilme { get; set; }
        public string TituloFilme { get; set; }
        public string ProdutoraFilme { get; set; }
        public int AnoFilme { get; set; }
        public string DuracaoFilme { get; set; }
        public string DescricaoFilme { get; set; }
        public string UrlFilme { get; set; }
        public string LinkFilme { get; set; }
        public string GeneroId { get; set; }
        public string ClassificacaoId { get; set; }

    }
}
