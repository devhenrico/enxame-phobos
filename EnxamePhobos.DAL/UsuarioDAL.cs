using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.DAL
{
    public class UsuarioDAL : Conexao
    {
        string msg = "Esse foi mais um erro que eu cometi no meu código";

        //AUTHENTIC
        public UsuarioDTO AuthenticUser(string emailUser, string senhaUser)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Usuario WHERE EmailUsuario = @emailUsuario AND SenhaUsuario = @senhaUsuario;", conn);
                cmd.Parameters.AddWithValue("@emailUsuario", emailUser);
                cmd.Parameters.AddWithValue("@senhaUsuario", senhaUser);
                dr = cmd.ExecuteReader();
                UsuarioDTO user = null; //ponteiro
                if (dr.Read())
                {
                    user = new UsuarioDTO();
                    user.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    user.NomeUsuario = dr["NomeUsuario"].ToString();
                    user.EmailUsuario = dr["EmailUsuario"].ToString();
                    user.SenhaUsuario = dr["SenhaUsuario"].ToString();
                    user.NumeroUsuario = dr["NumeroUsuario"].ToString();
                    user.DataNascimento = Convert.ToDateTime(dr["DataNascimento"]);
                    user.FotoPerfil = dr["FotoPerfil"].ToString();
                    user.UsuarioTp = dr["UsuarioTp"].ToString();
                }
                return user;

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

        //CRUD

        //CREATE
        public void CreateUser(UsuarioDTO user)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("INSERT INTO Usuario (NomeUsuario, EmailUsuario, NumeroUsuario, SenhaUsuario, DataNascimento, FotoPerfil, UsuarioTp) VALUES(@NomeUsuario, @EmailUsuario, @NumeroUsuario, @SenhaUsuario, @DataNascimento, @FotoPerfil, @UsuarioTp)", conn);
                cmd.Parameters.AddWithValue("@NomeUsuario", user.NomeUsuario);
                cmd.Parameters.AddWithValue("@EmailUsuario", user.EmailUsuario);
                cmd.Parameters.AddWithValue("@NumeroUsuario", user.SenhaUsuario);
                cmd.Parameters.AddWithValue("@SenhaUsuario", user.SenhaUsuario);
                cmd.Parameters.AddWithValue("@DataNascimento", user.DataNascimento);
                cmd.Parameters.AddWithValue("@FotoPerfil", user.FotoPerfil);
                cmd.Parameters.AddWithValue("@UsuarioTp", user.UsuarioTp);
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

        //CREATE
        public void CreateNewUser(UsuarioDTO user)
        {
            try
            {
                Conectar();

                if (string.IsNullOrEmpty(user.FotoPerfil))
                {
                    user.FotoPerfil = "~/img/perfil-user.png";
                }

                cmd = new SqlCommand("INSERT INTO Usuario (NomeUsuario, EmailUsuario, NumeroUsuario, SenhaUsuario, DataNascimento, FotoPerfil, UsuarioTp) VALUES(@NomeUsuario, @EmailUsuario, @NumeroUsuario, @SenhaUsuario, @DataNascimento, @FotoPerfil, @UsuarioTp)", conn);
                cmd.Parameters.AddWithValue("@NomeUsuario", user.NomeUsuario);
                cmd.Parameters.AddWithValue("@EmailUsuario", user.EmailUsuario);
                cmd.Parameters.AddWithValue("@NumeroUsuario", user.NumeroUsuario);
                cmd.Parameters.AddWithValue("@SenhaUsuario", user.SenhaUsuario);
                cmd.Parameters.AddWithValue("@DataNascimento", user.DataNascimento);
                cmd.Parameters.AddWithValue("@FotoPerfil", user.FotoPerfil);
                cmd.Parameters.AddWithValue("@UsuarioTp", 2);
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
        public List<UsuarioDTO> GetUser()
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT IdUsuario, NomeUsuario, EmailUsuario, NumeroUsuario, SenhaUsuario, DataNascimento, FotoPerfil, DescricaoTipoUsuario FROM Usuario INNER JOIN TipoUsuario ON UsuarioTp = IdTipoUsuario;", conn);
                dr = cmd.ExecuteReader();
                List<UsuarioDTO> listUser = new List<UsuarioDTO>(); //ponteiro
                while (dr.Read())
                {
                    UsuarioDTO user = new UsuarioDTO();
                    user.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    user.NomeUsuario = dr["NomeUsuario"].ToString();
                    user.EmailUsuario = dr["EmailUsuario"].ToString();
                    user.NumeroUsuario = dr["NumeroUsuario"].ToString();
                    user.SenhaUsuario = dr["SenhaUsuario"].ToString();
                    user.DataNascimento = Convert.ToDateTime(dr["DataNascimento"]);
                    user.FotoPerfil = dr["FotoPerfil"].ToString();
                    user.UsuarioTp = dr["DescricaoTipoUsuario"].ToString();
                    listUser.Add(user);
                }
                return listUser;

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
        public void UpdateUser(UsuarioDTO user)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("UPDATE Usuario SET NomeUsuario = @NomeUsuario, EmailUsuario = @EmailUsuario, NumeroUsuario = @NumeroUsuario, SenhaUsuario = @SenhaUsuario, DataNascimento = @DataNascimento, FotoPerfil = @FotoPerfil, UsuarioTp = @UsuarioTp WHERE IdUsuario = @IdUsuario;", conn);
                cmd.Parameters.AddWithValue("@NomeUsuario", user.NomeUsuario);
                cmd.Parameters.AddWithValue("@EmailUsuario", user.EmailUsuario);
                cmd.Parameters.AddWithValue("@NumeroUsuario", user.NumeroUsuario);
                cmd.Parameters.AddWithValue("@SenhaUsuario", user.SenhaUsuario);
                cmd.Parameters.AddWithValue("@DataNascimento", user.DataNascimento);
                cmd.Parameters.AddWithValue("@FotoPerfil", user.FotoPerfil);
                cmd.Parameters.AddWithValue("@UsuarioTp", user.UsuarioTp);
                //passando o id para condicao WHERE do comando sql
                cmd.Parameters.AddWithValue("@IdUsuario", user.IdUsuario);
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
        public void DeleteUser(int idUser)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("DELETE FROM Usuario WHERE IdUsuario = @IdUsuario;", conn);
                cmd.Parameters.AddWithValue("@IdUsuario", idUser);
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
        public UsuarioDTO SearchID(int idUser)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Usuario WHERE IdUsuario = @IdUsuario;", conn);
                cmd.Parameters.AddWithValue("@IdUsuario", idUser);
                dr = cmd.ExecuteReader();
                UsuarioDTO user = null; //ponteiro
                if (dr.Read())
                {
                    user = new UsuarioDTO();
                    user.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    user.NomeUsuario = dr["NomeUsuario"].ToString();
                    user.EmailUsuario = dr["EmailUsuario"].ToString();
                    user.NumeroUsuario = dr["NumeroUsuario"].ToString();
                    user.SenhaUsuario = dr["SenhaUsuario"].ToString();
                    user.DataNascimento = Convert.ToDateTime(dr["DataNascimento"]);
                    user.FotoPerfil = dr["FotoPerfil"].ToString();
                    user.UsuarioTp = dr["UsuarioTp"].ToString();
                }
                return user;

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

        //SEARCHBYNAME
        public UsuarioDTO SearchName(string nomeUser)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Usuario WHERE NomeUsuario = @NomeUsuario;", conn);
                cmd.Parameters.AddWithValue("@NomeUsuario", nomeUser);
                dr = cmd.ExecuteReader();
                UsuarioDTO user = null; //ponteiro
                if (dr.Read())
                {
                    user = new UsuarioDTO();
                    user.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    user.NomeUsuario = dr["NomeUsuario"].ToString();
                    user.EmailUsuario = dr["EmailUsuario"].ToString();
                    user.NumeroUsuario = dr["NumeroUsuario"].ToString();
                    user.SenhaUsuario = dr["SenhaUsuario"].ToString();
                    user.DataNascimento = Convert.ToDateTime(dr["DataNascimento"]);
                    user.FotoPerfil = dr["FotoPerfil"].ToString();
                    user.UsuarioTp = dr["UsuarioTp"].ToString();
                }
                return user;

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

        //SEARCHBYEMAIL
        public UsuarioDTO SearchEmail(string emailUser)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM Usuario WHERE EmailUsuario = @EmailUsuario;", conn);
                cmd.Parameters.AddWithValue("@EmailUsuario", emailUser);
                dr = cmd.ExecuteReader();
                UsuarioDTO user = null; //ponteiro
                if (dr.Read())
                {
                    user = new UsuarioDTO();
                    user.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    user.NomeUsuario = dr["NomeUsuario"].ToString();
                    user.EmailUsuario = dr["EmailUsuario"].ToString();
                    user.NumeroUsuario = dr["NumeroUsuario"].ToString();
                    user.SenhaUsuario = dr["SenhaUsuario"].ToString();
                    user.DataNascimento = Convert.ToDateTime(dr["DataNascimento"]);
                    user.FotoPerfil = dr["FotoPerfil"].ToString();
                    user.UsuarioTp = dr["UsuarioTp"].ToString();
                }
                return user;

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

        //LoadDDList
        public List<TipoUsuarioDTO> GetTypeUser()
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT * FROM TipoUsuario;", conn);
                dr = cmd.ExecuteReader();
                List<TipoUsuarioDTO> listUser = new List<TipoUsuarioDTO>(); //ponteiro
                while (dr.Read())
                {
                    TipoUsuarioDTO userTp = new TipoUsuarioDTO();
                    userTp.IdTipoUsuario = Convert.ToInt32(dr["IdTipoUsuario"]);
                    userTp.DescricaoTipoUsuario = dr["DescricaoTipoUsuario"].ToString();
                    listUser.Add(userTp);
                }
                return listUser;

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

        //FILTERBYTYPEUSER
        public List<UsuarioDTO> FilterByTypeUser(string userType)
        {
            try
            {
                Conectar();
                cmd = new SqlCommand("SELECT IdUsuario, NomeUsuario, EmailUsuario, SenhaUsuario, DataNascimento, NumeroUsuario, FotoPerfil, DescricaoTipoUsuario FROM Usuario INNER JOIN TipoUsuario ON UsuarioTp = IdTipoUsuario WHERE DescricaoTipoUsuario = @DescricaoTipoUsuario;", conn);
                cmd.Parameters.AddWithValue("@DescricaoTipoUsuario", userType);
                dr = cmd.ExecuteReader();
                List<UsuarioDTO> list = new List<UsuarioDTO>(); //lista vazia
                while (dr.Read())
                {
                    UsuarioDTO user = new UsuarioDTO();
                    user.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    user.NomeUsuario = dr["NomeUsuario"].ToString();
                    user.EmailUsuario = dr["EmailUsuario"].ToString();
                    user.NumeroUsuario = dr["NumeroUsuario"].ToString();
                    user.SenhaUsuario = dr["SenhaUsuario"].ToString();
                    user.DataNascimento = Convert.ToDateTime(dr["DataNascimento"]);
                    user.FotoPerfil = dr["FotoPerfil"].ToString();
                    user.UsuarioTp = dr["DescricaoTipoUsuario"].ToString();
                    list.Add(user);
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
    }
}