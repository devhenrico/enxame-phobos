using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EnxamePhobos.UI.user
{
    public partial class DefaultUser : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LiteralMessage.Text = $"Olá, {Session["User"].ToString()}!";

            //Response.AppendHeader("Refresh", String.Concat((Session.Timeout * 10), ";URL=../Login.aspx"));
        }
    }
}