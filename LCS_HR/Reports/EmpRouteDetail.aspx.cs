using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Globalization;
using System.Text;
using System.Web.Services;
using AjaxControlToolkit;




public partial class EmpRouteDetail: Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Route Detail Report";
        DataRow dr = LCS.checkrights("004", "001", "009"); page_id = "004001009";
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


    protected void message(string msg, bool error)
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
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if(StateHelper.Insert == "1")
        {
            btnUpload.Enabled = true;
        }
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
                else
                {

                    if(Request[txtFromDate.UniqueID] != null)
                    {
                        if(Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _fromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
                    }

                    if(Request[txtToDate.UniqueID] != null)
                    {
                        if(Request[txtToDate.UniqueID].Length > 0)
                        {
                            txtToDate.Text = Request[txtToDate.UniqueID];
                            _toDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                        }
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
        _fromDate.SelectedDate = StateHelper.workingdate;
        _toDate.SelectedDate = StateHelper.workingdate;
        cbRequestDate.Checked = false;
        txtFromDate.Enabled = false;
        txtToDate.Enabled = false;

        cbEmpID.Checked = false;
        txtEmployeeDescription.Enabled = false;



    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        try
        {

            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"
SELECT
  routeHdr.CityCode routeCityCode,
  city.FullName routeCityName,
  empRoute.Code empRouteCode,
  empRoute.FromDate empRouteFromDate,
  empRoute.ToDate empRouteToDate,
  routeHdr.RouteCode,
  routeHdr.Description routeDesc,
  routeDet.SNo,
  routeDet.AreaName,
  routeDet.PostalCode,
  routeDet.Description FromBlock,
  '' ToBlock,
  empDet.emp_no,
  GetEmpCode(empDet.emp_no) EmpCode,
  empDet.Name empName,
  empDet.PAYROLL_START_DATE empDOJ,
  SUBSTRING_INDEX(GetCurruntEmployeeDesignation(empDet.emp_no), '|', -1) empDesignation,
  SUBSTRING_INDEX(GetEmpCurruntDepartment(empDet.emp_no), '|', -1) empDepartment

FROM hr_employeeroutecode empRoute
  INNER JOIN hr_routecodes_hdr routeHdr
    ON empRoute.RouteCode = routeHdr.RouteCode AND empRoute.citycode = routeHdr.CityCode
  INNER JOIN hr_routecodes_dtl routeDet
    ON routeHdr.RouteCode = routeDet.RouteCode AND routeHdr.CityCode = routeDet.citycode
  INNER JOIN hr_city city
    ON routeHdr.CityCode = city.Code
  LEFT JOIN hr_employeepersonaldetail empDet
    ON empRoute.emp_no = empDet.emp_no INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE where lul.userid='" + StateHelper.userid + "' ");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            DataTable _fetchedData = null;
            using(var con = DAL.GetConnection())
            {
                if(cbEmpID.Checked)
                {
                    if(!string.IsNullOrEmpty(txtEmployeeCode.Text))
                    {
                        var isExists = LCS.CheckEmployeeExistence(txtEmployeeDescription.Text.Trim(), txtEmployeeCode.Text.Trim());
                        if(isExists)
                        {

                            sqlQuery.Append(" and empDet.EMP_NO=@EMP_NO");
                            _parameters.Add(new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()));
                        }
                    }
                    else
                    {
                        txtEmployeeDescription.Focus();
                        throw new ArgumentException("Select an employee first.");
                    }
                }
                if(dropDownCity.SelectedValue != "00" && !string.IsNullOrEmpty(dropDownCity.SelectedValue))
                {
                    sqlQuery.Append(" and routeHdr.CityCode=@CityCode");
                    _parameters.Add(new MySqlParameter("@CityCode", dropDownCity.SelectedValue.Trim()));
                    criteria += string.Format("City: {0}", dropDownCity.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                }
                else
                {
                    criteria += string.Format("City: {0}", "All Cities".ToDQuote()).ToNewLine();
                }
                if(ddlRoutes.SelectedValue != "00" && !string.IsNullOrEmpty(ddlRoutes.SelectedValue))
                {
                    sqlQuery.Append(" and routeHdr.RouteCode=@RouteCode");
                    _parameters.Add(new MySqlParameter("@RouteCode", ddlRoutes.SelectedValue.Trim()));
                    criteria += string.Format("Route : {0}", ddlRoutes.SelectedItem.Text.Trim().ToDQuote()).ToNewLine();
                }
                else
                {
                    criteria += string.Format("Route : {0}", "All Routes".ToDQuote()).ToNewLine();

                }
                if(cbRequestDate.Checked)
                {

                    if(_fromDate.SelectedDate > _toDate.SelectedDate)
                    {
                        txtFromDate.Focus();
                        throw new ArgumentException("From date should be smaller than To date.");
                    }
                    sqlQuery.Append(" and empRoute.FromDate between @fromDate and @toDate");
                    _parameters.Add(new MySqlParameter("@fromDate", _fromDate.SelectedDate));
                    _parameters.Add(new MySqlParameter("@toDate", _toDate.SelectedDate));

                    criteria += string.Format("From Date :\"{0}\" To \"{1}\"", _fromDate.SelectedDate.Value.ToString("dd-MMM-yyyy"), _toDate.SelectedDate.Value.ToString("dd-MMM-yyyy")).ToNewLine();

                }


                _fetchedData = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            }
            if(_fetchedData.Rows.Count == 0)
            {
                throw new ArgumentException("No data found.");
            }

            ReportsClass rptClass = null;
            if (ddlExport.SelectedValue != "1")
            {
                rptClass = new ReportsClass(
                    _fetchedData,
                    @"Rpts\empRouteDetails.rpt",
                    "Employee Route Detail Report",
                    "Leopards Courier Service Pvt. Ltd",
                    (Export)ddlExport.SelectedIndex,
                    Response
                    );
                if (cbEmpID.Checked)
                {
                    /* Supressing controls */
                    rptClass.SuppressedControls.Add("lblReportCriteria");
                    rptClass.SuppressedControls.Add("txtCriterial");
                    rptClass.SuppressedControls.Add("lblCriterialColon");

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
                string _mainSheetHeading = "Employee Route Detail Report";

                _fetchedData.Columns.Remove("routeCityCode");
                _fetchedData.Columns.Remove("empRouteCode");
                _fetchedData.Columns.Remove("SNo");
                _fetchedData.Columns.Remove("AreaName");
                _fetchedData.Columns.Remove("PostalCode");
                _fetchedData.Columns.Remove("FromBlock");
                _fetchedData.Columns.Remove("ToBlock");
                _fetchedData.Columns.Remove("EmpCode");
                _fetchedData.Columns.Remove("empDOJ");
                _fetchedData.Columns.Remove("empRouteFromDate");
                _fetchedData.Columns.Remove("empRouteToDate");
  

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
                exExport.MainSheetName = "Employee Route Detail Report";
                exExport.ExportToHttpResponse(_fetchedData, Response, Context, "Employee Route Detail Report");

            }

         
            ResetPage();

        }
        catch(ArgumentException ex)
        {

            message(ex.Message, true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }

    }


    private void ResetPage()
    {
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Clear();
        cbEmpID.Checked = false;
        cbRequestDate.Checked = false;
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }



    [WebMethod]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();
        using(var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, @"SELECT Code, FullName  FROM hr_city INNER JOIN lcs_user_location lul ON hr_city.Code = lul.city_code  WHERE lul.userid='" + StateHelper.userid + "'");
            while(reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod]
    public static CascadingDropDownNameValue[] GetRoutes(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _routes = new List<CascadingDropDownNameValue>();

        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using(var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, @"SELECT hrh.RouteCode, hrh.Description FROM hr_routecodes_hdr hrh WHERE hrh.CityCode=@cityCode
                                                                  -- AND hrh.`Description` REGEXP '^[a-zA-Z.]+$'"
, new MySqlParameter("@cityCode", cityCode["city"]));
            while(reader.Read())
            {
                _routes.Add(new CascadingDropDownNameValue(reader["Description"].ToString(), reader["RouteCode"].ToString()));

            }
        }


        return _routes.ToArray();

    }
    [WebMethod(true)]

    public static List<string> GetRouteEmployees(string prefixText, int count)
    {
        List<string> routeEmps = new List<string>();

        using(var con = DAL.GetConnection())
        {
            string sqlQuery = @"SELECT
DISTINCT
  CONCAT(c.ShortName,'~',empDet.Name, '|', empDet.emp_no) AS Result
FROM hr_employeeroutecode empRoute
  INNER JOIN hr_employeepersonaldetail empDet
    ON empRoute.emp_no = empDet.emp_no
  INNER JOIN lcs_user_location lul
    ON lul.city_code = empDet.P_CITY_CODE
  INNER JOIN hr_employeedepartmentdetails deptDet ON empDet.EMP_NO = deptDet.Emp_No
 INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code
  INNER JOIN hr_city c ON dept.city_id = c.Code 
  WHERE  deptDet.ToDate IS NULL and lul.userid='" + StateHelper.userid + "' AND empDet.EMP_STATUS <> 'I' AND  (empDet.Name LIKE '" + prefixText + "%' OR empDet.emp_no LIKE '" + prefixText + "%') limit " + count + "";


            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@emp_no", prefixText));
            while(reader.Read())
            {
                routeEmps.Add(reader["Result"].ToString());

            }
        }

        return routeEmps;
    }


    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                        txtEmployeeCode.Text = result[1];
                        ddlExport.Focus();

                        }
                        else
                        {
                            CleanUp();
                        }
                    }
                    else
                    {
                        CleanUp();
                    }
                }
                else
                {
                    CleanUp();
                }
            }
            else
            {
                CleanUp();
            }
        }
        catch
        {
            CleanUp();
        }
    }
    private void CleanUp()
    {
        txtEmployeeDescription.Clear();
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Focus();
    }
}