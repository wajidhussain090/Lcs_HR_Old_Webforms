using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.UI;
using System.IO;
using System.Web;



public partial class DbBackUp: Page
{


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Data Base Back Up";
        DataRow dr = LCS.checkrights("005", "001", "002"); page_id = "005001002";
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    protected void buttonscheck()
    {
        btnclosing.Enabled = false;

        if(StateHelper.Insert == "1")
        {
            btnclosing.Enabled = true;
        }
    }
    #region Common Function

    protected void message(string msg, bool error)
    {
        string color = "";
        if(error)
        {
            color = "error";
            pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Error! </strong>" + msg + "</div></div>";
        }
        else
        {
            color = "success";
            pnlmessage.InnerHtml = "<div class='" + color + "'><div class='message-box-wrap'><strong>Success! </strong>" + msg + "</div></div>";
        }
        pnlmessage.Visible = true;
    }


    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                buttonscheck();
            }
            catch(ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch(MySqlException)
            {
                message("Database Error", true);
            }
            catch
            {
                message("Unknown Error", true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnclosing_Click(object sender, EventArgs e)
    {

        try
        {
            if (!Directory.Exists(Server.MapPath(@"~/DbBackups")))
            {
                Directory.CreateDirectory(Server.MapPath(@"~/DbBackups"));
            }
            /* Taking dataBaseBackUp */
            LCS.TabkeDbBakUp(DAL.GetConnection());
            message("Process Completed Successfully.", false);

        }


        catch(ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch(MySqlException)
        {

            message("Database Error", true);

        }
        catch(Exception)
        {
            message("Unknown Error", true);

        }

    }



}
