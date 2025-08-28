using EnxamePhobos.DAL;
using EnxamePhobos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnxamePhobos.BLL
{
    public class UsuarioBLL
    {
        //objeto global
        UsuarioDTO userDTO = new UsuarioDTO();
        UsuarioDAL userDAL = new UsuarioDAL();

        //AUTHENTIC
        public UsuarioDTO AuthenticUserBLL(string email, string password)
        {
            return userDAL.AuthenticUser(email, password);
        }

        //CREATE
        public void CreateUserBLL(UsuarioDTO user)
        {
            userDAL.CreateUser(user);
        }

        public void CreateNewUserBLL(UsuarioDTO user)
        {
            userDAL.CreateNewUser(user);
        }

        //READ
        public List<UsuarioDTO> GetUserBLL()
        {
            return userDAL.GetUser();
        }

        //UPDATE
        public void UpdateUserBLL(UsuarioDTO user)
        {
            userDAL.UpdateUser(user);
        }

        //DELETE
        public void DeleteUserBLL(int idUser)
        {
            userDAL.DeleteUser(idUser);
        }

        //SEARCHBYID
        public UsuarioDTO SearchIDBLL(int idUser)
        {
            return userDAL.SearchID(idUser);
        }

        //SEARCHBYNAME
        public UsuarioDTO SearchNameBLL(string nomeUser)
        {
            return userDAL.SearchName(nomeUser);
        }

        //SEARCHBYEMAIL
        public UsuarioDTO SearchEmailBLL(string emailUser)
        {
            return userDAL.SearchEmail(emailUser);
        }

        //LoadDDList
        public List<TipoUsuarioDTO> GetTypeUserBLL()
        {
            return userDAL.GetTypeUser();
        }

        //FILTERBYTYPEUSER
        public List<UsuarioDTO> FilterByTypeUserBLL(string userType)
        {
            return userDAL.FilterByTypeUser(userType);
        }
    }
}