using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
//using System.Windows.Media;

public partial class ChangePasswordOnExpire : System.Web.UI.Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Change Password (Password has been expired)";
        title.ForeColor = System.Drawing.Color.Red; // Set color to red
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
                //string encryptionKey = LCS.GenerateEncryptionKey();
                //System.Diagnostics.Debug.WriteLine($"Generated Encryption Key: {encryptionKey}");

                //string originalText = "Hello, Secure World!";
                //string encryptedText = LCS.Encrypt(originalText, encryptionKey);

                //System.Diagnostics.Debug.WriteLine($"Encrypted: {encryptedText}");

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

    //protected void btnSave_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        using (var con = DAL.GetConnection())
    //        {
    //            var password = LCS.Encrypt(txtoldpassword1.Text.Trim());
    //            var result = DAL.ExecuteScalar(con, CommandType.Text, "SELECT 1 FROM lcs_users lu WHERE lu.userID='" + StateHelper.userid + "' AND lu.password='" + password + "'");
    //            if (result != null)
    //            {
    //                password = LCS.Encrypt(txtnewpassword.Text.Trim());
    //                int i = DAL.ExecuteNonQuery(con, CommandType.Text, "UPDATE lcs_users lu set lu.password='" + password + "' WHERE lu.userID='" + StateHelper.userid + "'");
    //                if (i == -1)
    //                {
    //                    throw new ArgumentException("Error while deleting data in the database");
    //                }
    //                Session.Abandon();
    //                message("Password Changed Successfully. Kindly login again.", false);

    //            }
    //            else
    //            {
    //                throw new ArgumentException("Username/Password not correct.");
    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        ErrorLogger.LogError(ex);
    //        message(ex.Message, true);
    //    }

    //}


    //public async Task<ActionResult> SaveNewPasswordFromExpiry(ChangePasswordModel pass)
    protected void btnSave_Click(object sender, EventArgs e)
    {

        //var ExistingPassword = LCS.Encrypt(txtoldpassword1.Text.Trim());
        //var Newpassword = LCS.Encrypt(txtnewpassword1.Text.Trim());


        //string encryptionKey = LCS.GenerateEncryptionKey();
        string encryptionKey = "LCSPK92KHI02115";
        string ExistingPassword1 = txtoldpassword1.Text.Trim();
        string Newpassword1 = txtnewpassword1.Text.Trim();
        string CNewpassword1 = txtcnewpassword1.Text.Trim();
        //string ExistingPassword = LCS.Encrypt(ExistingPassword1, encryptionKey);
        //string Newpassword = LCS.Encrypt(Newpassword1, encryptionKey);

        string ExistingPassword = LCS.HashPassword(ExistingPassword1);
        string Newpassword = LCS.HashPassword(Newpassword1);


        // ✅ Show in Console
        //Response.Write($"<script>console.log('Generated Encryption Key: {encryptionKey}');</script>");
        //Response.Write($"<script>console.log('Encrypted: {ExistingPassword}');</script>");
        //Response.Write($"<script>console.log('Encrypted: {Newpassword}');</script>");


        var ExitisSamePassword = LCS.CheckCurrentPassword(int.Parse(StateHelper.userid), ExistingPassword);
        if (!ExitisSamePassword)
        {
            message("Current password is  incorrect. Please enter old password!", true);

            txtoldpassword1.Text = "";
            txtnewpassword1.Text = "";
            txtcnewpassword1.Text = "";

        }
        else
        {
            bool isSamePassword = LCS.CheckCurrentPassword(int.Parse(StateHelper.userid), Newpassword);

            if (isSamePassword)
            {
                message("New password cannot be the same as the current password. Please choose a different password!", true);

                txtoldpassword1.Text = "";
                txtnewpassword1.Text = "";
                txtcnewpassword1.Text = "";
            }
            else
            {
                bool isUpdated = LCS.SaveNewPassword(int.Parse(StateHelper.userid), Newpassword);

                if (isUpdated)
                {
                    Session.Abandon();
                    Response.Redirect("~/home.aspx", false);
                }
                else
                {
                    throw new ArgumentException("Error updating password.");
                    Response.Redirect("~/ChangePasswordOnExpire.aspx", false);
                }
            }
        }

    }


    //public async Task<ActionResult> CheckSamePasswordMethod(ChangePasswordModel pass)
    //{
    //    GenericResponse gr = new GenericResponse();

    //    gr = await _ILoginLog.CheckCurrentPassword(pass, Cryptography.Encrypt(pass.NewPassword));

    //    bool checkpass = (bool)(gr.GenericObject);

    //    if (checkpass)
    //    {
    //        pass.NewPassword = Cryptography.Encrypt(pass.NewPassword);


    //        return Json("Same Password", JsonRequestBehavior.AllowGet);
    //    }

    //    return Json("Greate current password is not same.", JsonRequestBehavior.AllowGet);

    //}


    //public async Task<ActionResult> SaveNewPasswordMethod(ChangePasswordModel pass)
    //{
    //    GenericResponse gr = new GenericResponse();

    //    if (pass.CurrentPassword != null)
    //    {
    //        gr = await _ILoginLog.CheckCurrentPassword(pass, Cryptography.Encrypt(pass.CurrentPassword));

    //        bool checkpass = (bool)(gr.GenericObject);

    //        if (checkpass)
    //        {
    //            pass.NewPassword = Cryptography.Encrypt(pass.NewPassword);

    //            gr = await _ILoginLog.SaveNewPassword(pass);
    //            return Json((string)gr.GenericObject, JsonRequestBehavior.AllowGet);
    //        }

    //        return Json("The current password you entered is incorrect. Please try again.", JsonRequestBehavior.AllowGet);
    //    }
    //    else
    //    {
    //        pass.NewPassword = Cryptography.Encrypt(pass.NewPassword);
    //        var rs = await _ILoginLog.SaveNewPassword(pass);
    //        return Json(rs, JsonRequestBehavior.AllowGet);
    //    }
    //}

    //public async Task<bool> CheckCurrentPassword(ChangePasswordModel ch, string pass)
    //{
    //    await _con.OpenAsync();
    //    var query = @"SELECT Password as UserPassword FROM lcs_User.User_users where UserId = @id";
    //    var rs = await _con.QueryAsync<ChangePasswordModel>(query, new { id = ch.UserId });
    //    var list = rs.ToList();
    //    if (rs.Count() <= 0)
    //    {
    //        return false;
    //    }
    //    await _con.CloseAsync();

    //    if (list[0].UserPassword == pass)
    //    {
    //        return true;
    //    }
    //    else
    //    {
    //        return false;
    //    }
    //}


    //public async Task<string> SaveNewPassword(ChangePasswordModel pass)
    //{
    //    await _con.OpenAsync();

    //    var query = @"update lcs_User.User_Users set Password = @pass, ExpiryDate = Now(), IsLogin = 0 where UserId = @id";
    //    var affectedrows = await _con.ExecuteAsync(query,
    //        new
    //        {
    //            pass = pass.NewPassword,
    //            id = pass.UserId
    //        });
    //    await _con.CloseAsync();
    //    if (affectedrows > 0)
    //    {
    //        return "Password updated !";
    //    }
    //    else
    //    {
    //        return "Error occured";
    //    }
    //}



    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }


}

