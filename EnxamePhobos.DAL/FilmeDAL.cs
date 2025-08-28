using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DAL
{
    public class FilmeDAL : Conexao
    {
        string msg = "Esse foi mais um erro que eu cometi no meu código";

        //CREATE
        public void CreateFilme(FilmeDTO filme)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("INSERT INTO Filme (TituloFilme, ProdutoraFilme, AnoFilme, DuracaoFilme, DescricaoFilme, UrlFilme, LinkFilme, GeneroId, ClassificacaoId) VALUES(@TituloFilme, @ProdutoraFilme, @AnoFilme, @DuracaoFilme, @DescricaoFilme, @UrlFilme, @LinkFilme, @GeneroId, @ClassificacaoId)", conn);
                cmd.Parameters.AddWithValue("@TituloFilme", filme.TituloFilme);
                cmd.Parameters.AddWithValue("@ProdutoraFilme", filme.ProdutoraFilme);
                cmd.Parameters.AddWithValue("@AnoFilme", filme.AnoFilme);
                cmd.Parameters.AddWithValue("@DuracaoFilme", filme.DuracaoFilme);
                cmd.Parameters.AddWithValue("@DescricaoFilme", filme.DescricaoFilme);
                cmd.Parameters.AddWithValue("@UrlFilme", filme.UrlFilme);
                cmd.Parameters.AddWithValue("@LinkFilme", filme.LinkFilme);
                cmd.Parameters.AddWithValue("@GeneroId", filme.GeneroId);
                cmd.Parameters.AddWithValue("@ClassificacaoId", filme.ClassificacaoId);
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
        public List<FilmeDTO> GetFilme()
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT IdFilme, TituloFilme, ProdutoraFilme, AnoFilme, DuracaoFilme, DescricaoFilme, UrlFilme, LinkFilme, DescricaoGenero, DescricaoClassificacao FROM Filme INNER JOIN Genero ON GeneroId = IdGenero INNER JOIN Classificacao ON ClassificacaoId = IdClassificacao;", conn);
                dr = cmd.ExecuteReader();
                List<FilmeDTO> listFilme = new List<FilmeDTO>(); //ponteiro
                while (dr.Read())
                {
                    FilmeDTO filme = new FilmeDTO();
                    filme.IdFilme = Convert.ToInt32(dr["IdFilme"]);
                    filme.TituloFilme = dr["TituloFilme"].ToString();
                    filme.ProdutoraFilme = dr["ProdutoraFilme"].ToString();
                    filme.AnoFilme = Convert.ToInt32(dr["AnoFilme"]);
                    filme.DuracaoFilme = dr["DuracaoFilme"].ToString();
                    filme.DescricaoFilme = dr["DescricaoFilme"].ToString();
                    filme.UrlFilme = dr["UrlFilme"].ToString();
                    filme.LinkFilme = dr["LinkFilme"].ToString();
                    filme.GeneroId = dr["DescricaoGenero"].ToString();
                    filme.ClassificacaoId = dr["DescricaoClassificacao"].ToString();
                    listFilme.Add(filme);
                }
                return listFilme;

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
        public void UpdateFilme(FilmeDTO filme)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("UPDATE Filme SET TituloFilme = @TituloFilme, ProdutoraFilme = @ProdutoraFilme, AnoFilme = @AnoFilme, DuracaoFilme = @DuracaoFilme, DescricaoFilme = @DescricaoFilme, UrlFilme = @UrlFilme, LinkFilme = @LinkFilme, GeneroId = @GeneroId, ClassificacaoId = @ClassificacaoId WHERE IdFilme = @IdFilme;", conn);
                cmd.Parameters.AddWithValue("@TituloFilme", filme.TituloFilme);
                cmd.Parameters.AddWithValue("@ProdutoraFilme", filme.ProdutoraFilme);
                cmd.Parameters.AddWithValue("@AnoFilme", filme.AnoFilme);
                cmd.Parameters.AddWithValue("@DuracaoFilme", filme.DuracaoFilme);
                cmd.Parameters.AddWithValue("@DescricaoFilme", filme.DescricaoFilme);
                cmd.Parameters.AddWithValue("@UrlFilme", filme.UrlFilme);
                cmd.Parameters.AddWithValue("@LinkFilme", filme.LinkFilme);
                cmd.Parameters.AddWithValue("@GeneroId", filme.GeneroId);
                cmd.Parameters.AddWithValue("@ClassificacaoId", filme.ClassificacaoId);
                //passando o id para condicao WHERE do comando sql
                cmd.Parameters.AddWithValue("@IdFilme", filme.IdFilme);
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
        public void DeleteFilme(int idFilme)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("DELETE FROM Filme WHERE IdFilme = @IdFilme;", conn);
                cmd.Parameters.AddWithValue("@IdFilme", idFilme);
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
        public FilmeDTO SearchID(int idFilme)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Filme WHERE IdFilme = @IdFilme;", conn);
                cmd.Parameters.AddWithValue("@IdFilme", idFilme);
                dr = cmd.ExecuteReader();
                FilmeDTO filme = null; //ponteiro
                if (dr.Read())
                {
                    filme = new FilmeDTO();
                    filme.IdFilme = Convert.ToInt32(dr["IdFilme"]);
                    filme.TituloFilme = dr["TituloFilme"].ToString();
                    filme.ProdutoraFilme = dr["ProdutoraFilme"].ToString();
                    filme.AnoFilme = Convert.ToInt32(dr["AnoFilme"]);
                    filme.DuracaoFilme = dr["DuracaoFilme"].ToString();
                    filme.DescricaoFilme = dr["DescricaoFilme"].ToString();
                    filme.UrlFilme = dr["UrlFilme"].ToString();
                    filme.LinkFilme = dr["LinkFilme"].ToString();
                    filme.GeneroId = dr["GeneroId"].ToString();
                    filme.ClassificacaoId = dr["ClassificacaoId"].ToString();
                }
                return filme;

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
        public FilmeDTO SearchTitle(string tituloFilme)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Filme WHERE TituloFilme = @TituloFilme;", conn);
                cmd.Parameters.AddWithValue("@TituloFilme", tituloFilme);
                dr = cmd.ExecuteReader();
                FilmeDTO filme = null; //ponteiro
                if (dr.Read())
                {
                    filme = new FilmeDTO();
                    filme.IdFilme = Convert.ToInt32(dr["IdFilme"]);
                    filme.TituloFilme = dr["TituloFilme"].ToString();
                    filme.ProdutoraFilme = dr["ProdutoraFilme"].ToString();
                    filme.AnoFilme = Convert.ToInt32(dr["AnoFilme"]);
                    filme.DuracaoFilme = dr["DuracaoFilme"].ToString();
                    filme.DescricaoFilme = dr["DescricaoFilme"].ToString();
                    filme.UrlFilme = dr["UrlFilme"].ToString();
                    filme.LinkFilme = dr["LinkFilme"].ToString();
                    filme.GeneroId = dr["GeneroId"].ToString();
                    filme.ClassificacaoId = dr["ClassificacaoId"].ToString();
                }
                return filme;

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
                List<ClassificacaoDTO> listFilme = new List<ClassificacaoDTO>(); //ponteiro
                while (dr.Read())
                {
                    ClassificacaoDTO filmeCs = new ClassificacaoDTO();
                    filmeCs.IdClassificacao = Convert.ToInt32(dr["IdClassificacao"]);
                    filmeCs.DescricaoClassificacao = dr["DescricaoClassificacao"].ToString();
                    listFilme.Add(filmeCs);
                }
                return listFilme;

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
                List<GeneroDTO> listFilme = new List<GeneroDTO>(); //ponteiro
                while (dr.Read())
                {
                    GeneroDTO filmeGn = new GeneroDTO();
                    filmeGn.IdGenero = Convert.ToInt32(dr["IdGenero"]);
                    filmeGn.DescricaoGenero = dr["DescricaoGenero"].ToString();
                    listFilme.Add(filmeGn);
                }
                return listFilme;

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
        public List<FilmeDTO> FilterByGenero(string genero)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT IdFilme, TituloFilme, ProdutoraFilme, AnoFilme, DuracaoFilme, DescricaoFilme, UrlFilme, LinkFilme, DescricaoGenero, DescricaoClassificacao FROM Filme INNER JOIN Genero ON GeneroId = IdGenero INNER JOIN Classificacao ON ClassificacaoId = IdClassificacao WHERE DescricaoGenero = @DescricaoGenero;", conn);
                cmd.Parameters.AddWithValue("@DescricaoGenero", genero);
                dr = cmd.ExecuteReader();
                List<FilmeDTO> list = new List<FilmeDTO>(); //lista vazia
                while (dr.Read())
                {
                    FilmeDTO filme = new FilmeDTO();
                    filme.IdFilme = Convert.ToInt32(dr["IdFilme"]);
                    filme.TituloFilme = dr["TituloFilme"].ToString();
                    filme.ProdutoraFilme = dr["ProdutoraFilme"].ToString();
                    filme.AnoFilme = Convert.ToInt32(dr["AnoFilme"]);
                    filme.DuracaoFilme = dr["DuracaoFilme"].ToString();
                    filme.DescricaoFilme = dr["DescricaoFilme"].ToString();
                    filme.UrlFilme = dr["UrlFilme"].ToString();
                    filme.LinkFilme = dr["LinkFilme"].ToString();
                    filme.GeneroId = dr["DescricaoGenero"].ToString();
                    filme.ClassificacaoId = dr["DescricaoClassificacao"].ToString();
                    list.Add(filme);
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
        public void AdicionarFavorito(int usuarioId, int filmeId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("INSERT INTO FavoritoFilme (UsuarioId, FilmeId) VALUES (@UsuarioId, @FilmeId)", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("@FilmeId", filmeId);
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
        public List<FavoritoFilmeDTO> ListarFavoritosPorUsuario(int usuarioId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT F.UsuarioId, F.FilmeId, FM.UrlFilme, FM.TituloFilme FROM FavoritoFilme F INNER JOIN Filme FM ON F.FilmeId = FM.IdFilme WHERE F.UsuarioId = @UsuarioId", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                dr = cmd.ExecuteReader();
                List<FavoritoFilmeDTO> favoritos = new List<FavoritoFilmeDTO>();

                while (dr.Read())
                {
                    FavoritoFilmeDTO favorito = new FavoritoFilmeDTO();
                    favorito.UsuarioId = Convert.ToInt32(dr["UsuarioId"]);
                    favorito.FilmeId = Convert.ToInt32(dr["FilmeId"]);
                    favorito.UrlFilme = dr["UrlFilme"].ToString();
                    favorito.TituloFilme = dr["TituloFilme"].ToString();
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
        public void RemoverFavorito(int usuarioId, int filmeId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("DELETE FROM FavoritoFilme WHERE UsuarioId = @UsuarioId AND FilmeId = @FilmeId", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("@FilmeId", filmeId);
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
        public bool VerificarFavorito(int usuarioId, int filmeId)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT COUNT(*) FROM FavoritoFilme WHERE UsuarioId = @UsuarioId AND FilmeId = @FilmeId", conn);
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                cmd.Parameters.AddWithValue("@FilmeId", filmeId);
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
