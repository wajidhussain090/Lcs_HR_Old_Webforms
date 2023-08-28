using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.Services;
using AjaxControlToolkit;


public partial class Salaries_summary_acc : Page
{

    int Year;
    int Month;


    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Monthly Salaries Summary Accounts";
        DataRow dr = LCS.checkrights("004", "002", "007"); page_id = "004002007";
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
            Response.Redirect(redirectPath,true);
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
            Year = int.Parse(ddlYear.SelectedValue);
            Month = int.Parse(ddlMonth.SelectedValue);

            string sqlQuery = "";
            //GetRouteCodeWithName(s.emp_no) Name,
            // If detaill report
            if (ddlreporttype.SelectedValue == "1")
            {
                sqlQuery = @"SELECT
GetEmpCode(s.Emp_No) empcode, 
GetRouteCodeWithName(S.emp_no) NAME,
GetRoutCode(s.emp_no) route,
pd.PDNAME Department,
hd.FullName sub_dept,
-- s.WorkedDays,
(BasicSalary+s.CashPayment)-s.Absent_amt salary, 
OT_Amount OT,
PT_Amount PT,
extra_hours_amt ex_Hrs,
extra_days_amt ex_dys,
extra_fuel_amt ex_fl,
Extra_amount ex_amt,
CommAmount Comm,
Allowances allow,
Fuel_Amount fuel,
(BasicSalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount)-s.Absent_amt Gross,
Tax,
Loan Loan,
Advance Adv,
IFNULL((SELECT  IFNULL(SUM(hsd.Amount),0) FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='MH' GROUP BY hsd.emp_no),0) MH,
IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='LT' GROUP BY hsd.emp_no),0) Late,
IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='SP' GROUP BY hsd.emp_no),0) SP,
IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='PF' GROUP BY hsd.emp_no),0) others,
(s.Loan+s.Advance+s.Tax+s.deductions) tot_ded,
-- ((BasicSalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount) - (Tax+Absent_amt+deductions+Loan+Advance) )NetPay
s.NetPay
FROM hr_salaryprocessed_hdr s 
INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
INNER JOIN hr_subdepartment hd ON hd.sdid = s.Dept
INNER JOIN hr_parentdepartment pd ON pd.pdid=hd.parentID
WHERE SalaryYear = @year AND SalaryMonth = @month AND he.p_city_code=@cityID";
            }
            else
            {
                sqlQuery = @"SELECT
 pd.`PDName` Department,
 hd.FullName sub_dept,
 -- s.WorkedDays,
SUM((BasicSalary+s.CashPayment)-s.Absent_amt) salary, 
SUM(OT_Amount) OT,
SUM(PT_Amount) PT,
SUM(extra_hours_amt) ex_Hrs,
SUM(extra_days_amt) ex_dys,
SUM(extra_fuel_amt) ex_fl,
SUM(Extra_amount) ex_amt,
SUM(CommAmount) Comm,
SUM(Allowances) allow,
SUM(Fuel_Amount) fuel,
SUM((BasicSalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount)-s.Absent_amt) Gross,
SUM(Tax) tax,
SUM(Loan) Loan,
SUM(Advance) Adv,
SUM(IFNULL((SELECT  IFNULL(SUM(hsd.Amount),0) FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='MH' GROUP BY hsd.emp_no),0)) MH,
SUM(IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='LT' GROUP BY hsd.emp_no),0)) Late,
SUM(IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='SP' GROUP BY hsd.emp_no),0)) SP,
SUM(IFNULL((SELECT IFNULL(SUM(hsd.Amount),0)  FROM hr_salaryprocessed_dtl hsd WHERE hsd.SalaryYear=@year AND hsd.SalaryMonth=@month AND hsd.type='D' AND hsd.EMP_NO=s.Emp_No AND hsd.Deduction_Type='PF' GROUP BY hsd.emp_no),0)) others,
SUM((s.Loan+s.Advance+s.Tax+s.deductions)) tot_ded,
 -- ((BasicSalary+s.CashPayment+OT_Amount+PT_Amount+extra_hours_amt+extra_days_amt+extra_fuel_amt+Extra_amount+CommAmount+Allowances+Fuel_Amount) - (Tax+Absent_amt+deductions+Loan+Advance) )NetPay
SUM(s.NetPay) Netpay
FROM hr_salaryprocessed_hdr s INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
      INNER JOIN hr_subdepartment hd ON s.Dept = hd.`SDID`
      INNER JOIN hr_parentdepartment pd ON pd.`PDID`=hd.`ParentID`
WHERE SalaryYear = @year AND SalaryMonth = @month AND he.`P_CITY_CODE`=@cityID";
            }
            // NOT IN ('MH','LT','SP')
            List<MySqlParameter> _params = new List<MySqlParameter>();
            using (var con = DAL.GetConnection())
            {
                _params.Add(new MySqlParameter("@year", Year));
                _params.Add(new MySqlParameter("@month", Month));
                _params.Add(new MySqlParameter("@cityID", ddlCity.SelectedValue.Trim()));

                if(!string.IsNullOrEmpty(ddlPdept.SelectedValue) && ddlPdept.SelectedValue !="0")
                {
                    sqlQuery += " and pd.`PDID` = @pdid";
                    _params.Add(new MySqlParameter("@pdid", ddlPdept.SelectedValue.Trim()));
                }

                if (!string.IsNullOrEmpty(ddlDepartments.SelectedValue))
                {
                    if (ddlDepartments.SelectedValue.Trim() != "0")
                    {

                        sqlQuery += " and s.Dept = @deptCode";
                        _params.Add(new MySqlParameter("@deptCode", ddlDepartments.SelectedValue.Trim()));
                    }
                }
                if (ddlreporttype.SelectedValue == "1")
                {
                    sqlQuery += " order by empcode asc";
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
                if (ddlExport.SelectedValue != "1")
                {
                    if (ddlreporttype.SelectedValue == "1")
                    {
                        ReportsClass rptClass = new ReportsClass(
                        resultSet,
                        @"Rpts\Accounts_salary_detail.rpt",
                        "Salary Summary of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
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
                        @"Rpts\Accounts_salary_summary.rpt",
                        "Salary Summary of " + ddlMonth.SelectedItem.Text + ", " + ddlYear.SelectedValue,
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
                else
                {
                    LCS.ExportToExcel(resultSet, Response, "Salaries Detail", Context, "sub_dept", "");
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

            ddlPdept.DataTextField = "PDName";
            ddlPdept.DataValueField = "PDID";
            ddlPdept.DataSource = ParentDeptList;
            ddlPdept.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPdept.SelectedValue.Trim()), true);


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
        string sqlQuery = @"SELECT d.Code,d.fullname DeptName FROM hr_department d INNER JOIN hr_city c ON d.city_id=c.code where d.city_id in (" + StateHelper.usercities + ") and d.city_id=@cityID";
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


    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}