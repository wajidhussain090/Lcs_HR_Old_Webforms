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

public partial class Api_Designation : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getAlldesignation();
        }
    }

    public async Task getAlldesignation()
    {
        DataTable dt = await getDept();

        if (dt == null || dt.Rows.Count == 0)
        {
            Response.StatusCode = 404;
            Response.Write("No data found.");
            return;
        }

        string jsonResult = ConvertDataTableToJson(dt);
        Response.ContentType = "application/json";
        Response.Write(jsonResult);
    }

    public async Task<DataTable> getDept()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getDeptall(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }
    private string ConvertDataTableToJson(DataTable dt)
    {
        return JsonConvert.SerializeObject(dt, Formatting.Indented);
    }

    private static DataTable getDeptall(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT a.FullName AS Designation, a.ShortName FROM hr_jobs a");
    }
}