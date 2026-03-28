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

public partial class Api_getAllCity : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            getAllCity();
        }
    }
    public async Task getAllCity()
    {
        try
        {
            DataTable dt = await getCity();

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
            Context.Response.Write(jsonResult);
            Context.Response.End();
        }
        catch (Exception ex)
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

    public async Task<DataTable> getCity()
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = getCityName(con);
                return dt;
            }
        }
        catch (Exception ex)
        {
            // Log the exception
            throw;
        }
    }

    private static DataTable getCityName(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"
            SELECT a.Code AS CityId, a.FullName AS CityName,a.ShortName, a.RZoneCode AS ZoneId ,l.LocationID , l.LocationName    FROM lcs_hr.hr_city a
            INNER JOIN lcs_setup.locations l
            ON a.BranchLocation = l.LocationID;");
    }
    private string ConvertDataTableToJson(DataTable dt)
    {
        return JsonConvert.SerializeObject(dt, Formatting.Indented);
    }

}