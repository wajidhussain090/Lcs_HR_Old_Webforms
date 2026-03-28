using AjaxControlToolkit;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_CommissionUnlock : System.Web.UI.Page
{


    string locationID = string.Empty;
    string stationid = string.Empty;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Un-Lock Commission";
        DataRow dr = LCS.checkrights("004", "002", "011"); page_id = "004002011";
        if (dr != null)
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
    //protected void buttonscheck()
    //{
    //    btnUpload.Enabled = false;
    //    //btnupdate.Enabled = false;
    //    //btndelete.Enabled = false;
    //    if (ModeUpdate.Value == "0")
    //    {
    //        btnUpload.Enabled = true;
    //    }
    //    //else
    //    //{
    //    //    btnupdate.Enabled = true;
    //    //    btndelete.Enabled = true;
    //    //}
    //}

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();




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
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        getZone();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            using (var con = DAL.GetConnection())
            {
                switch (Convert.ToInt32(ddlCommissionType.SelectedValue))
                {
                    case 0:
                        DeleteCommissionProcess(con);
                        message("Commission Process Un-Lock Successfully!", false);
                        break;
                    case 1:
                        DeleteOleCommissionProcess(con);
                        message("Commission Process Un-Lock Successfully!", false);
                        break;
                    case 2:
                        DeleteReturnCODommissionProcess(con);
                        message("Commission Process Un-Lock Successfully!", false);
                        break;
                }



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
    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        }
    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    private void DeleteCommissionProcess(MySqlConnection con)
    {

        string query = @"delete from hr_commissionprocess where month=@month and year=@year and citycode=@citycode";


        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", Convert.ToInt32(ddlMonth.SelectedValue)), new MySqlParameter("@year", Convert.ToInt32(ddlYear.SelectedValue)), new MySqlParameter("@citycode", ddlCity.SelectedValue.ToString()));

    }
    private void DeleteCODCommissionProcess(MySqlConnection con)
    {
        string query = @"delete from hr_codcommission where month=@month and year=@year and city=@citycode";


        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", Convert.ToInt32(ddlMonth.SelectedValue)), new MySqlParameter("@year", Convert.ToInt32(ddlYear.SelectedValue)), new MySqlParameter("@citycode", ddlCity.SelectedItem.Text.ToString()));

    }
    private void DeleteOleCommissionProcess(MySqlConnection con)
    {

        stationid = StationIDS();
        locationID = LocationIDS();
        string query = "DELETE FROM `hr_olecommission` WHERE ComYear = @year AND ComMonth = @month AND FIND_IN_SET( `StationId`,@station);";
        query += "DELETE FROM `hr_olecommissionprocess` WHERE YEAR = @year AND MONTH = @month AND FIND_IN_SET( `GlLocationId`,@LocIDs);";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", Convert.ToInt32(ddlMonth.SelectedValue)), new MySqlParameter("@year", Convert.ToInt32(ddlYear.SelectedValue)), new MySqlParameter("@station", stationid), new MySqlParameter("@LocIDs", locationID));

    }
    private void DeleteReturnCODommissionProcess(MySqlConnection con)
    {

        stationid = StationIDS();
        locationID = LocationIDS();
        string query = "DELETE FROM `hr_codreturncommission` WHERE ComYear = @year AND ComMonth = @month AND FIND_IN_SET( `StationId`,@station);";
        query += "DELETE FROM `hr_codreturncommissionprocess` WHERE YEAR = @year AND MONTH = @month AND FIND_IN_SET( `GlLocationId`,@LocIDs);";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", Convert.ToInt32(ddlMonth.SelectedValue)), new MySqlParameter("@year", Convert.ToInt32(ddlYear.SelectedValue)), new MySqlParameter("@station", stationid), new MySqlParameter("@LocIDs", locationID));

    }
    private string StationIDS()
    {
        string SID = string.Empty;
        using (var con = DAL.GetConnection())
        {

            var rs = con.QueryAsync<string>(@"SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
                WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code = @citycode)) AND BStationId IS NOT NULL; ", new { @citycode = ddlCity.SelectedValue.ToString() }, commandTimeout: int.MaxValue).Result;

            foreach (var item in rs.ToList())
            {
                SID += item.ToString() + ",";
            }

        }


        return SID;
    }
    private string LocationIDS()
    {
        string LOC = string.Empty;
        using (var con = DAL.GetConnection())
        {

            var loc = con.QueryAsync<string>(@"SELECT DISTINCT `GlLocationId` FROM lcs_hr.`hr_locationmapping`  WHERE
                    FIND_IN_SET( `BStationId`,@citycode); ", new { @citycode = stationid }, commandTimeout: int.MaxValue).Result;

            foreach (var item in loc.ToList())
            {
                LOC += item.ToString() + ",";
            }

        }


        return LOC;
    }


    protected void getZone()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            ddlZone.DataTextField = "FullName";
            ddlZone.DataValueField = "CODE";
            ddlZone.DataSource = dt;
            ddlZone.DataBind();
        }
    }

    protected void getCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            ddlCity.DataTextField = "FullName";
            ddlCity.DataValueField = "Code";
            ddlCity.DataSource = dt;
            ddlCity.DataBind();
        }
    }


    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }
}