using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using System.Globalization;


public partial class Deduction : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Deduction Report";
        DataRow dr = LCS.checkrights("004", "001", "027"); page_id = "004001014";
        if(dr != null)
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


    protected void message(string msg,bool error)
    {
        string color = "";
        if(error)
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
    protected void buttonscheck()
    {
        btnUpload.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if(ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {

                    GetData();
                    buttonscheck();
                }

            }
            catch(ArgumentException ex)
            {

                message(ex.Message, true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch(Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error", true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }


    private void GetData()
    {
        BindExtraTypeDDL();
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindBussinessUnitCombo();
    }
    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "All";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlDivision.DataTextField = "Name";
                ddlDivision.DataValueField = "BUID";
                ddlDivision.DataSource = bussinessUnit;
                ddlDivision.DataBind();
            }
        }
    }

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlDivision.SelectedValue.Trim()), true);


            ddlPDet.DataTextField = "PDName";
            ddlPDet.DataValueField = "PDID";
            ddlPDet.DataSource = ParentDeptList;
            ddlPDet.DataBind();


        }
    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPDet.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }
    protected void BindExtraTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT PTID,`PenaltyType` FROM `hr_penaltytype` WHERE `IsDeleted` =0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {
                DataRow toInsert = dt.NewRow();
                toInsert[0] = 0;
                toInsert[1] = "All";
                dt.Rows.InsertAt(toInsert, 0);

                if (dt.Rows.Count > 0)
                {
                    ddlFineType.DataSource = dt;

                    ddlFineType.DataTextField = "PenaltyType";
                    ddlFineType.DataValueField = "PTID";
                    ddlFineType.DataBind();
                }

            }


        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";

            using(var con = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT 
fine.ID as TR_ID
,rz.FullName AS Zone
,City.FullName AS CityName

,fine.code AS EmpNo
,emp.NAME AS Employee
,j.FullName AS Designation
,bu.Name AS Division
,pd.PDName AS Depart
,sd.FullName AS Sub_DeptName
,pt.PenaltyType AS Type
,DATE_FORMAT(FineDate,'%Y-%m-%d') AS FineDate
,Amount
,fine.Remarks
FROM hr_penalty_fine fine 
INNER JOIN hr_employeepersonaldetail emp ON fine.code = emp.emp_no
INNER JOIN hr_employeejobdetails jd ON emp.emp_no = jd.emp_no AND jd.EffectiveTo IS NULL
INNER JOIN hr_jobs j ON jd.JobCode = j.Code
INNER JOIN hr_city City ON fine.city_id = City.Code 
INNER JOIN hr_penaltytype pt ON pt.PTID = fine.Type
INNER JOIN hr_regionalzones rz ON rz.Code = City.RZoneCode
INNER JOIN hr_employeedepartmentdetails deptDet  ON deptDet.emp_no = emp.emp_no AND deptDet.ToDate IS NULL
INNER JOIN hr_subdepartment sd ON deptDet.DeptCode = sd.SDID
INNER JOIN hr_parentdepartment pd ON pd.PDID = sd.ParentID
LEFT JOIN hr_employeedivisiondetails dd ON emp.emp_no = dd.emp_no AND dd.ToDate IS NULL
LEFT JOIN lcs_setup.businessunit bu ON bu.BUID = pd.BUID
WHERE YEAR(FineDate) = " + ddlYear.SelectedValue + " AND MONTH(FineDate)= " + ddlMonth.SelectedValue + " ";

                if (ddlFineType.SelectedValue!= "0")
                {
                    sqlQuery += " AND fine.`Type`  = '" + ddlFineType.SelectedValue + "' ";
                }

                if(!string.IsNullOrEmpty(ddlDivision.SelectedValue)  && ddlDivision.SelectedValue!="0")
                {
                    sqlQuery += " AND pd.BUID="+ddlDivision.SelectedValue+" ";
                }
                if(!string.IsNullOrEmpty(ddlPDet.SelectedValue) && ddlPDet.SelectedValue!="0")
                {
                    sqlQuery += " AND pd.`PDID`="+ddlPDet.SelectedValue+" ";
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue!="0")
                {
                    sqlQuery += " AND sd.`SDID` ='" + ddlDepartments.SelectedValue + "'";
                }
                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    sqlQuery += " AND rz.`Code`  = '" + ddlZone.SelectedValue + "' ";
                }
                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "0")
                {
                    sqlQuery += " AND fine.`city_id` = '" + ddlCity.SelectedValue + "' ";
                }
                else
                {
                    sqlQuery += "  AND fine.city_id in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }
                sqlQuery += "  ORDER BY FineDate,fine.code DESC";


              

                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

                if (ddlExport.SelectedValue != "1")
                {
                   
                    ReportsClass rptClass = new ReportsClass(
                            resultSet,
                            @"Rpts\Deduction.rpt",
                            "Deduction Report",
                            "Leopards Courier Service Pvt. Ltd",
                            (Export)0,
                            Response
                            );


                    if (Request[ddlCity.UniqueID] == "00")
                    {
                        criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
                    }
                    else
                    {
                        criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    }

                    if (Request[ddlDepartments.UniqueID] == "0")
                    {
                        criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

                    }
                    else
                    {
                        criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    }


                    rptClass.Criteria = criteria;
                    rptClass.PrintReport(); 
                }
                else
                {
                    //Exporting to excel format
                    //  LCS.ExportToExcel(resultSet, Response, "List_Of_Employees_Report", Context);
                    ExcelExport exExport = null;
                    // LCS.ExportToExcel(resultSet,Response,"List_Of_Employees_Report",Context,"deptName","");
                    float contentSize = 12f;
                    float headingSize = 14f;
                    string _mainSheetHeading = "Employee Deduction";

                    if(string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
                    {
                        
                        
                        exExport = new ExcelExport(
                                                        true,
                                                        _mainSheetHeading,
                                                        100,
                                                        contentSize,
                                                        headingSize,
                                                        true,
                                                        "cityName",
                                                        "City :",
                                                        false
                                                        );
                        exExport.MainSheetName = "ListOfEmployeesDeduction";
                    }
                    else //Specific City
                    {
                        if(string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue!="0")// All Departs
                        {
                            exExport = new ExcelExport(
                                true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            true,
                                                            "Sub_DeptName",
                                                            "Department:",
                                                            false
                                                            );
                            exExport.MainSheetName = "ListOfEmployeesDeduction";
                        }
                        else
                        {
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
                            exExport.MainSheetName = "ListOfEmployeesDeduction";
                        }
                    }

                    exExport.ExportToHttpResponse(resultSet,Response,Context, "ListOfEmployeesDeduction");

                }


            }


        }
        catch(ArgumentException ex)
        {


            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }


    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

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
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT d.Code,d.FullName DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id = c.Code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID ORDER BY d.FullName ";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["DeptName"].ToString(), reader["Code"].ToString()));

            }
        }


        return _departmentsList.ToArray();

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


    protected void ddlPDet_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }

    protected void ddlDivision_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }
}