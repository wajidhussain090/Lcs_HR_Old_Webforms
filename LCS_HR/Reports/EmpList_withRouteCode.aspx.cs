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
using System.Text;

public partial class EmpList_withRouteCode : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employees List With Route Code and Manager Data  Report";
        DataRow dr = LCS.checkrights("004", "001", "024"); page_id = "004001024";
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
    protected void buttonscheck()
    {
        btnUpload.Enabled = false;
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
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
        if (Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {

                    GetData();
                    buttonscheck();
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
        BindBussinessUnitCombo();
        // left blank on purpose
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
                ddlDivison.DataTextField = "Name";
                ddlDivison.DataValueField = "BUID";
                ddlDivison.DataSource = bussinessUnit;
                ddlDivison.DataBind();
            }
        }
    }

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlDivison.SelectedValue.Trim()), true);


            ddlPDept.DataTextField = "PDName";
            ddlPDept.DataValueField = "PDID";
            ddlPDept.DataSource = ParentDeptList;
            ddlPDept.DataBind();


        }
    }


    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPDept.SelectedValue.Trim()), true);


            ddlDepartments.DataTextField = "FullName";
            ddlDepartments.DataValueField = "SDID";
            ddlDepartments.DataSource = SubDeptList;
            ddlDepartments.DataBind();


        }
    }


    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = string.Empty;

            using (var con = DAL.GetConnection())
            {
                MySqlParameter[] _parameters =
               {
                 new MySqlParameter("@citycode",ddlCity.SelectedValue) ,
                 new MySqlParameter("@deptcode",ddlDepartments.SelectedValue),
                  new MySqlParameter("@BuID",ddlDivison.SelectedValue),
                   new MySqlParameter("@PdeptID",ddlPDept.SelectedValue),
               };

                StringBuilder _sqlQuery = new StringBuilder();

                //                _sqlQuery.Append(@"SELECT z.FullName AS Zone,  City.FullName AS CityName, emp.Emp_No, emp.NAME AS Emp_Name, 
                //        emp.F_NAME,
                //    emp.NIC_NO,
                //    bu.BUID AS Div_Id,
                //    bu.Name AS Division,
                //    pd.PDID AS Pd_Id,
                //    pd.PDName AS Depart,
                //    d.SDID AS Sub_Dept_ID,
                //    d.FullName AS Sub_Dept,
                //    j.code AS Des_Id,
                //    j.FullName AS Desig,
                //    emp.CELL_CONTACT_1, 

                //    bnk.BankName,
                //    bnk.BankLocation,
                //    bnk.BranchCode AS BankBranchCode,
                //    bnk.AccountNo AS BankAccountNo,
                //    bnk.Comments AS BankComment,

                //    mgr.EMP_NO AS Manager_Emp_No,
                //    mgr.NAME AS Manager_Name,
                //    mgr.CELL_CONTACT_1 AS Manager_ContactNumber,
                //    mgr.EMAIL_ADD AS Manager_Email,

                //    IFNULL(GetRoutCode(emp.emp_no), '') AS RouteCode,


                //IF(eli.IsEligible = 1, 'Yes', 'No') AS IsEligibleOLE,
                //IF(eli.IsEligible = 1 AND po.Type = 'OLE Dispatch_Proper', 'Yes', 'No') AS OLE_Dispatch_Proper,
                //IF(eli.IsEligible = 1 AND po.Type = 'OLE Dispatch Transit', 'Yes', 'No') AS OLE_Dispatch_Transit,
                //IF(eli.IsEligible = 1 AND po.Type = 'OLE Arrival/Delivery OPS', 'Yes', 'No') AS OLE_Arrival_Delivery_OPS


                //FROM hr_employeepersonaldetail emp


                //INNER JOIN hr_employeedepartmentdetails ed ON ed.Emp_No = emp.EMP_NO AND ed.ToDate IS NULL
                //INNER JOIN hr_subdepartment d ON d.SDID = ed.DeptCode
                //INNER JOIN hr_parentdepartment pd ON pd.PDID = d.ParentID
                //INNER JOIN lcs_setup.businessunit bu ON bu.BUID = pd.BUID


                //INNER JOIN hr_city City ON emp.P_CITY_CODE = City.Code
                //INNER JOIN hr_regionalzones z ON z.Code = City.RZoneCode
                //INNER JOIN hr_employeejobdetails ej ON ej.Emp_No = emp.EMP_NO AND ej.EffectiveTo IS NULL
                //INNER JOIN hr_jobs j ON j.Code = ej.JobCode


                //LEFT JOIN hr_employeebankdetails bnk ON bnk.Emp_No = emp.EMP_NO AND bnk.ToDate IS NULL


                //LEFT JOIN hr_empcommissioneligibility eli ON emp.EMP_NO = eli.EMP_NO
                //LEFT JOIN hr_commissionpolicy po ON po.RateID = eli.CommissionId


                //LEFT JOIN definehierarchy def ON emp.EMP_NO = def.Emp_No
                //LEFT JOIN hr_employeepersonaldetail mgr ON mgr.EMP_NO = def.ReportToEmpNo


                //WHERE emp.LEFT_DATE IS NULL 

                //  ");
                _sqlQuery.Append(@"SELECT 
    z.FullName AS Zone,
    City.FullName AS CityName,
    emp.Emp_No,
    emp.NAME AS Emp_Name,
    emp.F_NAME AS F_NAME,
    -- emp.NIC_NO AS NIC_NO,
    bu.BUID AS Div_Id,
    bu.Name AS Division,
    pd.PDID AS Pd_Id,
    pd.PDName AS Depart,
    d.SDID AS Sub_Dept_ID,
    d.FullName AS Sub_Dept,
    j.code AS Des_Id,
    j.FullName AS Desig,
    emp.CELL_CONTACT_1 AS CELL_CONTACT_1, 
  emp.NIC_NO AS NIC_NO,
    bnk.BankName AS BankName,
    bnk.BankLocation AS BankLocation,
    bnk.BranchCode AS BankBranchCode,
    bnk.AccountNo AS BankAccountNo,
    bnk.Comments AS BankComment,
    mgr.EMP_NO AS Manager_Emp_No,
    mgr.NAME AS Manager_Name,
    mgr.CELL_CONTACT_1 AS Manager_ContactNumber,
    mgr.EMAIL_ADD AS Manager_Email,




    -- Commissions
    MAX(CASE WHEN eli.IsEligible = 1 THEN 'Yes' ELSE 'No' END) AS IsEligibleOLE,
    MAX(CASE WHEN eli.IsEligible = 1 AND po.Type = 'OLE Dispatch_Proper' THEN 'Yes' ELSE 'No' END) AS OLE_Dispatch_Proper,
    MAX(CASE WHEN eli.IsEligible = 1 AND po.Type = 'OLE Dispatch Transit' THEN 'Yes' ELSE 'No' END) AS OLE_Dispatch_Transit,
    MAX(CASE WHEN eli.IsEligible = 1 AND po.Type = 'OLE Arrival/Delivery OPS' THEN 'Yes' ELSE 'No' END) AS OLE_Arrival_Delivery_OPS,
 IFNULL(GetRoutCode(emp.emp_no), '') AS RouteCode

FROM 
    hr_employeepersonaldetail emp

INNER JOIN 
    hr_employeedepartmentdetails ed ON ed.Emp_No = emp.EMP_NO AND ed.ToDate IS NULL
INNER JOIN 
    hr_subdepartment d ON d.SDID = ed.DeptCode
INNER JOIN 
    hr_parentdepartment pd ON pd.PDID = d.ParentID
INNER JOIN 
    lcs_setup.businessunit bu ON bu.BUID = pd.BUID
INNER JOIN 
    hr_city City ON emp.P_CITY_CODE = City.Code
INNER JOIN 
    hr_regionalzones z ON z.Code = City.RZoneCode
INNER JOIN 
    hr_employeejobdetails ej ON ej.Emp_No = emp.EMP_NO AND ej.EffectiveTo IS NULL
INNER JOIN 
    hr_jobs j ON j.Code = ej.JobCode

LEFT JOIN 
    hr_employeebankdetails bnk ON bnk.Emp_No = emp.EMP_NO AND bnk.ToDate IS NULL
LEFT JOIN 
    hr_empcommissioneligibility eli ON emp.EMP_NO = eli.EMP_NO
LEFT JOIN 
    hr_commissionpolicy po ON po.RateID = eli.CommissionId
LEFT JOIN 
    definehierarchy def ON emp.EMP_NO = def.Emp_No
LEFT JOIN 
    hr_employeepersonaldetail mgr ON mgr.EMP_NO = def.ReportToEmpNo

WHERE 
    emp.LEFT_DATE IS NULL");



                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    _sqlQuery.Append(" AND z.`Code`  = '" + ddlZone.SelectedValue + "' ");
                }


                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {

                    _sqlQuery.Append(" AND City.Code=@citycode");
                }
                else
                {
                    _sqlQuery.Append(string.Format(" AND emp.`P_CITY_CODE` IN ({0})", StateHelper.usercities));
                }

                if (!string.IsNullOrEmpty(ddlDivison.SelectedValue.ToString()) && ddlDivison.SelectedValue != "0")
                {
                    _sqlQuery.Append(" AND  pd.`BUID`=@BuID ");
                }
                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                {
                    _sqlQuery.Append(" AND pd.`PDID`=@PdeptID ");
                }
                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue != "0")
                {

                    _sqlQuery.Append(" AND d.`SDID`=@deptcode");
                }
                _sqlQuery.Append(@" GROUP BY  
                           emp.`Emp_No`;");


                // var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, _sqlQuery.ToString(), _parameters.ToArray());
                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, _sqlQuery.ToString(), _parameters.ToArray());

                if (ddlExport.SelectedValue != "1")
                {
                    //resultSet.Columns.Remove("RouteCode");
                    ReportsClass rptClass = new ReportsClass(
                            resultSet,
                            @"Rpts\empsList-WithRouteCode.rpt",
                            "List Of Employees Report",
                            "Leopards Courier Service Pvt. Ltd",
                            (Export)1,
                            Response
                            );


                    //if (Request[ddlCity.UniqueID] == "00")
                    //{
                    //    criteria += string.Format("City : {0}", "All Cities".ToDQuote()).ToNewLine();
                    //}
                    //else
                    //{
                    //    criteria += string.Format("City : {0}", ddlCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    //}

                    //if (Request[ddlDepartments.UniqueID] == "00")
                    //{
                    //    criteria += string.Format("Department : {0}", "All Departments".ToDQuote()).ToNewLine();

                    //}
                    //else
                    //{
                    //    criteria += string.Format("Department : {0}", ddlDepartments.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                    //}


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
                    string _mainSheetHeading = "List Of Employees";

                    if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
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
                        exExport.MainSheetName = "ListOfEmployees";
                    }
                    else //Specific City
                    {
                        if (string.IsNullOrEmpty(ddlDepartments.SelectedValue))// All Departs
                        {
                            exExport = new ExcelExport(
                                true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            true,
                                                            "Depart",
                                                            "Department:",
                                                            false
                                                            );
                            exExport.MainSheetName = "ListOfEmployees";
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
                            exExport.MainSheetName = "ListOfEmployees";
                        }
                    }

                    exExport.ExportToHttpResponse(resultSet, Response, Context, "ListOfEmployees");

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
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where `RZoneCode`  =  {0}", zoneCode["Zone"]));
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


    protected void ddlDivison_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();
    }

    protected void ddlDepartments_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}