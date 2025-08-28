using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DAL
{
    public class SerieDAL : Conexao
    {
        string msg = "Esse foi mais um erro que eu cometi no meu código";

        //CREATE
        public void CreateSerie(SerieDTO serie)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("INSERT INTO Serie (TituloSerie, ProdutoraSerie, AnoSerie, DuracaoSerie, DescricaoSerie, UrlSerie, LinkSerie, GeneroId, ClassificacaoId) VALUES(@TituloSerie, @ProdutoraSerie, @AnoSerie, @DuracaoSerie, @DescricaoSerie, @UrlSerie, @linkSerie, @GeneroId, @ClassificacaoId)", conn);
                cmd.Parameters.AddWithValue("@TituloSerie", serie.TituloSerie);
                cmd.Parameters.AddWithValue("@ProdutoraSerie", serie.ProdutoraSerie);
                cmd.Parameters.AddWithValue("@AnoSerie", serie.AnoSerie);
                cmd.Parameters.AddWithValue("@DuracaoSerie", serie.DuracaoSerie);
                cmd.Parameters.AddWithValue("@DescricaoSerie", serie.DescricaoSerie);
                cmd.Parameters.AddWithValue("@UrlSerie", serie.UrlSerie);
                cmd.Parameters.AddWithValue("@LinkSerie", serie.LinkSerie);
                cmd.Parameters.AddWithValue("@GeneroId", serie.GeneroId);
                cmd.Parameters.AddWithValue("@ClassificacaoId", serie.ClassificacaoId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //READ
        public List<SerieDTO> GetSerie()
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT IdSerie, TituloSerie, ProdutoraSerie, AnoSerie, DuracaoSerie, DescricaoSerie, UrlSerie, LinkSerie, DescricaoGenero, DescricaoClassificacao FROM Serie INNER JOIN Genero ON GeneroId = IdGenero INNER JOIN Classificacao ON ClassificacaoId = IdClassificacao;", conn);
                dr = cmd.ExecuteReader();
                List<SerieDTO> listSerie = new List<SerieDTO>(); //ponteiro
                while (dr.Read())
                {
                    SerieDTO serie = new SerieDTO();
                    serie.IdSerie = Convert.ToInt32(dr["IdSerie"]);
                    serie.TituloSerie = dr["TituloSerie"].ToString();
                    serie.ProdutoraSerie = dr["ProdutoraSerie"].ToString();
                    serie.AnoSerie = Convert.ToInt32(dr["AnoSerie"]);
                    serie.DuracaoSerie = dr["DuracaoSerie"].ToString();
                    serie.DescricaoSerie = dr["DescricaoSerie"].ToString();
                    serie.UrlSerie = dr["UrlSerie"].ToString();
                    serie.LinkSerie = dr["LinkSerie"].ToString();
                    serie.GeneroId = dr["DescricaoGenero"].ToString();
                    serie.ClassificacaoId = dr["DescricaoClassificacao"].ToString();
                    listSerie.Add(serie);
                }
                return listSerie;

            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //UPDATE
        public void UpdateSerie(SerieDTO serie)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("UPDATE Serie SET TituloSerie = @TituloSerie, ProdutoraSerie = @ProdutoraSerie, AnoSerie = @AnoSerie, DuracaoSerie = @DuracaoSerie, DescricaoSerie = @DescricaoSerie, UrlSerie = @UrlSerie, LinkSerie = @LinkSerie, GeneroId = @GeneroId, ClassificacaoId = @ClassificacaoId WHERE IdSerie = @IdSerie;", conn);
                cmd.Parameters.AddWithValue("@TituloSerie", serie.TituloSerie);
                cmd.Parameters.AddWithValue("@ProdutoraSerie", serie.ProdutoraSerie);
                cmd.Parameters.AddWithValue("@AnoSerie", serie.AnoSerie);
                cmd.Parameters.AddWithValue("@DuracaoSerie", serie.DuracaoSerie);
                cmd.Parameters.AddWithValue("@DescricaoSerie", serie.DescricaoSerie);
                cmd.Parameters.AddWithValue("@UrlSerie", serie.UrlSerie);
                cmd.Parameters.AddWithValue("@LinkSerie", serie.LinkSerie);
                cmd.Parameters.AddWithValue("@GeneroId", serie.GeneroId);
                cmd.Parameters.AddWithValue("@ClassificacaoId", serie.ClassificacaoId);
                //passando o id para condicao WHERE do comando sql
                cmd.Parameters.AddWithValue("@IdSerie", serie.IdSerie);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //DELETE
        public void DeleteSerie(int idSerie)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("DELETE FROM Serie WHERE IdSerie = @IdSerie;", conn);
                cmd.Parameters.AddWithValue("@IdSerie", idSerie);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //SEARCHBYID
        public SerieDTO SearchID(int idSerie)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Serie WHERE IdSerie = @IdSerie;", conn);
                cmd.Parameters.AddWithValue("@IdSerie", idSerie);
                dr = cmd.ExecuteReader();
                SerieDTO serie = null; //ponteiro
                if (dr.Read())
                {
                    serie = new SerieDTO();
                    serie.IdSerie = Convert.ToInt32(dr["IdSerie"]);
                    serie.TituloSerie = dr["TituloSerie"].ToString();
                    serie.ProdutoraSerie = dr["ProdutoraSerie"].ToString();
                    serie.AnoSerie = Convert.ToInt32(dr["AnoSerie"]);
                    serie.DuracaoSerie = dr["DuracaoSerie"].ToString();
                    serie.DescricaoSerie = dr["DescricaoSerie"].ToString();
                    serie.UrlSerie = dr["UrlSerie"].ToString();
                    serie.LinkSerie = dr["LinkSerie"].ToString();
                    serie.GeneroId = dr["GeneroId"].ToString();
                    serie.ClassificacaoId = dr["ClassificacaoId"].ToString();
                }
                return serie;

            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //SEARCHBYTITULO
        public SerieDTO SearchTitle(string tituloSerie)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Serie WHERE TituloSerie = @TituloSerie;", conn);
                cmd.Parameters.AddWithValue("@TituloSerie", tituloSerie);
                dr = cmd.ExecuteReader();
                SerieDTO serie = null; //ponteiro
                if (dr.Read())
                {
                    serie = new SerieDTO();
                    serie.IdSerie = Convert.ToInt32(dr["IdSerie"]);
                    serie.TituloSerie = dr["TituloSerie"].ToString();
                    serie.ProdutoraSerie = dr["ProdutoraSerie"].ToString();
                    serie.AnoSerie = Convert.ToInt32(dr["AnoSerie"]);
                    serie.DuracaoSerie = dr["DuracaoSerie"].ToString();
                    serie.DescricaoSerie = dr["DescricaoSerie"].ToString();
                    serie.UrlSerie = dr["UrlSerie"].ToString();
                    serie.LinkSerie = dr["LinkSerie"].ToString();
                    serie.GeneroId = dr["GeneroId"].ToString();
                    serie.ClassificacaoId = dr["ClassificacaoId"].ToString();
                }
                return serie;

            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //LoadDDLClassificacao
        public List<ClassificacaoDTO> LoadDDLClassificacao()
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Classificacao;", conn);
                dr = cmd.ExecuteReader();
                List<ClassificacaoDTO> listSerie = new List<ClassificacaoDTO>(); //ponteiro
                while (dr.Read())
                {
                    ClassificacaoDTO serieCs = new ClassificacaoDTO();
                    serieCs.IdClassificacao = Convert.ToInt32(dr["IdClassificacao"]);
                    serieCs.DescricaoClassificacao = dr["DescricaoClassificacao"].ToString();
                    listSerie.Add(serieCs);
                }
                return listSerie;

            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //LoadDDLGenero
        public List<GeneroDTO> LoadDDLGenero()
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Genero;", conn);
                dr = cmd.ExecuteReader();
                List<GeneroDTO> listSerie = new List<GeneroDTO>(); //ponteiro
                while (dr.Read())
                {
                    GeneroDTO serieGn = new GeneroDTO();
                    serieGn.IdGenero = Convert.ToInt32(dr["IdGenero"]);
                    serieGn.DescricaoGenero = dr["DescricaoGenero"].ToString();
                    listSerie.Add(serieGn);
                }
                return listSerie;

            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //FILTERBYGENERO
        public List<SerieDTO> FilterByGenero(string genero)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT IdSerie, TituloSerie, ProdutoraSerie, AnoSerie, DuracaoSerie, DescricaoSerie, UrlSerie, LinkSerie, DescricaoGenero, DescricaoClassificacao FROM Serie INNER JOIN Genero ON GeneroId = IdGenero INNER JOIN Classificacao ON ClassificacaoId = IdClassificacao WHERE DescricaoGenero = @DescricaoGenero;", conn);
                cmd.Parameters.AddWithValue("@DescricaoGenero", genero);
                dr = cmd.ExecuteReader();
                List<SerieDTO> list = new List<SerieDTO>(); //lista vazia
                while (dr.Read())
                {
                    SerieDTO serie = new SerieDTO();
                    serie.IdSerie = Convert.ToInt32(dr["IdSerie"]);
                    serie.TituloSerie = dr["TituloSerie"].ToString();
                    serie.ProdutoraSerie = dr["ProdutoraSerie"].ToString();
                    serie.AnoSerie = Convert.ToInt32(dr["AnoSerie"]);
                    serie.DuracaoSerie = dr["DuracaoSerie"].ToString();
                    serie.DescricaoSerie = dr["DescricaoSerie"].ToString();
                    serie.UrlSerie = dr["UrlSerie"].ToString();
                    serie.LinkSerie = dr["LinkSerie"].ToString();
                    serie.GeneroId = dr["DescricaoGenero"].ToString();
                    serie.ClassificacaoId = dr["DescricaoClassificacao"].ToString();
                    list.Add(serie);
                }
                return list;

            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //ADDFAVORITE
        public void AdicionarFavorito(int usuarioId, int serieId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("INSERT INTO FavoritoSerie (UsuarioId, SerieId) VALUES (@UsuarioId, @SerieId)", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("@SerieId", serieId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //LISTFAVORITE
        public List<FavoritoSerieDTO> ListarFavoritosPorUsuario(int usuarioId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT F.UsuarioId, F.SerieId, FM.UrlSerie, FM.TituloSerie FROM FavoritoSerie F INNER JOIN Serie FM ON F.SerieId = FM.IdSerie WHERE F.UsuarioId = @UsuarioId", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                dr = cmd.ExecuteReader();
                List<FavoritoSerieDTO> favoritos = new List<FavoritoSerieDTO>();

                while (dr.Read())
                {
                    FavoritoSerieDTO favorito = new FavoritoSerieDTO();
                    favorito.UsuarioId = Convert.ToInt32(dr["UsuarioId"]);
                    favorito.SerieId = Convert.ToInt32(dr["SerieId"]);
                    favorito.UrlSerie = dr["UrlSerie"].ToString();
                    favorito.TituloSerie = dr["TituloSerie"].ToString();
                    favoritos.Add(favorito);
                }
                return favoritos;
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //REMOVEFAVORITE
        public void RemoverFavorito(int usuarioId, int serieId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("DELETE FROM FavoritoSerie WHERE UsuarioId = @UsuarioId AND SerieId = @SerieId", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("@SerieId", serieId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }

        //VERIFYFAVORITE
        public bool VerificarFavorito(int usuarioId, int serieId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT COUNT(*) FROM FavoritoSerie WHERE UsuarioId = @UsuarioId AND SerieId = @SerieId", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("@SerieId", serieId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"{msg} - {ex.Message}");
            }
            finally
            {
                Desconectar();
            }
        }
    }
}
