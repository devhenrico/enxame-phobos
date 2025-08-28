using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace EnxamePhobos.UI.utilities
{
    public class Clear
    {
        public static void ClearControl(Control ctrl)
        {
            foreach (Control c in ctrl.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Text = string.Empty;
                }
                else if (c is Label)
                {
                    ((Label)c).Text = string.Empty;
                }
                else if (c is DropDownList)
                {
                    ((DropDownList)c).SelectedIndex = -1;
                }
                else if (c is Image && c.ID != "imgUsuarioLogado")
                {
                    ((Image)c).ImageUrl = string.Empty;
                }

                if (c.HasControls())
                {
                    ClearControl(c);
                }
            }
        }

        public static void ClearMsg(Control ctrl)
        {
            foreach (Control c in ctrl.Controls)
            {
                if (c is Label)
                {
                    ((Label)c).Text = string.Empty;
                }
                else if (c.HasControls())
                {
                    ClearMsg(c);
                }
            }
        }
    }
}