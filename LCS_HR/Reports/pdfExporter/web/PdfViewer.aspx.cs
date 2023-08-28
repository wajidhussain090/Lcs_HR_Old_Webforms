using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

public partial class PdfViewer: Page
{


    protected void Page_Load(object sender,EventArgs e)
    {

        if(StateHelper.userid != null)
        {

            try
            {




            }
            catch
            {


            }
        }
        else
        {
            string script = "window.close();";
            ScriptManager.RegisterStartupScript(Page,Page.GetType(),"key",script,true);

        }



    }


}
