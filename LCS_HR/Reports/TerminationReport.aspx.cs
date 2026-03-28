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

public partial class Reports_TerminationReport : System.Web.UI.Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Termination Report";
        DataRow dr = LCS.checkrights("004", "001", "033"); page_id = "004001033";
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
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where `RZoneCode`  =  {0}", zoneCode["Zone"]));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";

            using (var con = DAL.GetConnection())
            {
                    string query = @"SELECT z.FullName AS Zone,c.FullName AS City,p.EMP_NO,p.NAME,p.F_NAME,p.APPOINT_DATE,t.TerminationDate AS Termination_Date,
                            CONCAT(TIMESTAMPDIFF(YEAR, DATE(p.APPOINT_DATE), IFNULL(t.TerminationDate,CURDATE())),' ','Year') AS Job_Duration,
                            t.LeavingReason AS Leaving_Reasone,t.Comments AS Remarks,IF(t.Settlement='Y','Yes','No') AS Settlement ,
                            u.Name AS User_Name
                            FROM lcs_hr.hr_employeeterminationdetails t 
                            INNER JOIN lcs_hr.hr_employeepersonaldetail p ON p.EMP_NO=t.Emp_No
                            INNER JOIN lcs_hr.hr_city c ON c.Code=p.P_CITY_CODE
                            INNER JOIN lcs_hr.hr_regionalzones z ON z.Code=c.RZoneCode
                            LEFT JOIN lcs_hr.lcs_users u ON u.userID=t.CreatedBy
                            WHERE 1=1";
                    if( !string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                    {
                      query += $@" AND  z.Code='{ddlZone.SelectedValue}'";
                    }
                    if(!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                    {
                      query += $@" AND c.Code='{ddlCity.SelectedValue}'";
                    }
                    else
                    {
                    query += "  AND c.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                    }

                    query += " ORDER BY p.EMP_NO ASC;";
                    var  resultSet = DAL.ExecuteDataTable(con, CommandType.Text,query);
                    ExcelExport _excelExport = new ExcelExport();
                    _excelExport.DataSource = resultSet;
                    _excelExport.AddSummary = true;
                    _excelExport.HighlightNegatives = true;
                    _excelExport.IncludeHeader = true;
                    _excelExport.MainSheetHeaderText = "Employee Termination Report";
                    _excelExport.MainSheetName = "Employee Termination";
                    _excelExport.ExportToHttpResponse(resultSet, Response, Context);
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
}