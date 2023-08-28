using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data;
using MySql.Data.MySqlClient;

public partial class adminMasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            welcome.InnerHtml = "Welcome <strong style='color:#ffc904;'>" + StateHelper.username + "!</strong>";
            //getmenus();
            wrap.InnerHtml = "<h5>" + StateHelper.workingdate.ToString("dd-MMM-yyyy") + "</h5>";
        }
        else
        {
            Response.Redirect("../login.aspx", false); Context.ApplicationInstance.CompleteRequest();
        }
    }

   
}
