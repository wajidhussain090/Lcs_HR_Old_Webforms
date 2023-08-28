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


public partial class Reports_BasicSalaryComparison : System.Web.UI.Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Basic Salary Comparison Report";
        DataRow dr = LCS.checkrights("004", "002", "014"); page_id = "004002014";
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

                    BindParentDept();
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

    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";

            using (var con = DAL.GetConnection())
            {

                string sqlQuery = @"
SELECT *, (DeptStrenth1 - DeptStrenth2) AS HeadCountDiff,(BasicSalry1-BasicSalry2) AS DiffOfBasicSalary  FROM (

SELECT c.`FullName` AS City, d.`FullName` AS Dept 
,(SELECT COUNT(Emp_no) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND Dept = d.`SDID`) AS DeptStrenth2
,IFNULL((SELECT IncrementAmt FROM  getIncrementDataLastTwoMonths WHERE incMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND incYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND DeptCode = d.`SDID`),0) AS Increment2
,IFNULL((SELECT SUM(`currentsalary`) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 2 MONTH)) AND Dept = d.`SDID`),0) AS BasicSalry2
,(SELECT COUNT(Emp_no) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND Dept = d.`SDID`) AS DeptStrenth1
,IFNULL((SELECT IncrementAmt FROM  getIncrementDataLastTwoMonths WHERE incMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND incYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND DeptCode = d.`SDID`),0) AS Increment1
,IFNULL((SELECT SUM(`currentsalary`) FROM getsalaryDataLastTwoMonths WHERE SalaryMonth = MONTH(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND SalaryYear = YEAR(DATE_SUB(DATE(NOW()),INTERVAL 1 MONTH)) AND Dept = d.`SDID`),0) AS BasicSalry1

FROM hr_subdepartment d
INNER JOIN `hr_employeedepartmentdetails` pdept ON pdept.DeptCode=d.`SDID` AND pdept.`ToDate` IS NULL
INNER JOIN hr_employeepersonaldetail p ON p.`EMP_NO`=pdept.`Emp_No`
INNER JOIN `hr_city` c ON c.`Code` = p.`P_CITY_CODE` ";




                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) )
                {

                    sqlQuery += " WHERE c.`Code`  = '" + ddlCity.SelectedValue + "' ";
                }

                if(!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue!="0")
                {
                    sqlQuery += " AND d.`ParentID`=" + ddlPDept.SelectedValue + " ";
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue) && ddlDepartments.SelectedValue!="0")
                {
                    sqlQuery += " AND d.`SDID`='" + ddlDepartments.SelectedValue + "'";
                }

             
                sqlQuery += " GROUP BY  d.`SDID`) AS xb  ;";

                DataTable resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
                if (resultSet!=null && resultSet.Rows.Count>0)
                {

                string previousMonth = DateTime.Now.AddMonths(-1).ToString("MMM");
                string twoMonthAgo = DateTime.Now.AddMonths(-2).ToString("MMM");

                resultSet.Columns["DeptStrenth1"].ColumnName = "DeptStrength" + previousMonth;
                resultSet.Columns["Increment1"].ColumnName = "Increment" + previousMonth;
                resultSet.Columns["BasicSalry1"].ColumnName = "BasicSalary" + previousMonth;

                resultSet.Columns["DeptStrenth2"].ColumnName = "DeptStrength" + twoMonthAgo;
                resultSet.Columns["Increment2"].ColumnName = "Increment" + twoMonthAgo;
                resultSet.Columns["BasicSalry2"].ColumnName = "BasicSalary" + twoMonthAgo;
                
                if (ddlExport.SelectedValue != "1")
                {

                    ReportsClass rptClass = new ReportsClass(
                            resultSet,
                            @"Rpts\Basic_Salary_Comparission.rpt",
                            "Basic_Salary_Comparission Report",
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
                    string _mainSheetHeading = "Basic_Salary_Comparision Report";

                    if (string.IsNullOrEmpty(ddlCity.SelectedValue))//All Cities
                    {


                        exExport = new ExcelExport(
                                                        true,
                                                        _mainSheetHeading,
                                                        100,
                                                        contentSize,
                                                        headingSize,
                                                        true,
                                                        "City",
                                                        "City :",
                                                        false
                                                        );
                        exExport.MainSheetName = "Basic_Salary_Comparison Report";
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
                                                            "Dept",
                                                            "Department:",
                                                            false
                                                            );
                            exExport.MainSheetName = "Basic_Salary_Comparison Report";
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
                            exExport.MainSheetName = "Basic_Salary_Comparison Report";
                        }
                    }

                    exExport.ExportToHttpResponse(resultSet, Response, Context, "Basic_Salary_Comparison Report");

                }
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
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "All";
            row[0] = "0";
            ParentDeptList.Rows.InsertAt(row, 0);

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




    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}