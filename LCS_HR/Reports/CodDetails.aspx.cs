using AjaxControlToolkit;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using Dapper;
using System.Configuration;

public partial class Reports_CodDetails : System.Web.UI.Page
{

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "COD Commission Details";
        DataRow dr = LCS.checkrights("004", "002", "020");// page_id = "004001028";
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    BindDropDowns();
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

    protected void btnUpload_Click(object sender, EventArgs e)
    {

        try
        {
            using (var con = DAL.GetConnection())
            {
                int _month = Convert.ToInt32( ddlMonth.SelectedValue);
                int _year = Convert.ToInt32( ddlYear.SelectedValue);
                int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
                int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
                int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());
                DateTime fromdate = new DateTime(_year, _month, startday).AddMonths(monthDiff);
                DateTime todate = new DateTime(_year, _month, endday);
                string hrCity = ddlCity.SelectedValue.ToString();
                string zone = ddlZone.SelectedValue.ToString();
                if (string.IsNullOrEmpty(zone))
                {
                    hrCity = StateHelper.usercities;
                }
                else if(string.IsNullOrEmpty(hrCity))
                {
                    hrCity = con.QueryFirstOrDefaultAsync<string>($@" SELECT GROUP_CONCAT( cc.`Code`) AS CityIds FROM hr_city  cc 
 INNER JOIN lcs_user_location u ON u.city_code = cc.Code
 WHERE u.userid = '{StateHelper.userid}' AND cc.`RZoneCode`= @zonecode  ; ", new { @zonecode = zone }, commandTimeout: int.MaxValue).Result;
                }


                string stations = con.QueryFirstOrDefaultAsync<string>($@"SELECT DISTINCT GROUP_CONCAT(`BStationId`) AS BStationId FROM lcs_hr.`hr_locationmapping` lm 
WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
WHERE l.BILLINGCITYID IN (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code IN ({hrCity})  )) AND BStationId IS NOT NULL; " , commandTimeout: int.MaxValue).Result;
                if (string.IsNullOrEmpty(stations))
                {
                    throw new ArgumentException("Station ID is not define for the selected city");
                }


              

                string query =  $@"SELECT DISTINCT c.`FullName` AS `AssignedToLeopardCity`, cod.`Cour_id` AS LeopardCode 

,(
rts.AC+
-- rts.IT+
rts.NR+
rts.RN+
rts.PN+
-- rts.DW+
-- rts.DR+
-- rts.DS+
rts.DV

) AS FW_AC

,cod.`CnCount` AS Eligible_DV

,(rts.DV - cod.`CnCount`) AS NotEligible_DV
,rts.DV AS DVTotal
,rts.AC
-- ,rts.IT
,rts.NR
,rts.RN
,rts.PN
-- ,rts.DW
-- ,rts.DR
-- ,rts.DS
-- ,IFNULL(rts.RT_Packet,0) AS ReturnedTotal

-- ,rts.DV/ ((rts.AC+rts.PN+rts.RN+rts.NR+rts.DV)) * 100 AS `SuccessRate%`
-- ,CASE WHEN c.Code = '001' OR c.Code = '002' OR c.Code = '003' OR c.Code = '080' THEN 85 ELSE 80 END AS `Target%`

,Cod.`Commission` AS Commission
-- ,cod.`CODBonus` AS KPIIncentive
-- ,cod.`CODDeduction` AS KPIDeduction
FROM hr_codcommission cod 
LEFT JOIN hr_city c ON c.`Code`=cod.`City`
LEFT JOIN cod_returnshipments rts ON rts.CourierID = cod.Cour_id AND rts.Arvl_Dest IN  ({stations}) AND rts.Month= {_month} AND rts.Year = { _year}
INNER JOIN lcs_setup.locations lt ON lt.cityid = c.Station_id AND lt.locationtypeid IN (4,5)
 WHERE cod.`year`={ _year} AND cod.`month`={_month} "; 

                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {
                    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                    {
                        query += $"AND cod.`City` = '{hrCity}'   ";
                    }
                    else
                    {
                        query += "AND (cod.`City` IN ( SELECT cc.`Code` FROM hr_city  cc WHERE cc.`RZoneCode`='" + ddlZone.SelectedValue.ToString() + "' )) ";
                    }
                }
                else
                {
                    query += " AND (cod.`City` IN ( " + StateHelper.usercities + " )) ";
                }




                query += " ORDER BY City,cod.Cour_id;";





                //string query1 = @"SELECT cod.`Cour_id`,c.`FullName` AS City ,cod.`CnCount`,Cod.`Commission`,cod.`CODBonus`,cod.`CODDeduction` FROM hr_codcommission cod 
                //                 INNER JOIN hr_city c ON c.`Code`=cod.`City`
                //                 WHERE cod.`year`=" + ddlYear.SelectedValue.ToString()+" AND cod.`month`="+ddlMonth.SelectedValue.ToString()+" ";
                //if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                //{
                //    if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                //    {
                //        query += "AND cod.`City` = '"+ddlCity.SelectedValue.ToString()+"' ";
                //    }
                //    else
                //    {
                //        query += "AND (cod.`City` IN ( SELECT cc.`Code` FROM hr_city  cc WHERE cc.`RZoneCode`='"+ddlZone.SelectedValue.ToString()+"' )) ";
                //    }
                //}
                //else
                //{
                //    query += " AND (cod.`City` IN ( "+StateHelper.usercities+" )) ";
                //}

                //query += " ORDER BY City,Cour_id;";

                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
               
                if (dt.Rows.Count>0)
                {
                    ExcelExport exExport = null;                 
                    float contentSize = 12f;
                    float headingSize = 14f;
                    string _mainSheetHeading = "Cod Commission Detail "+ddlMonth.SelectedItem.Text.ToString()+"-"+ddlYear.SelectedValue.ToString();
                    exExport = new ExcelExport(
                                                                   true,
                                                                   _mainSheetHeading,
                                                                   100,
                                                                   contentSize,
                                                                   headingSize,
                                                                   false,
                                                                   "",
                                                                   "",
                                                                   false
                                                                   );
                    exExport.MainSheetName = "CodCommissionDetail_"+ddlCity.SelectedItem;

                    exExport.ExportToHttpResponse(dt, Response, Context, "CodCommissionDetail_"+ ddlCity.SelectedItem);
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

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetZones(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _Zones = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            while (reader.Read())
            {
                _Zones.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _Zones.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", zoneCode["Zone"], StateHelper.userid));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }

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

    private void BindDropDowns()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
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
}