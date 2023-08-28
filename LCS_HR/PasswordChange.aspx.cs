using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class PasswordChange : System.Web.UI.Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Password Change";
        //DataRow dr = LCS.checkrights("004", "001", "010");
        //if (dr != null)
        //{
        //    StateHelper.Insert = dr[0].ToString();
        //    StateHelper.Update = dr[1].ToString();
        //    StateHelper.Delete = dr[2].ToString();
        //}
        //else
        //{
        //    Response.Redirect("~/home.aspx", false);
        //    Context.ApplicationInstance.CompleteRequest();
        //}
    }
    #region Common Function

    protected void message(string msg, bool error)
    {
        string color = "";
        if (error)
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

        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {

                if (!IsPostBack)
                {
                    getdata();
                    ViewState["GridDataTable"] = null;
                    Session[page_id] = null;


                }
                else
                {
                }
            }
            catch (ArgumentException ex)
            {
                message(ex.Message, true);
            }
            catch (MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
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

    protected void getdata()
    {
        txtusername.Text = StateHelper.username;
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
                using (var con = DAL.GetConnection())
                {   
                    var password = LCS.Encrypt(txtoldpassword.Text.Trim());
                    var result = DAL.ExecuteScalar(con, CommandType.Text, "SELECT 1 FROM lcs_users lu WHERE lu.userID='" + StateHelper.userid + "' AND lu.password='" + password + "'");
                    if (result != null)
                    {
                        password = LCS.Encrypt(txtnewpassword.Text.Trim());
                        int i = DAL.ExecuteNonQuery(con, CommandType.Text, "UPDATE lcs_users lu set lu.password='" + password + "' WHERE lu.userID='" + StateHelper.userid + "'");
                        if (i == -1)
                        {
                            throw new ArgumentException("Error while deleting data in the database");
                        }
                        Session.Abandon();
                        message("Password Changed Successfully. Kindly login again.", false);

                    }
                    else
                    {
                        throw new ArgumentException("Username/Password not correct.");
                    }
                }
           





        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message(ex.Message, true);
        }

    }
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }


}
