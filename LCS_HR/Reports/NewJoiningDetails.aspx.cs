using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Drawing;


public partial class NewJoiningDetails: Page
{

    int Year;
    int Month;
    public string bankaddress;


    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "New Joining Report";
        DataRow dr = LCS.checkrights("004","001","020"); page_id = "004001020";
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx",false);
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
    protected void Page_Load(object sender,EventArgs e)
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

                message(ex.Message,true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error",true);
            }
            catch(Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error",true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx",Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }

    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear,5);
        LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        //  BindBanks();
        BindParentDept();

    }
    protected void btnsave_Click(object sender,EventArgs e)
    {
        
        try
        {

            string criteria = "''";
            Year = int.Parse(ddlYear.SelectedValue);
            Month = int.Parse(ddlMonth.SelectedValue);
            string sqlQuery = string.Empty;
            sqlQuery = $@"SELECT rz.`FullName` AS Zone, c.`FullName` AS City, perDet.EMP_NO, perDet.NAME NAME,DATE_FORMAT(perDet.APPOINT_DATE,'%d/%m/%Y')APPOINT_DATE,
 CASE perDet.dual_job_approve WHEN 'NA'  THEN  'NOT Applicable'  WHEN 'N' THEN 'Not Approved'  ELSE 'Approved' END dual_job,
    (SELECT jbs.FullName FROM hr_employeejobdetails heh INNER JOIN hr_jobs jbs ON heh.JobCode = jbs.Code WHERE heh.Emp_No=perDet.Emp_No ORDER BY heh.Created_Date LIMIT 1) Designation,
   -- (SELECT dept.FullName FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_subdepartment dept ON deptDet.DeptCode = dept.SDID WHERE deptDet.Emp_No=perDet.EMP_NO ORDER BY deptDet.Created_Date DESC LIMIT 1) Department,
 pd.`PDName`  Dept,   
(SELECT `GetEmpDepartmentName`(perDet.EMP_NO,NOW())) Sub_Department,
t.FullName AS EMPLOYEE_TYPE,  
    (SELECT shifts.Name  FROM hr_employeeshifttimings shiftDet INNER JOIN hr_shiftdetails shifts ON shiftDet.ShiftCode = shifts.Code WHERE shiftDet.Emp_No=perDet.EMP_NO ORDER BY shiftDet.ID DESC LIMIT 1) Shift,
     IFNULL((SELECT `FixGrossSalary`(perDet.`EMP_NO`)),0) Salary,
    IFNULL((SELECT CONVERT(CONCAT(fuelDet.Fuel_Mode,'=', fuelDet.Fuel_Pday),CHAR)  FROM hr_employeefueldetails fuelDet WHERE fuelDet.Emp_No=perDet.EMP_NO ORDER BY fuelDet.FromDate DESC LIMIT 1),0) Fuel ,
    IFNULL(GetRoutCode(perDet.EMP_NO),'0')Routes ,    
    IFNULL((SELECT TRUNCATE(exFixed.Amount,0) FROM hr_employee_extras_fixed exFixed WHERE exFixed.Emp_no=perDet.EMP_NO ORDER BY exFixed.FromDate DESC LIMIT 1),0)ExtrasFix,
    IFNULL((SELECT GROUP_CONCAT(CONVERT(CONCAT(extra.Extra_type,'=',extra.Value),CHAR) SEPARATOR ' | ') FROM hr_employeeextras extra WHERE extra.Year={Year} AND extra.Month={Month} AND extra.emp_no=perDet.EMP_NO 
      GROUP BY extra.emp_no      
      ),0)ExtrasMonthly,
    IFNULL((SELECT GROUP_CONCAT(CONVERT(TRUNCATE(advSalary.Amount,0),CHAR) SEPARATOR ' | ') FROM hr_advance_salary advSalary WHERE advSalary.Year={Year} AND advSalary.Month={Month} AND advSalary.emp_no=perDet.EMP_NO GROUP BY advSalary.emp_no ),0)AdvSal,
    IFNULL((SELECT GROUP_CONCAT(CONVERT(CONCAT('@',DATE_FORMAT(disbr.DisbursedDate,'%d/%m/%Y'),'=' ,TRUNCATE(disbr.DisbursedAmount,0)),CHAR) SEPARATOR ' | ')  FROM hr_employeeloandisbursed disbr WHERE YEAR(disbr.DisbursedDate)={Year} AND MONTH(disbr.DisbursedDate)={Month} AND disbr.Emp_No=perDet.EMP_NO GROUP BY disbr.Emp_No ),0)Loans,
  IFNULL((SELECT GROUP_CONCAT(CONVERT(TRUNCATE(pt.Amount,0),CHAR) SEPARATOR '|') FROM hr_employee_parttime pt WHERE pt.Emp_no=perDet.EMP_NO AND pt.ToDate IS NULL GROUP BY pt.Emp_no),0)PartTime,
  IFNULL((SELECT GROUP_CONCAT(CONCAT(ad.ShortName,'=',TRUNCATE(ad.Fix_Amount,0))) FROM hr_employeead_details adDet
    INNER JOIN hr_allow_ded_details ad ON adDet.AD_Code = ad.Code    
    WHERE adDet.Emp_No=perDet.EMP_NO AND adDet.AD_Year={Year} AND 
    adDet.EffectiveTo IS  NULL GROUP BY adDet.Emp_No
    ),0)Allownces,
    IFNULL((SELECT CONCAT(pDet.EMP_NO,'-',pDet.NAME) FROM hr_employeepersonaldetail pDet WHERE pDet.EMP_NO=perDet.emp_replace LIMIT 1),'NILL')ReplaceEmp 
, IF(perDet.emp_replace IS NULL,'New Joining','Replacement') AS 'NewJoinging / Replacement'
,IFNULL((SELECT `FixGrossSalary`(perDet.`emp_replace`)),0) ReplaceEmpSalary  

FROM hr_employeepersonaldetail perDet  
      
INNER JOIN `hr_city` c ON c.`Code` = perDet.`P_CITY_CODE`

INNER JOIN `hr_regionalzones` rz ON rz.`Code` = c.`RZoneCode`
INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`Emp_No` = perDet.`EMP_NO` AND dp.`ToDate` IS NULL
INNER JOIN `hr_subdepartment` d ON d.SDID = dp.`DeptCode`
INNER JOIN `hr_parentdepartment` pd  ON pd.`PDID`=d.`ParentID`
LEFT JOIN `hr_employeedivisiondetails` dd ON dd.`Emp_No` = perDet.`EMP_NO` AND dd.`ToDate` IS NULL
 -- LEFT JOIN `hr_empbunitdetails` bud ON bud.`Emp_No` =perDet.`EMP_NO` AND bud.`ToDate` IS NULL
INNER JOIN hr_employeetype t ON perDet.EMPLOYEE_TYPE = t.Code
WHERE perDet.EMP_STATUS <> 'I' ";

            if (ddlRptType.SelectedValue.Trim() == "0")//Appointment Date Wise
            {
                sqlQuery += $" AND YEAR(perDet.APPOINT_DATE)={Year} AND MONTH(perDet.APPOINT_DATE)={Month}";

            }
            else //Entry Wise (Selected Month)
            {
                sqlQuery += $@" AND YEAR(perDet.Created_Date)={Year} AND MONTH(perDet.Created_Date)={Month}";
            }

            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "0")
            {

                sqlQuery += " AND rz.`Code`  = '" + ddlZone.SelectedValue + "' ";
            }

            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                sqlQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue + "'";

            }
            else
            {
                sqlQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }

          

            if (ddlDepartments.SelectedValue != "0" && !string.IsNullOrEmpty(ddlDepartments.SelectedValue))
            {
                sqlQuery += " and d.SDID = '" + ddlDepartments.SelectedValue + "'";

            }
            if (ddlPDept.SelectedValue != "0")
            {
                sqlQuery += " and d.ParentID = '" + ddlPDept.SelectedValue + "'";

            }
            sqlQuery += "GROUP BY perDet.EMP_NO;";

            #region old code
            //            string sqlQuery = @"  SELECT  r.`FullName` AS Zone, c.`FullName` AS City, perDet.EMP_NO, perDet.NAME Name,DATE_FORMAT(perDet.APPOINT_DATE,'%d/%m/%Y')APPOINT_DATE,
            //CASE perDet.dual_job_approve WHEN 'NA'  THEN  'NOT Applicable'  WHEN 'N' THEN 'Not Approved'  ELSE 'Approved' END dual_job,
            //    (SELECT jbs.FullName FROM hr_employeejobdetails heh INNER JOIN hr_jobs jbs ON heh.JobCode = jbs.Code WHERE heh.Emp_No=perDet.Emp_No ORDER BY heh.Created_Date LIMIT 1) Designation,
            //    (SELECT dept.FullName FROM hr_employeedepartmentdetails deptDet INNER JOIN hr_department dept ON deptDet.DeptCode = dept.Code WHERE deptDet.Emp_No=perDet.EMP_NO ORDER BY deptDet.Created_Date DESC LIMIT 1) Department,
            //    (SELECT shifts.Name  FROM hr_employeeshifttimings shiftDet INNER JOIN hr_shiftdetails shifts ON shiftDet.ShiftCode = shifts.Code WHERE shiftDet.Emp_No=perDet.EMP_NO ORDER BY shiftDet.ID DESC LIMIT 1) Shift,
            //    IFNULL((SELECT `FixGrossSalary`(perDet.EMP_NO)),0) Salary,
            //    IFNULL((SELECT CONVERT(CONCAT(fuelDet.Fuel_Mode,'=', fuelDet.Fuel_Pday),CHAR)  FROM hr_employeefueldetails fuelDet WHERE fuelDet.Emp_No=perDet.EMP_NO ORDER BY fuelDet.FromDate DESC LIMIT 1),0) Fuel ,
            //    IFNULL(GetRoutCode(perDet.EMP_NO),'0')Routes ,    
            //    IFNULL((SELECT TRUNCATE(exFixed.Amount,0) FROM hr_employee_extras_fixed exFixed WHERE exFixed.Emp_no=perDet.EMP_NO ORDER BY exFixed.FromDate DESC LIMIT 1),0)ExtrasFix,
            //    IFNULL((SELECT GROUP_CONCAT(CONVERT(CONCAT(extra.Extra_type,'=',extra.Value),CHAR) SEPARATOR ' | ') FROM hr_employeeextras extra WHERE extra.Year=@year AND extra.Month=@month AND extra.emp_no=perDet.EMP_NO 
            //      GROUP BY extra.emp_no      
            //      ),0)ExtrasMonthly,
            //    IFNULL((SELECT GROUP_CONCAT(CONVERT(TRUNCATE(advSalary.Amount,0),CHAR) SEPARATOR ' | ') FROM hr_advance_salary advSalary WHERE advSalary.Year=@year AND advSalary.Month=@month AND advSalary.emp_no=perDet.EMP_NO GROUP BY advSalary.emp_no ),0)AdvSal,
            //    IFNULL((SELECT GROUP_CONCAT(CONVERT(CONCAT('@',DATE_FORMAT(disbr.DisbursedDate,'%d/%m/%Y'),'=' ,TRUNCATE(disbr.DisbursedAmount,0)),CHAR) SEPARATOR ' | ')  FROM hr_employeeloandisbursed disbr WHERE YEAR(disbr.DisbursedDate)=@year AND MONTH(disbr.DisbursedDate)=@month AND disbr.Emp_No=perDet.EMP_NO GROUP BY disbr.Emp_No ),0)Loans,
            //  IFNULL((SELECT GROUP_CONCAT(CONVERT(TRUNCATE(pt.Amount,0),char) SEPARATOR '|') FROM hr_employee_parttime pt WHERE pt.Emp_no=perDet.EMP_NO AND pt.ToDate IS NULL GROUP BY pt.Emp_no),0)PartTime,
            //  IFNULL((SELECT GROUP_CONCAT(CONCAT(ad.ShortName,'=',truncate(ad.Fix_Amount,0))) FROM hr_employeead_details adDet
            //    INNER JOIN hr_allow_ded_details ad ON adDet.AD_Code = ad.Code    
            //    WHERE adDet.Emp_No=perDet.EMP_NO AND adDet.AD_Year=@year AND 
            //    adDet.EffectiveTo IS  NULL GROUP BY adDet.Emp_No
            //    ),0)Allownces,
            //    IFNULL((SELECT CONCAT(pDet.EMP_NO,'-',pDet.NAME) FROM hr_employeepersonaldetail pDet WHERE pDet.EMP_NO=perDet.emp_replace LIMIT 1),'NILL')ReplaceEmp,    
            // IFNULL((SELECT `FixGrossSalary`(perDet.emp_replace)),0) ReplaceEmp_Salary 

            //    FROM hr_employeepersonaldetail perDet 
            //INNER JOIN `hr_city` c ON c.`Code` = perDet.`P_CITY_CODE`
            //INNER JOIN `hr_regionalzones` r ON r.`Code` = c.`RZoneCode`
            //WHERE perDet.EMP_STATUS <> 'I' ";

            //            //if(ddlRptType.SelectedValue.Trim() == "0")//Appointment Date Wise
            //            //{
            //            //    sqlQuery += " AND YEAR(perDet.APPOINT_DATE)=@year AND MONTH(perDet.APPOINT_DATE)=@month";

            //            //}
            //            //else //Entry Wise (Selected Month)
            //            //{
            //            //    sqlQuery += " AND YEAR(perDet.Created_Date)=@year AND MONTH(perDet.Created_Date)=@month";
            //            //}
            #endregion
            criteria += string.Format("ReportType : {0} ",ddlRptType.SelectedItem.Text).ToNewLine();
            criteria += string.Format("City: {0} ",ddlCity.SelectedItem.Text).ToNewLine();





            List<MySqlParameter> _params = new List<MySqlParameter>();
            using(var _connection = DAL.GetConnection())
            {
                //_params.Add(new MySqlParameter("@year",Year));
                //_params.Add(new MySqlParameter("@month",Month));

                //if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                //{

                //    sqlQuery += " AND c.`RZoneCode` = '" + ddlZone.SelectedValue + "' ";
                //}

                //if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue.Trim() != "00")
                //{
                //    sqlQuery += " and  perDet.P_CITY_CODE=@city ";
                //    _params.Add(new MySqlParameter("@city", ddlCity.SelectedValue.Trim()));
                  

                //    if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                //    {
                //        if (ddlDepartments.SelectedValue != "00")
                //        {
                //            sqlQuery += " AND GetEmpDepartmentCode(perDet.EMP_NO,@currentMonth)=@deptCode ";
                //            _params.Add(new MySqlParameter("@currentMonth", (new DateTime(Year, Month, DateTime.DaysInMonth(Year, Month))).ToString("yyyy/MM/dd")));
                //            _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim()));
                //            criteria += string.Format("Department : {0} ", ddlDepartments.SelectedItem.Text).ToNewLine();
                //        }
                //    }

                //}
                //else
                //{
                //    sqlQuery += " and  perDet.P_CITY_CODE IN (" + StateHelper.usercities + ") ";
                //}
                //sqlQuery += " order by perDet.emp_no asc";

                var resultSet = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlQuery);


                if(resultSet != null)
                {
                    if(resultSet.Rows.Count == 0)
                    {
                        throw new ArgumentException("No records found");
                    }
                }
                else
                {
                    throw new ArgumentException("No records found");
                }

                ExcelExport exelEx = null;
                string fileName = string.Format("New Joining Report for {3} {0} {1} ({2})",ddlMonth.SelectedItem.Text,ddlYear.SelectedItem.Text,ddlRptType.SelectedItem.Text.Trim().GetCustomFileName(),ddlCity.SelectedItem.Text);

                if(ddlExport.SelectedValue == "3")
                {
                    if(!string.IsNullOrEmpty(ddlCity.SelectedValue) && string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        exelEx = new ExcelExport(
                        true,
                       fileName,
                        100,
                        10f,
                        13f,
                        true,
                        "Sub_Department",
                        "Department : ",
                        true
                        );
                    }

                    exelEx.AddSummary = true;
                    exelEx.EnableFilter = true;
                    exelEx.FreezingColumnIndex = 2;

                    /* Fetching Excel package for further edition (i.e. Merging cells and formatting) */
                    ExcelPackage excelPackage = exelEx.GetExcelPackageFromDataTable(resultSet);
                    foreach(var workSheet in excelPackage.Workbook.Worksheets)
                    {
                        ApplyFormulas(workSheet);
                    }

                    exelEx.ExportToZiplHttpResponse(excelPackage,Response,Context);
                }
                else if(ddlExport.SelectedValue != "1")
                {
                    ReportsClass rptClass = new ReportsClass(
                    resultSet,
                    @"Rpts\NewJoinings.rpt",
                    string.Format("New Employee Joining Details {0},{1} ",ddlMonth.SelectedItem.Text,ddlYear.SelectedItem.Text),
                    "Leopards Courier Service Pvt. Ltd",
                    (Export)ddlExport.SelectedIndex,
                    Response
                    );
                    if(true)
                    {

                    }
                    rptClass.Criteria = criteria;
                    rptClass.PrintReport();
                }
                else
                {

                    if(!string.IsNullOrEmpty(ddlCity.SelectedValue) && string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                    {
                        exelEx = new ExcelExport(
                        true,
                        fileName,
                        100,
                        10f,
                        13f,
                        true,
                        "Sub_Department",
                        "Department : ",
                        false
                        );
                    }
                    else
                    {
                        exelEx = new ExcelExport(
                        true,
                        fileName,
                        100,
                        10f,
                        13f,
                        false,
                        "",
                        "",
                        false
                        );
                    }




                    exelEx.AddSummary = true;
                    exelEx.EnableFilter = true;
                    exelEx.FreezingColumnIndex = 2;

                    /* Fetching Excel package for further edition (i.e. Merging cells and formatting) */
                    ExcelPackage excelPackage = exelEx.GetExcelPackageFromDataTable(resultSet);
                    foreach(var workSheet in excelPackage.Workbook.Worksheets)
                    {
                        ApplyFormulas(workSheet);
                    }

                    exelEx.ExportToHttpResponse(excelPackage,Response,Context);

                }

            }


        }
        catch(ArgumentException ex)
        {


            message(ex.Message,true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error",true);

        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error",true);

        }


    }

    private void ApplyFormulas(ExcelWorksheet subSheet)
    {
        var salAdformulaAddress = new ExcelAddress(3,1,subSheet.Dimension.Rows - 1,subSheet.Dimension.Columns);

        var _nullValues = subSheet.ConditionalFormatting.AddEqual(salAdformulaAddress);

        _nullValues.Formula = @"".ToDQuote();
        _nullValues.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _nullValues.Style.Fill.BackgroundColor.Color = Color.Red;



        var salAd = new ExcelAddress(3,7,subSheet.Dimension.Rows - 1,7);
        var _nullSalaries = subSheet.ConditionalFormatting.AddEqual(salAd);

        _nullSalaries.Formula = @"0";
        _nullSalaries.Style.Fill.PatternType = ExcelFillStyle.Solid;
        _nullSalaries.Style.Fill.BackgroundColor.Color = Color.Red;
        _nullSalaries.StopIfTrue = true;

        _nullSalaries.Priority = 1;
        _nullValues.Priority = 2;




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
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl,false);
        Context.ApplicationInstance.CompleteRequest();

    }
    protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        }
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
    }
    [WebMethod,System.Web.Script.Services.ScriptMethodAttribute()]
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
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", zoneCode["Zone"],StateHelper.userid));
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



    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}