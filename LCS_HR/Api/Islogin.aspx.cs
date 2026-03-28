using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Api_Islogin : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string username = Request.QueryString["username"];
            string password = Request.QueryString["password"];

            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                 Islogin(username, password);
            }
            else
            {
                Context.Response.StatusCode = 400; // Bad Request
                Context.Response.Write("Username or password is missing.");
                Context.Response.End();
            }
        }
    }

    public async Task Islogin(string username, string password)
    {
        try
        {
            DataTable dt = await getLogin(username, password);

            if (dt == null || dt.Rows.Count == 0)
            {
                Context.Response.StatusCode = 404;
                Context.Response.Write("No data found.");
                Context.Response.End();
                return;
            }

            string jsonResult = ConvertDataTableToJson(dt);

            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Context.Response.Write("Success");
            Context.Response.End();
        }
        catch (Exception)
        {
            //Context.Response.StatusCode = 500;
            //Context.Response.Write("Error: " + ex.Message);
            //Context.Response.End();
        }


        //DataTable dt = await geuser();

        //if (dt == null || dt.Rows.Count == 0)
        //{
        //    Context.Response.StatusCode = 404;
        //    return "No data found.";
        //}

        //string jsonResult = ConvertDataTableToJson(dt);
        //Context.Response.ContentType = "application/json";
        //return jsonResult;
    }

    public async Task<DataTable> getLogin(string uname, string pwd)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getLoginCredational(con, uname, pwd);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }

    private static DataTable getLoginCredational(MySqlConnection con, string uname, string pwd)
    {
        string password = LCS.Encrypt(pwd);
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
            SELECT userid,name,user_role,Loc_Code FROM lcs_users WHERE username = '" + uname + "' and password = '" + password + "'  and active='1'");
    }

    private string ConvertDataTableToJson(DataTable dt)
    {
        return JsonConvert.SerializeObject(dt, Formatting.Indented);
    }

}