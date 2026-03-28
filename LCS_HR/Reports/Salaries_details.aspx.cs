using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class Salariesdetails : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Monthly Salaries Detail";


        DataRow dr = LCS.checkrights("004", "002", "006"); page_id = "004002006";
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
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindParentDept();
    }


    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {

            string criteria = "''";
            DateTime from;
            DateTime To;
            Year = int.Parse(ddlYear.SelectedValue);
            Month = int.Parse(ddlMonth.SelectedValue);
            from = Month - 1 == 0 ? from = new DateTime(Year - 1, 12, 26) : from = new DateTime(Year, Month - 1, 26);
            To = new DateTime(Year, Month, 25);


            int days = DateTime.DaysInMonth(Year, Month);
            string sqlQuery = "";
            //GetRouteCodeWithName(s.emp_no) Name,
            if (ddlreporttype.SelectedValue != "Summary")
            {
                sqlQuery = $@"SELECT 
  s.Emp_No AS Emp_No, 
  he.name AS `Name`,
    z.Region As Region,
  z.`FullName` AS Zone,
  cty.FullName AS City,
cty.CityType as City_Type,

  -- Location Name Subquery
  (SELECT l.`LocationName` 
   FROM lcs_setup.`locations` l 
   WHERE l.LocationID = (SELECT el.LocationId 
                         FROM hr_employeelocationdetails el
                         WHERE el.Emp_No = s.Emp_No 
                         ORDER BY Created_Date DESC 
                         LIMIT 1)) AS `LocationName`,

  t.`FullName` AS Employment_Type,

 CASE 
   WHEN he.`JobTypeId` = 1 THEN 'Full Time'
   ELSE 'Part Time'
 END AS JobMode,

CASE 
WHEN he.IsConfirmed=1  AND he.IsTemperory =0 THEN 'Permenant'
WHEN he.IsConfirmed =0 AND he.IsTemperory=1 THEN 'Temperory'
ELSE 'On Probation'
END AS IS_Permenant,

  -- Designation Subquery
  (SELECT fullname 
   FROM hr_jobs j 
   INNER JOIN hr_employeejobdetails ej 
     ON ej.jobcode = j.code 
   WHERE ej.emp_no = s.Emp_no 
   AND ej.effectiveto IS NULL 
   LIMIT 1) AS Designation,

  b.`Name` AS Division,
  pd.`PDName` AS Department,
  hd.FullName AS Sub_Department,

  -- Appointment Date
  DATE_FORMAT(he.APPOINT_DATE, '%m/%d/%Y') AS Appoint_Date,


  CONCAT(
    EXTRACT(YEAR FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(he.Appoint_Date) 
      + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1600, ' Years, ',
    EXTRACT(MONTH FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(he.Appoint_Date) 
      + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1, ' Months, ',
    EXTRACT(DAY FROM FROM_DAYS(TO_DAYS(NOW()) - TO_DAYS(he.Appoint_Date) 
      + TO_DAYS(STR_TO_DATE('1600-01-01', '%Y-%m-%d')))) - 1, ' Days'
  ) AS JobDuration,


  -- Personal Information
  he.NIC_NO,
  GetRoutCode(s.emp_no) AS RouteCode,

  -- Salary Breakdown
  
 s.TotalFixGross AS TotalFixGross,

 
 s.NewBasic AS NewBasicSalary,

 
 s.FixGross  AS FixGross,

 ROUND(`currentsalary`, 3)  AS BasicSalary,

  ROUND(Allowances, 3) AS Allowance,
  ROUND(PT_Amount, 3) AS PartTimeAllow,
  s.SalaryAdExtraFixed AS SalaryAdjustmentExtraFixed,
  he.OtherExtraFixed AS Other_Extra_Fixed,
  ROUND(Fuel_Amount, 3) AS Fuel,
  ROUND(CommAmount, 3) AS Commission,
  ROUND(CODKPIBonus, 3) AS CODKPI_Incentive,
  ROUND(s.CashPayment, 3) AS PF_Adjustment, 
  ROUND(OT_Amount, 3) AS OverTime,
  ROUND(extra_hours_amt, 3) AS Ext_Hours,
  ROUND(extra_days_amt, 3) AS Ext_Days,
  ROUND(extra_fuel_amt, 3) AS Ext_Fuel,

  -- Calculating Extra Amount
  CASE 
    WHEN (s.Extra_amount - he.OtherExtraFixed) < 0 THEN 0
    ELSE (s.Extra_amount - he.OtherExtraFixed)
  END AS Extra_Amount,

  ROUND(`Extra_Amount_Taxable`, 3) AS Ext_Amount_Taxable,

 
 Grosspay  AS Gross_Salary,

  -- Tax and Deductions
  ROUND(Tax, 3) AS Tax,
  ROUND(Advance, 3) AS Advance,
  ROUND(Loan, 3) AS Loan,
  s.`AbsentDays` + s.`RAbsentDays` AS Absent_Days,
  ROUND(Absent_amt, 3) AS Absent_Ded,
  ROUND(Fuel_Card_Usage, 3) AS Fuel_Card_Usage,
  ROUND(CODKPIDeduction, 3) AS CODKPIDeduction,
  IFNULL(ROUND(s.PF, 3), 0) AS PF_Deduction,
  ROUND(deductions, 3) AS Other_Ded,
  ROUND(IFNULL(al.Fix_Amount, 0), 3) AS Medical_Ded,
  ROUND(Total_Deduction, 3) AS Total_Ded,



 Netpay  AS Netpay,
 CASE 
   WHEN he.`IsExecutive` = 1 THEN 'Executive'
   ELSE 'Normal'
 END AS PayrollType,



  s.Payment_Mode,
  bnk.BankName,
  CASE WHEN s.Ispaid = 1 THEN 'PAID' ELSE 'Un-Paid' END AS `Payment_Status`,

  -- Payment Information
  ROUND(
    CASE 
      WHEN he.generate_salary = 'N' THEN 0
      WHEN s.Payment_Mode = 'Bank' THEN amount_bank 
      ELSE 0 
    END, 0
  ) AS By_Bank,

  ROUND(
    CASE 
      WHEN he.generate_salary = 'N' THEN 0
      WHEN s.Payment_Mode = 'Cheuqe' THEN amount_bank 
      ELSE 0 
    END, 3
  ) AS By_Cheque,

ROUND(
  CASE 
 
    WHEN he.generate_salary = 'N' THEN 0
    WHEN s.Payment_Mode = 'Cash' OR amount_cash > 0 THEN amount_cash 
    ELSE 0 
  END, 3
) AS By_Cash,


  ROUND(
    CASE 
      WHEN he.generate_salary = 'N' THEN amount_cash + amount_bank 
      ELSE 0 
    END, 0
  ) AS Hold_Salary

FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
INNER JOIN `hr_employeetype` t ON t.`Code` = he.`EMPLOYEE_TYPE`
INNER JOIN hr_subdepartment hd ON s.Dept = hd.sdid
INNER JOIN hr_parentdepartment pd ON pd.pdid = hd.`ParentID`
INNER JOIN lcs_setup.`businessunit` b ON b.`BUID` = pd.`BUID`
INNER JOIN `hr_city` cty ON cty.Code = he.`P_CITY_CODE`
LEFT JOIN hr_employeebankdetails bnk ON bnk.Emp_No = s.Emp_No AND bnk.ToDate IS NULL
INNER JOIN lcs_hr.`hr_regionalzones` z ON z.`Code` = cty.`RZoneCode`
LEFT OUTER JOIN hr_employeead_details ad ON ad.Emp_No = s.EMP_NO 
     AND ad.EffectiveTo IS NULL 
     AND ad.AD_Code IN ('007234','009177','009178','009421','013147','013148','013149','013150','013151')
LEFT JOIN hr_allow_ded_details al ON al.Code = ad.AD_Code

-- Filters
WHERE SalaryYear = @year  AND SalaryMonth = @month 
 AND  he.IsExecutive = {(StateHelper.user_role == "023" ? "1" : "0")}";
            }

            List<MySqlParameter> _params = new List<MySqlParameter>();
            using (var con = DAL.GetConnection())
            {
                _params.Add(new MySqlParameter("@year", Year));
                _params.Add(new MySqlParameter("@month", Month));

                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    sqlQuery += " AND z.`Code`  = '" + ddlZone.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    sqlQuery += "  AND cty.Code=@cityID";
                    _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));
                }
                else
                {
                    sqlQuery += "  AND cty.Code in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }

                if (!string.IsNullOrEmpty(ddlPDept.SelectedValue) && ddlPDept.SelectedValue != "0")
                {
                    sqlQuery += " and hd.`ParentID`=@pdid ";
                    _params.Add(new MySqlParameter("@pdid", ddlPDept.SelectedValue.Trim()));
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                {
                    if (ddlDepartments.SelectedValue.Trim() != "0")
                    {
                        sqlQuery += " and s.Dept = @deptCode";
                        _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim()));
                    }
                }

                //** checking payment mode
                if (ddlpaymentmode.SelectedValue != "All")
                {
                    if (ddlpaymentmode.SelectedValue == "Bank")
                    {
                        sqlQuery += " AND s.amount_bank > 0";
                    }
                    else
                    {
                        sqlQuery += " AND s.amount_cash > 0";
                    }

                }

                if (ddlreporttype.SelectedValue != "Summary")
                {
                    sqlQuery += " order by RouteCode asc";
                }
                else
                {
                    sqlQuery += " GROUP BY hd.FullName ASC";
                }


                var resultSet = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());


                if (resultSet != null)
                {
                    if (resultSet.Rows.Count == 0)
                    {
                        throw new ArgumentException("No records found");
                    }
                }
                else
                {
                    throw new ArgumentException("No records found");
                }
                /* Bar Graph */
                if (ddlExport.SelectedValue == "4")
                {
                    if (ddlreporttype.SelectedValue == "Summary")
                    {
                        ExcelExport _excelExport = new ExcelExport();
                        _excelExport.DataSource = resultSet;

                        _excelExport.ExportBarGraphToHttpResponse(Response,
                            Context,
                            "SalariesDetail",
                            new List<string> { "Sub_Department", "Salary" },
                            new List<string> { "Salary" },
                            string.Format("Salary for {0},{1}  {2}", ddlYear.SelectedValue.Trim(), ddlMonth.SelectedItem.Text.Trim(),
                            ddlCity.SelectedItem.Text.Trim()), 1000, 1000);
                    }
                }
                else if (ddlExport.SelectedValue == "1")
                {
                    ExcelExport _excelExport = new ExcelExport();
                    _excelExport.DataSource = resultSet;
                    _excelExport.AddSummary = true;
                    _excelExport.HighlightNegatives = true;
                    _excelExport.IncludeHeader = true;


                    if (ddlreporttype.SelectedValue == "Summary")
                    {

                        _excelExport.MainSheetHeaderText = "Monthly Salary Summary of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue;

                        _excelExport.MainSheetName = "SalarySummary";
                    }
                    else
                    {
                        _excelExport.EnableGrouping = true;
                        _excelExport.GroupingColumnName = "Department";
                        _excelExport.GroupingColumnPrefix = "Department :";
                        _excelExport.MainSheetHeaderText = "Monthly Salary Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue;
                        _excelExport.MainSheetName = "SalaryDetail";
                    }

                    _excelExport.ExportToHttpResponse(resultSet, Response, Context);
                }
                else
                {
                    if (ddlreporttype.SelectedValue != "Summary")
                    {
                        var flag_receipt = "";
                        if (ddlreceipt.SelectedValue == "Yes")
                        {
                            flag_receipt = @"Rpts\Monthly_salary_detail_receipt.rpt";
                        }
                        else
                        {
                            flag_receipt = @"Rpts\Monthly_salary_detail.rpt";
                        }
                        ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        flag_receipt,
                        "Monthly Salary Detail of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );
                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                        rptClass.Criteria = criteria;
                        rptClass.PrintReport();
                    }
                    else
                    {
                        ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        @"Rpts\Monthly_salary_summary.rpt",
                        "Monthly Salary Summary of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
                        "Leopards Courier Service Pvt. Ltd",
                        (Export)ddlExport.SelectedIndex,
                        Response
                        );
                        criteria += (ddlCity.SelectedItem.Text.Trim()).ToNewLine();
                        rptClass.Criteria = criteria;
                        rptClass.PrintReport();

                    }

                    //rptClass.FormulaParameters.Add("salaryDate", new DateTime(Year, Month, 1).ToString("MMMM,yyyy"));
                    //rptClass.CrystallParameters.Add("chequeNo", txtChequeNo.Text.Trim());
                    //rptClass.FormulaParameters.Add("BankName", ddlBank.SelectedItem.Text.Trim());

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
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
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
    protected void ddlreporttype_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlreporttype.SelectedValue == "Detail")
        {
            detailonly.Visible = true;
        }
        else
        {
            detailonly.Visible = false;
        }
        btnUpload.Enabled = StateHelper.user_role == "021" ? false : true;
    }

    protected void ddlPDept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}