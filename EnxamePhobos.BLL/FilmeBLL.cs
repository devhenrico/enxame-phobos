using EnxamePhobos.DAL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.BLL
{
    public class FilmeBLL
    {
        //objeto global
        FilmeDTO filmeDTO = new FilmeDTO();
        FilmeDAL filmeDAL = new FilmeDAL();

        //CREATE
        public void CreateFilmeBLL(FilmeDTO filme)
        {
            filmeDAL.CreateFilme(filme);
        }

        //READ
        public List<FilmeDTO> GetFilmeBLL()
        {
            return filmeDAL.GetFilme();
        }

        //UPDATE
        public void UpdateFilmeBLL(FilmeDTO filme)
        {
            filmeDAL.UpdateFilme(filme);
        }

        //DELETE
        public void DeleteFilmeBLL(int idFilme)
        {
            filmeDAL.DeleteFilme(idFilme);
        }

        //SEARCHBYID
        public FilmeDTO SearchIDBLL(int idFilme)
        {
            return filmeDAL.SearchID(idFilme);
        }

        //SEARCHBYTITLE
        public FilmeDTO SearchTitleBLL(string nomeFilme)
        {
            return filmeDAL.SearchTitle(nomeFilme);
        }

        //LoadDDLClassificacao
        public List<ClassificacaoDTO> LoadDDLClassificacaoBLL()
        {
            return filmeDAL.LoadDDLClassificacao();
        }

        //LoadDDLGenero
        public List<GeneroDTO> LoadDDLGeneroBLL()
        {
            return filmeDAL.LoadDDLGenero();
        }

        //FILTERBYGENERO
        public List<FilmeDTO> FilterByGeneroBLL(string genero)
        {
            return filmeDAL.FilterByGenero(genero);
        }

        //ADDFAVORITE
        public void AdicionarFavoritoBLL(int usuarioId, int filmeId)
        {
            filmeDAL.AdicionarFavorito(usuarioId, filmeId);
        }

        //LISTFAVORITE
        public List<FavoritoFilmeDTO> ListarFavoritosPorUsuarioBLL(int usuarioId)
        {
            return filmeDAL.ListarFavoritosPorUsuario(usuarioId);
        }

        //REMOVEFAVORITE
        public void RemoverFavoritoBLL(int usuarioId, int filmeId)
        {
            filmeDAL.RemoverFavorito(usuarioId, filmeId);
        }

        //VERIFYFAVORITE
        public bool VerificarFavoritoBLL(int usuarioId, int filmeId)
        {
            return filmeDAL.VerificarFavorito(usuarioId, filmeId);
        }
    }
}
