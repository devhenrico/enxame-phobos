using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DTO
{
    public class FavoritoFilmeDTO
    {
        public int UsuarioId { get; set; }
        public int FilmeId { get; set; }
        public string UrlFilme { get; set; }
        public string TituloFilme { get; set; }
    }
}
