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
using System.Threading.Tasks;
using Dapper;
using static  ReportManagerRepo;
using System.Web;


public partial class ReportManager : Page
{

    string page_id = "";
   
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Report Manager";
        DataRow dr = LCS.checkrights("004", "003", "001"); page_id = "004003001";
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
        //BindExtraTypeDDL();
        // LCS.BindYearDropDown(ddlYear);
        // LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
       
        BindExtraTypeDDL();
        BindPenaltyTypeDDL();
    }
    protected void BindExtraTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT `ETId`,`ExtraType` FROM `hr_extratype`  WHERE ETId <> 4 AND `IsDeleted` = 0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {
                DataRow row = dt.NewRow();
                row[1] = "All";
                row[0] = "0";
                dt.Rows.InsertAt(row, 0);
                ddlExtraType.DataSource = dt;
                ddlExtraType.DataTextField = "ExtraType";
                ddlExtraType.DataValueField = "ETId";
                ddlExtraType.DataBind();

            }


        }
    }
    protected void BindPenaltyTypeDDL()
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

       /* try
        {

            string criteria = "''";

            using(var con = DAL.GetConnection())
            {
           
                string sqlQuery = @"SELECT
rz.`FullName` AS Zone,
City.`FullName` AS CityName,
e.emp_no,
emp.name emp_Name,
Dept.`FullName` AS DeptName,
e.month,
e.year,
et.Extratype,
e.value,
e.comments
FROM
hr_employeeextras e
INNER JOIN hr_employeepersonaldetail emp ON e.emp_no = emp.emp_no 
INNER JOIN lcs_user_location lul ON lul.city_code= emp.P_CITY_CODE  
INNER JOIN hr_employeedepartmentdetails deptDet  ON deptDet.emp_no = emp.emp_no AND deptDet.`ToDate` IS  NULL
INNER JOIN hr_department Dept ON deptDet.DeptCode = Dept.Code
INNER JOIN hr_city City ON emp.`P_CITY_CODE` = City.Code 
INNER JOIN `hr_extratype` et ON et.`ETId` = e.`Extra_type`
INNER JOIN `hr_regionalzones` rz ON rz.`Code` = City.`RZoneCode`
WHERE lul.userid= '" + StateHelper.userid + "'  AND e.`Year` = "+ddlYear.SelectedValue+ " AND e.`Month` = "+ddlMonth.SelectedValue+"";

                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    sqlQuery += " AND rz.`Code`  = '" + ddlZone.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue))
                {
                   
                    sqlQuery += " AND emp.`P_CITY_CODE` = '" + ddlCity.SelectedValue + "' ";
                }
               
                if (ddlExtraType.SelectedValue!= "0")
                {
                    sqlQuery += " AND e.`Extra_type` = '" + ddlExtraType.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                {
                    sqlQuery += " AND deptDet.`DeptCode`='"+ ddlDepartments.SelectedValue + "'";
                }

                sqlQuery += " ORDER BY e.`emp_no` ASC";


              

                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

                if (ddlExport.SelectedValue != "1")
                {
                   
                    ReportsClass rptClass = new ReportsClass(
                            resultSet,
                            @"Rpts\Allowance.rpt",
                            "Allowance Report",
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

                    if (Request[ddlDepartments.UniqueID] == "00")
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
                    string _mainSheetHeading = "Allowance Report";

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
                        exExport.MainSheetName = "Allowance Report";
                    }
                    else //Specific City
                    {
                        if(string.IsNullOrEmpty(ddlDepartments.SelectedValue))// All Departs
                        {
                            exExport = new ExcelExport(
                                true,
                                                            _mainSheetHeading,
                                                            100,
                                                            contentSize,
                                                            headingSize,
                                                            true,
                                                            "deptName",
                                                            "Department:",
                                                            false
                                                            );
                            exExport.MainSheetName = "Allowance Report";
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
                            exExport.MainSheetName = "Allowance Report";
                        }
                    }

                    exExport.ExportToHttpResponse(resultSet,Response,Context, "Allowance Report");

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

        */
    }

    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }

    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        //try
        //{
        //    string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
        //    if (result != null)
        //    {
        //        if (result.Length == 2)
        //        {


        //            if (result[0].Split('~').Count() == 2)
        //            {
        //                if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
        //                {
        //                    txtEmployeeDescription.Text = result[0].Split('~')[1];
        //                    txtEmployeeCode.Text = result[1];
                          
        //                }
        //                else
        //                {
        //                    CleanUp();
        //                }
        //            }
        //            else
        //            {
        //                CleanUp();
        //            }
        //        }
        //        else
        //        {
        //            CleanUp();
        //        }
        //    }
        //    else
        //    {
        //        CleanUp();
        //    }
        //}
        //catch
        //{
        //    CleanUp();
        //}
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

    [WebMethod(true)]
    public async static Task<List<dynamic>> GetReportData(ReportParams reportParams) //,string zoneId, string cityId, int divisionId, int buId, int deptId, int subDeptId, int extraType, int year, int month)
    {
        ReportManagerRepo manager = new ReportManagerRepo(reportParams);
        List<dynamic> y = new List<dynamic>();
        var listReport = y;
        string vReportURL = string.Empty;
        try
        {
            //string UserID = Session["userid"].ToString(); 

            switch (reportParams.ReportID)
            {
                case (int)EReportName.AllowanceReport:
                    listReport = await manager.GetAllownceReport();
                    break;
                case (int)EReportName.DeductionReport:
                    listReport = await manager.GetDeductionReport();
                    break;
                case (int)EReportName.DeductionDetail:
                    listReport = await manager.Deduction_Detail();
                    break;
                case (int)EReportName.CommissionDetail:
                    listReport = await manager.GetCommissionDetailReport();
                    break;
                case (int)EReportName.AdvanceSalaryDetail:
                    listReport = await manager.GetAdvanceSalaryReport();
                    break;

                case (int)EReportName.Commission_Comparison_Report:
                    listReport = await manager.Get_Comm_Comparision_Report();
                    break;
                case (int)EReportName.EmployeeAttendance:
                
                    HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                     vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
                    dynamic DyObj = new System.Dynamic.ExpandoObject();
                    DyObj.Url =  vReportURL; 
                     listReport.Add(DyObj);
                    break;
                case (int)EReportName.EmployeeAttendenceSummary:

                    HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                    vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
                    dynamic DnyObj = new System.Dynamic.ExpandoObject();
                    DnyObj.Url = vReportURL;
                    listReport.Add(DnyObj);
                    break;

                case (int)EReportName.EmployeeInformation:
                    HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                    listReport = await manager.GetEmployeeInformationReport();

                    break;
                case (int)EReportName.EmployeeInformationSummary:
                   
                    listReport = await manager.GetEmployeeInformationSummaryReport();

                    break;
                case (int)EReportName.EmployeePayDetails:

                    listReport = await manager.EmpPayDetail();

                    break;
                case (int)EReportName.GratuityReport:

                    listReport = await manager.EmpGraduityDetail();

                    break;
                case (int)EReportName.PaySlipsPrint:

                    HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                     vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
                    dynamic ObjPaySlip = new System.Dynamic.ExpandoObject();
                    ObjPaySlip.Url = vReportURL;
                    listReport.Add(ObjPaySlip);

                    break;
                case (int)EReportName.HUMLeopAttendanceReport:

                    listReport = await manager.HumLeopardAttendanceReport();
                    if (listReport.Count>0)
                    {
                       

                        foreach (var item in listReport)
                        {
                            int markedAttendanceCount = 0;
                            int UnmarkedAttendanceCount = 0;
                            for (int j = 6; j < ((IDictionary<string, object>)item).Keys.Count-2; j++)
                            {
                                if (((object[])((IDictionary<string, object>)item).Values)[j].ToString() != "|")
                                {
                                    markedAttendanceCount++;

                                }
                                else
                                {
                                    UnmarkedAttendanceCount++;

                                }
                            }

                            listReport.Where(c => c.EMP_NO == ((object[])((IDictionary<string, object>)item).Values)[2].ToString()).Select(c => { c.MarkAttendanceCount = markedAttendanceCount.ToString(); c.UnMarkAttendanceCount = UnmarkedAttendanceCount.ToString(); return c;  }).ToList();

                        }


                       
                    
                    }

                    break;

                case (int)EReportName.HUMLeopAttendanceRatio:

                    listReport = await manager.HumLeopardAttendanceRatioReport();

                 
                    break;
                case (int)EReportName.NewJoiningMonthWise:

                    listReport = await manager.NewJoiningDetails();

                    break;
                case (int)EReportName.SalariesDetail:

                    listReport = await manager.SalariesDetails();

                    break;
                case (int)EReportName.SalariesSummaryAccounts:

                    listReport = await manager.Salaries_Summary_Accounts();

                    break;
                case (int)EReportName.Salary_Comparison_Report:

                    listReport = await manager.SalaryComparisonReport();

                    break;
                case (int)EReportName.Basic_Salary_Comparison:

                    listReport = await manager.basicSalaryComparisonReport();
                    break;

                case (int)EReportName.Salary_In_Wallet:

                    HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                    vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
                    dynamic ObjSalaryWallet = new System.Dynamic.ExpandoObject();
                    ObjSalaryWallet.Url = vReportURL;
                    listReport.Add(ObjSalaryWallet);
                    break;
                case (int)EReportName.AdvanceSalaryVouchers:

                    if (reportParams.hidAdvanceSalaryCode == string.Empty)
                    {
                        listReport = await manager.GetAdvanceSalaryVouchers();
                    }
                    else
                    {
                        HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                        vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
                        dynamic ObjadvanceSalaryVoucher = new System.Dynamic.ExpandoObject();
                        ObjadvanceSalaryVoucher.Url = vReportURL;
                        listReport.Add(ObjadvanceSalaryVoucher);
                    }

                    break;

                case (int)EReportName.FuelCardDetail:

                    listReport = await manager.FuelCardDetail();
                    break;
                case (int)EReportName.FuelDetail:
                    listReport = await manager.FuelDetail();
                    break;

                case (int)EReportName.EmployeeListRoutecode:
                    listReport = await manager.EmpListRouteCode();

                    break;
                case (int)EReportName.EmployeesList:

                    listReport = await manager.EmpListReport();



                    //HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
                    //vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
                    //dynamic EmpListObj = new System.Dynamic.ExpandoObject();
                    //EmpListObj.Url = vReportURL;
                    //listReport.Add(EmpListObj);
                    break;
                case (int)EReportName.CodDetail:
                    listReport = await manager.COD_Detail();
                    break;
                case (int)EReportName.ConsignmentDetail:
                    listReport = await manager.Consignment_Detail();
                    break;
            }


            return listReport;
        }
        catch(Exception ex)
        {

            dynamic DyObj = new System.Dynamic.ExpandoObject();
            DyObj.Message = ex.Message;
            listReport.Add(DyObj);
            return listReport;
        }
       

            
    }

    [WebMethod(true)]

    public  static string GetEmployeeProfileUrl(ReportParams reportParams) //,string zoneId, string cityId, int divisionId, int buId, int deptId, int subDeptId, int extraType, int year, int month)
    {
        HttpContext.Current.Session["ReportsParams"] = Newtonsoft.Json.JsonConvert.SerializeObject(reportParams);
        string vReportURL = BaseSiteUrl + "Reports/ReportViewer.aspx";
        return vReportURL;
    }



    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetZones()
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
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues)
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
    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _LocationList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"
SELECT loc.`LocationID`,loc.`LocationName` FROM lcs_setup.`opsfacilityhub` HubL
INNER JOIN lcs_setup.`locations` Loc ON loc.`LocationID` = HubL.`ErpLocationId`
WHERE loc.`IsDeleted` = 0 AND loc.`CityID` = (SELECT ct.`station_id` FROM lcs_hr.`hr_city` ct WHERE ct.`Code` = @cityID );";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _LocationList.Add(new CascadingDropDownNameValue(reader["LocationName"].ToString(), reader["LocationID"].ToString()));

            }
        }


        return _LocationList.ToArray();

    }




    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDivision()
    {

        List<CascadingDropDownNameValue> _divisions = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT `Divisionid`,`Name` FROM `lcs_setup`.`divisions` WHERE `IsDeleted` = 0 AND `IsActive` = 1 AND CompanyID = 1 ORDER BY `Name`;"));
            while (reader.Read())
            {
                _divisions.Add(new CascadingDropDownNameValue(reader["Name"].ToString(), reader["Divisionid"].ToString()));
            }
        }


        return _divisions.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetBU()
    {

        List<CascadingDropDownNameValue> _bussinessUnit = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT bu.`BUID`,bu.`Name` FROM `lcs_setup`.`BusinessUnit` bu WHERE bu.`IsDeleted` =0 ORDER BY bu.`SOrder` ASC;"));
            while (reader.Read())
            {
                _bussinessUnit.Add(new CascadingDropDownNameValue(reader["Name"].ToString(), reader["BUID"].ToString()));
            }
        }


        return _bussinessUnit.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]

    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
       // var bUnit = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        string sqlQuery = $@"SELECT pd.`PDID`,pd.`PDName` FROM `hr_parentdepartment` pd
WHERE pd.`CompanyId` = 1  AND pd.`IsDeleted` =0
ORDER BY pd.`PDName` ASC";
            
        using (var con = DAL.GetConnection())
        {
          
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery);
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetSubDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _SubdepartmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT sd.`SDID`,sd.`FullName` AS SubDept FROM `hr_subdepartment` sd WHERE sd.`ParentID` = @pDeptID AND sd.`IsDeleted` =0 ORDER BY sd.`FullName`;";
        var PDID = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@pDeptID", PDID["Department"]));
            while (reader.Read())
            {
                _SubdepartmentsList.Add(new CascadingDropDownNameValue(reader["SubDept"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _SubdepartmentsList.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetYear()
    {

        List<CascadingDropDownNameValue> _years = new List<CascadingDropDownNameValue>();
        var _yearsList = Enumerable.Range(StateHelper.workingdate.Year - 5, 6);
        _yearsList = _yearsList.OrderByDescending(x=>x.ToString());

        foreach (var m in _yearsList)
        {
            _years.Add(new CascadingDropDownNameValue(m.ToString(), m.ToString()));

        }
        return _years.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetMonth()
    {

        List<CascadingDropDownNameValue> _month = new List<CascadingDropDownNameValue>();
        var _monthList = CultureInfo.CurrentCulture.DateTimeFormat.MonthGenitiveNames
        .Take(12)
        .Select((month, index) => new
        {
            month,
            index = index + 1
        }).ToArray();

        foreach (var m in _monthList)
        {
            _month.Add(new CascadingDropDownNameValue(m.month, m.index.ToString()));

        }
        return _month.ToArray();

    }

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetReports()
    {

        List<CascadingDropDownNameValue> _repots = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format($@"SELECT CONCAT(CAST(smd.`MenuID` AS UNSIGNED) ,CAST(smd.`SubMenuID` AS UNSIGNED),CAST(smd.`SubMenuDetID` AS UNSIGNED))  AS ReportID
,smd.`Description` AS ReportName
FROM `lcs_submenu_det` smd
INNER JOIN `lcs_roles_privileges` ur ON CONCAT(ur.`MenuID`,ur.`SubMenuID`,ur.`SubMenuDetID`) 
= CONCAT(smd.`MenuID`,smd.`SubMenuID`,smd.`SubMenuDetID`)
WHERE smd.`active`=1 AND smd.`MenuID` = '004' AND ur.`RoleID` = '{StateHelper.user_role}' ORDER BY smd.`Description` ASC;"));
            while (reader.Read())
            {
                _repots.Add(new CascadingDropDownNameValue(reader["ReportName"].ToString(), reader["ReportID"].ToString()));
            }
        }


        return _repots.ToArray();

    }

    public static string BaseSiteUrl
    {
        get
        {
            HttpContext context = HttpContext.Current;
            string baseUrl = context.Request.Url.Scheme + "://" + context.Request.Url.Authority + context.Request.ApplicationPath.TrimEnd('/') + '/';
            return baseUrl;
        }
    }



    protected void btnUpload_Click(object sender, EventArgs e)
    {

    }

    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}



















