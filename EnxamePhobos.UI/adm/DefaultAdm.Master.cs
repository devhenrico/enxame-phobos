using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.adm
{
    public partial class DefaultAdm : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LiteralMessage.Text = $"Olá, {Session["User"].ToString()}! Sua sessão foi iniciada às {DateTime.Now.ToString("t")}";

            //Response.AppendHeader("Refresh", String.Concat((Session.Timeout * 10), ";URL=../Login.aspx"));
        }
    }
}