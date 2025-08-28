using EnxamePhobos.DAL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.BLL
{
    public class SerieBLL
    {
        SerieDTO serieDTO = new SerieDTO();
        SerieDAL serieDAL = new SerieDAL();

        //CREATE
        public void CreateSerieBLL(SerieDTO serie)
        {
            serieDAL.CreateSerie(serie);
        }

        //READ
        public List<SerieDTO> GetSerieBLL()
        {
            return serieDAL.GetSerie();
        }

        //UPDATE
        public void UpdateSerieBLL(SerieDTO serie)
        {
            serieDAL.UpdateSerie(serie);
        }

        //DELETE
        public void DeleteSerieBLL(int idSerie)
        {
            serieDAL.DeleteSerie(idSerie);
        }

        //SEARCHBYID
        public SerieDTO SearchIDBLL(int idSerie)
        {
            return serieDAL.SearchID(idSerie);
        }

        //SEARCHBYTITLE
        public SerieDTO SearchTitleBLL(string nomeSerie)
        {
            return serieDAL.SearchTitle(nomeSerie);
        }

        //LoadDDLClassificacao
        public List<ClassificacaoDTO> LoadDDLClassificacaoBLL()
        {
            return serieDAL.LoadDDLClassificacao();
        }

        //LoadDDLGenero
        public List<GeneroDTO> LoadDDLGeneroBLL()
        {
            return serieDAL.LoadDDLGenero();
        }

        //FILTERBYGENERO
        public List<SerieDTO> FilterByGeneroBLL(string genero)
        {
            return serieDAL.FilterByGenero(genero);
        }

        //ADDFAVORITE
        public void AdicionarFavoritoBLL(int usuarioId, int serieId)
        {
            serieDAL.AdicionarFavorito(usuarioId, serieId);
        }

        //LISTFAVORITE
        public List<FavoritoSerieDTO> ListarFavoritosPorUsuarioBLL(int usuarioId)
        {
            return serieDAL.ListarFavoritosPorUsuario(usuarioId);
        }

        //REMOVEFAVORITE
        public void RemoverFavoritoBLL(int usuarioId, int serieId)
        {
            serieDAL.RemoverFavorito(usuarioId, serieId);
        }

        //VERIFYFAVORITE
        public bool VerificarFavoritoBLL(int usuarioId, int serieId)
        {
            return serieDAL.VerificarFavorito(usuarioId, serieId);
        }
    }
}
