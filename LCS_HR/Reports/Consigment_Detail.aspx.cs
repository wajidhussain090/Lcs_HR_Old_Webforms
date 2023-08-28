using AjaxControlToolkit;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_Consigment_Detail : System.Web.UI.Page
{


    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["CommissionStartDiff"].ToString());

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Consigment_Detail";
        DataRow dr = LCS.checkrights("004", "002", "018");
       // page_id = "004002018";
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


    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        //  BindCityCombo();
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

    protected void txtRouteCode_TextChanged(object sender, EventArgs e)
    {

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
                       where   ul.`userid` = '{0}' ;",  StateHelper.userid));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }


    int _month;
    int _year;
    protected void btnUpload_Click(object sender, EventArgs e)
    {
        _year = int.Parse(ddlYear.SelectedValue);
        _month = int.Parse(ddlMonth.SelectedValue);

      var  tmpstartdt = new DateTime(_year, _month, startday).AddMonths(monthDiff);
      var  tmpenddt = new DateTime(_year, _month, endday);

     
            try
            {
            using (var con = DAL.GetConnection())
            {
                string query = $@"
                            SELECT 
                            DISTINCT 
                            a.CN_Number,
                            a.Arivl_Dest,
                            l.LocationName,
                            a.Cour_id AS Delivery_Leopard_Id,
                          -- r.Emp_No AS Leopard_Employee_No,
                          -- e.NAME AS Leopard_Name,
                          -- e.APPOINT_DATE,
                          -- e.LEFT_DATE,
                            a.Cour_date AS Assign_Date,
                            CONCAT (a.Delivery_date , ' ' , a.Delivery_time) Delivery_date,
                            a.Peices,
                            a.Weight,
                            a.Reason,
                            a.Receiver_Name,
                            a.BH_Remarks,
                            a.CN_Type,
                            a.CN_STATUS,
                            a.Cr_Amount,
                            a.Cr_Entry_Date,
                            a.Cr_Depositslip,
                            a.Cr_Mode,
                            a.DateDif Deposit_Aging,
                            IF(a.IsPrepaid=1,'Yes','No') IsPrepaid,
                            a.ComAmnt AS Incentive_Amount

                            FROM lcs_hr.hr_cod_consignments a
                            LEFT JOIN lcs_hr.hr_locationmapping lm ON a.Arivl_Dest = lm.BStationId
                            LEFT JOIN lcs_setup.locations l ON lm.GlLocationId = l.LocationID
                          --  LEFT JOIN lcs_hr.hr_employeeroutecode r ON r.RouteCode = a.Cour_id AND lm.GlLocationId = r.LocationId AND r.ToDate IS NULL
                          --  LEFT JOIN lcs_hr.hr_employeepersonaldetail e ON r.Emp_No = e.EMP_NO
                            WHERE 1=1
                            AND a.Cyear={ddlYear.SelectedValue}
                            AND a.CMonth={ddlMonth.SelectedValue}
                            -- and a.Arivl_Dest=475
                            AND a.Arivl_Dest IN (SELECT DISTINCT `BStationId` FROM lcs_hr.`hr_locationmapping` lm 
                            WHERE lm.GlLocationId IN(SELECT l.LocationID FROM lcs_setup.locations l
                            WHERE l.BILLINGCITYID = (SELECT c.station_id FROM lcs_hr.hr_city c WHERE c.Code =  '{ddlCity.SelectedValue}')) AND BStationId IS NOT NULL)
                            ORDER BY 
                            a.Arivl_Dest, a.Cour_id ;
                             ";

                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);

                ExcelExport exExport = null;
                // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
                float contentSize = 12f;
                float headingSize = 14f;
                string _mainSheetHeading = "Consignment Detail Report";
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
                exExport.MainSheetName = "ConsignmentDetailReport";

                exExport.ExportToHttpResponse(dt, Response, Context, "ConsignmentDetailReport");

            }


        }
            catch (Exception ex)
            {
            message(ex.Message, true);

            }
    }
}     
 