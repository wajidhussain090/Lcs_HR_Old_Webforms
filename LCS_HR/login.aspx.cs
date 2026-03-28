using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Data;
using MySql.Data.MySqlClient;
using System.Web;

public partial class login : Page
{

    // public string username = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["userid"] == null)
            {
                if (!IsPostBack)
                {
                    if (Request.Cookies["name"] != null)
                    {
                        welcome.InnerHtml = "<ul><li class='link'>Welcome <strong style='color:#49505a;'>" + Request.Cookies["name"].Value + "</strong></li></ul>";
                    }
                    else
                    {
                        welcome.InnerHtml = "<ul><li class='link'>Welcome <strong style='color:#49505a;'>LCS HRM</strong></li></ul>";
                    }
                    if (Request.Cookies["user"] != null)
                    {
                        this.username.Value = Request.Cookies["user"].Value;
                    }
                    else
                    {
                        this.username.Value = "";
                    }
                    Response.AppendHeader("Cache-Control", "no-cache, no-store, must-revalidate"); // HTTP 1.1.
                    Response.AppendHeader("Pragma", "no-cache"); // HTTP 1.0.
                    Response.AppendHeader("Expires", "0"); // Proxies.
                    CityName();
                    var browser = browsercheck();

                    //if (browser != "Firefox")
                    //{
                    //    ScriptManager.RegisterClientScriptBlock(imglogin, this.GetType(), "asd", "alert('Use Firefox Browser for compatibility.');", true);
                    //}
                    //if (!string.IsNullOrEmpty(Request.QueryString["out"]))
                    //{
                    //    removefromapp(Request.QueryString["out"]);
                    //}


                }

            }
            else
            {
                if (Request.QueryString["action"] == "logout")
                {
                    HttpContext.Current.Application.Remove("usr_" + StateHelper.userid);
                    Session.Abandon();
                    Response.Redirect("~/login.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                if (!LCS.checkappsession(Session["userid"].ToString()))
                {
                    string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
                    Session.Abandon();
                    Response.Redirect(redirectPath, true);
                    Context.ApplicationInstance.CompleteRequest();

                }
                if (Request.QueryString["redirectUrl"] != null)
                {
                    if (LCS.CheckUrlExistence(Request.QueryString["redirectUrl"]))
                    {
                        if (Request.QueryString["redirectUrl"].Contains("login.aspx"))
                        {
                            Response.Redirect("~/home.aspx", false);
                        }
                        else
                        {
                            Response.Redirect(Request.QueryString["redirectUrl"], false);
                        }
                        Context.ApplicationInstance.CompleteRequest();
                    }
                    else
                    {
                        Response.Redirect("~/home.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }
                }
                else
                {
                    Response.Redirect("~/home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }

            }
        }
        catch (Exception ex)
        {

            ScriptManager.RegisterClientScriptBlock(imglogin, this.GetType(), "asd", ex.Message, true);
        }
    }
    public string companyName()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                var companyname = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT name,fiscalyear FROM lcs_company").Rows;
                StateHelper.Company = companyname[0][0] + " ( " + companyname[0][1] + " )";
                return companyname[0][0].ToString();
            }
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }
    public void CityName()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                var citiesList = LCS.GetCities(con, "001", "0", true);

                ddlcity.DataTextField = "FullName";
                ddlcity.DataValueField = "Code";
                ddlcity.DataSource = citiesList;
                ddlcity.DataBind();
            }
        }
        catch (Exception ex)
        {
            this.errmsg.InnerText = ex.Message;
        }
    }
    protected void btnLogin_Click1(object sender, EventArgs e)
    {
        try
        {
            chkdata();
        }
        catch (ArgumentException ex)
        {
            //  ScriptManager.RegisterClientScriptBlock(imglogin, this.GetType(), "asd", "alert('" + ex.Message + "')", true);

            this.errmsg.InnerText = ex.Message;

        }

        catch (Exception ex)
        {
            // ScriptManager.RegisterClientScriptBlock(imglogin, this.GetType(), "asd", "alert('Unknown Error.')", true);
            ErrorLogger.LogError(ex);
            this.errmsg.InnerText = "Unknown Error";

        }



    }
    public void chkdata()
    {
        // HttpContext.Current.Application["usr_001"] = "df7df89hhdf9";
        using (var con = DAL.GetConnection())
        {
            if (ddlcity.SelectedValue == "00")
            {
                throw new ArgumentException("Please Select City");
            }


            //string username = Request.Form["username"];

            //string password = LCS.Encrypt(Request.Form["password"]);

            string username = Request.Form["username"];

            //string password = LCS.Encrypt(Request.Form["password"]);



            //string encryptionKey = LCS.GenerateEncryptionKey();
            //string encryptionKey = "LCSPK92KHI02115";
            string ExistingPassword = (Request.Form["password"]);
            //string password = LCS.Encrypt(ExistingPassword, encryptionKey);
            string password = LCS.HashPassword(ExistingPassword);

            //bool isMatch = LCS.VerifyPassword(ExistingPassword, password);


            //   string decode = LCS.Encrypt("04/12/2015");
            MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@username",username),
                          new MySqlParameter("@password",password),
                          new MySqlParameter("@City",ddlcity.SelectedValue), 
                        };
            
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT userid,name,user_role,Loc_Code FROM lcs_users WHERE username = @username and password = @password  and Loc_Code=@city and active='1'", paramaters);

            if (dt.Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(Application["usr_" + dt.Rows[0][0].ToString()])))
                {
                    if (!Application["usr_" + dt.Rows[0][0].ToString()].Equals(Session.SessionID))
                    {
                        // throw new ArgumentException("Multiple Login not allowed");
                        Application.Remove("usr_" + dt.Rows[0][0].ToString());
                        Application["usr_" + dt.Rows[0][0].ToString()] = Session.SessionID;
                    }
                }
                else
                {
                    Application["usr_" + dt.Rows[0][0].ToString()] = Session.SessionID;
                }
                Session["userid"] = dt.Rows[0][0].ToString();
                //StateHelper.userid = dt.Rows[0][0].ToString();
                StateHelper.username = dt.Rows[0][1].ToString();
                StateHelper.user_role = dt.Rows[0][2].ToString();
                StateHelper.LocationID = dt.Rows[0][3].ToString();
                //mysql query *** select DATE_FORMAT(curdate(), '%e %b %Y') AS 'date_formatted';
                dt = DAL.ExecuteDataTable(con, CommandType.Text, "select curdate()");
                var srvdate = Convert.ToDateTime(dt.Rows[0][0]);
                StateHelper.workingdate = srvdate;
                StateHelper.EndDate = srvdate.AddYears(100);



                // *** Check close processes ****
                if (srvdate.Day == 11)
                { 
                    int i = LCS.CloseProcess(srvdate).Result;
                }




                HttpCookie ck_name = new HttpCookie("name", StateHelper.username);
                HttpCookie ck_user = new HttpCookie("user", username);
                ck_name.Expires = DateTime.Now.AddDays(7);
                ck_user.Expires = DateTime.Now.AddDays(7);
                Response.SetCookie(ck_name); Response.SetCookie(ck_user);

                dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT Description  FROM lcs_users_roles where RoleID='" + StateHelper.user_role + "'");

                StateHelper.roleDesc = dt.Rows[0][0].ToString();

                if (StateHelper.roleDesc == "Administrator")
                {
                    Response.Redirect("~/admin/home.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT * FROM lcs_user_location WHERE userid='" + StateHelper.userid + "'");
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            StateHelper.usercities = "'";
                            foreach (DataRow dr in dt.Rows)
                            {
                                StateHelper.usercities += dr[1].ToString() + "','";
                            }
                            StateHelper.usercities = StateHelper.usercities.Substring(0, StateHelper.usercities.Length - 2);

                        }
                        else
                        {
                            throw new ArgumentException("User does not belong to any city.");
                        }
                    }
                    else
                    {
                        throw new ArgumentException("User does not belong to any city.");
                    }
                    //if (Request.QueryString["redirectUrl"] != null)
                    //{
                    //    if (LCS.CheckUrlExistence(Request.QueryString["redirectUrl"]))
                    //    {
                    //        if (Request.QueryString["redirectUrl"].Contains("login.aspx"))
                    //        {
                    //            Response.Redirect("~/home.aspx", false);
                    //        }
                    //        else
                    //        {
                    //            Response.Redirect(Request.QueryString["redirectUrl"], false);
                    //        }
                    //        Context.ApplicationInstance.CompleteRequest();
                    //    }
                    //    else
                    //    {
                    //        Response.Redirect("~/home.aspx", false);
                    //        Context.ApplicationInstance.CompleteRequest();
                    //    }
                    //}
                    if (Request.QueryString["redirectUrl"] != null)
                    {
                        if (LCS.CheckUrlExistence(Request.QueryString["redirectUrl"]))
                        {
                            if (Request.QueryString["redirectUrl"].Contains("login.aspx"))
                            {
                                // Add Code for Expire Password

                                if (DateTime.Now.Date >= Convert.ToDateTime("3/4/2025").AddDays(1).Date)
                                {
                                    var IsUpdatedInLastThirtyDays = LCS.IsUpdatedPasswordThisMonth(int.Parse(StateHelper.userid));

                                    // if password updated date is over a month
                                    // User have to change the password
                                    if (!IsUpdatedInLastThirtyDays)
                                    {
                                        Response.Redirect("~/ChangePasswordOnExpire.aspx", false);
                                    }
                                    else
                                    {
                                        Response.Redirect("~/home.aspx", false);
                                    }
                                }
                                // Response.Redirect("~/home.aspx", false);

                            }
                            else
                            {
                                Response.Redirect(Request.QueryString["redirectUrl"], false);
                            }
                            Context.ApplicationInstance.CompleteRequest();
                        }
                        else
                        {
                            Response.Redirect("~/home.aspx", false);
                            Context.ApplicationInstance.CompleteRequest();
                        }
                    }
                    else
                    {
                        Response.Redirect("~/home.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }

                }


            }
            else
            {


                throw new ArgumentException("Invalid Username/ Password");
                //ScriptManager.RegisterClientScriptBlock(imglogin, this.GetType(), "asd", "alert('User Does Not Exists or Invalid Password ')", true);
            }
        }
    }
    private string browsercheck()
    {
        System.Web.HttpBrowserCapabilities browser = Request.Browser;
        string s = browser.Browser;
        //string s = "Browser Capabilities\n"
        //    + "Type = " + browser.Type + "\n"
        //    + "Name = " + browser.Browser + "\n"
        //    + "Version = " + browser.Version + "\n"
        //    + "Major Version = " + browser.MajorVersion + "\n"
        //    + "Minor Version = " + browser.MinorVersion + "\n"
        //    + "Platform = " + browser.Platform + "\n"
        //    + "Is Beta = " + browser.Beta + "\n"
        //    + "Is Crawler = " + browser.Crawler + "\n"
        //    + "Is AOL = " + browser.AOL + "\n"
        //    + "Is Win16 = " + browser.Win16 + "\n"
        //    + "Is Win32 = " + browser.Win32 + "\n"
        //    + "Supports Frames = " + browser.Frames + "\n"
        //    + "Supports Tables = " + browser.Tables + "\n"
        //    + "Supports Cookies = " + browser.Cookies + "\n"
        //    + "Supports VBScript = " + browser.VBScript + "\n"
        //    + "Supports JavaScript = " +
        //        browser.EcmaScriptVersion.ToString() + "\n"
        //    + "Supports Java Applets = " + browser.JavaApplets + "\n"
        //    + "Supports ActiveX Controls = " + browser.ActiveXControls
        //          + "\n"
        //    + "Supports JavaScript Version = " +
        //        browser["JavaScriptVersion"] + "\n";

        return s;
    }
    protected void removefromapp(string username)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT lu.userID FROM lcs_users lu WHERE username = '" + username + "'");
            if (dt != null && dt.Rows.Count > 0)
            {
                var userid = dt.Rows[0][0].ToString();
                HttpContext.Current.Application.Remove("usr_" + userid);
                // Session.Abandon();
                Response.Redirect("~/login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();

            }
        }
    }

}