using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Configuration;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using System.Configuration;

public partial class BulkAttendance : Page
{
    private List<int> _HolidaysCityWise;
    DataSet Ds = new DataSet();
    DataSet DsDifference = new DataSet();
    DateTime salarydate = new DateTime();
    DataTable fuel_prices = new DataTable();
    DataTable dt_allowance_ded = new DataTable();
    DataTable commission_rate = new DataTable();
    DataTable tax_slabs = new DataTable();
    DataTable dt = new DataTable();

    string qry = "";
    string Department = "";
    string Emp_code = string.Empty;
    int workeddays = 0;
    int absents = 0;
    int Rule_absents = 0;
    decimal basicsalary = 0;
    decimal currentsalary = 0;
    decimal absentamount = 0;
    decimal cashamount = 0;
    decimal tax_deduct_on = 0;
    decimal fuelperday = 0;
    decimal fuelamount = 0;
    int totalfueldays = 0;
    int fueldays = 0;
    int dom_cash = 0;
    int dom_credit = 0;
    int local_cash = 0;
    int local_credit = 0;
    int dld = 0;
    int pmcl = 0;
    int INTL = 0;
    int porter = 0;
    int cod = 0;
    decimal PartTime = 0;
    decimal commamount = 0;
    decimal grosspay = 0;
    decimal extra_days = 0;
    decimal extra_days_amt = 0;
    decimal extra_hours = 0;
    decimal extra_hours_amt = 0;
    decimal extra_fuel = 0;
    decimal extra_fuel_amt = 0;
    decimal extra_amount = 0;
    TimeSpan shifthours = new TimeSpan();
    decimal allowance = 0;
    decimal deduction = 0;
    decimal total_deductions = 0;
    decimal loan = 0;
    decimal loan_balance = 0;
    decimal Advance_salary = 0;
    decimal tax = 0;
    decimal Amount_bank = 0;
    decimal amount_cash = 0;
    int _loancode = 0;
    string _loanDeductionCode = "";
    string paymentmode = "";
    bool fixed_extra_days = false;
    int fixed_extra_days_value = 0;
    int station = 0;
    int user_id = 0;
    string page_id = "";

    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee wise Attendance Adjustment";
        DataRow dr = LCS.checkrights("003", "003", "003"); page_id = "003003003";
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
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
        }
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    GetData();
                    buttonscheck();
                    BindCityCombo();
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
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        string msg = string.Empty;
        try
        {
            int result = 0;
            using (var con = DAL.GetConnection())
            {
                foreach (ListItem item in cblemps.Items)
                {
                    if (item.Selected)
                    {
                        adjustAbsent(item.Value);
                    }
                }
                cblemps.ClearSelection();
                /*if (!string.IsNullOrEmpty(msg))
                    message(msg, false);
                else
                    message(result + " Records Inserted.", false);*/
            }
        }
        catch (ArgumentException ex)
        {
            ErrorLogger.LogError(ex);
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
    private void BindCityCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
            if (cities != null)
            {
                dropDownCity.DataTextField = "FullName";
                dropDownCity.DataValueField = "Code";
                dropDownCity.DataSource = cities;
                dropDownCity.DataBind();
            }
        }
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
    protected void dropDownCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (dropDownCity.SelectedValue == "00")
        {
            rowDept.Visible = false;
            rowDept.Visible = false;

        }
        else
        {
            rowDept.Visible = true;
            rowpDept.Visible = true;
            BindParentDept();


        }
    }

    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = DAL.ExecuteDataTable(con, CommandType.Text, " SELECT PDID, PDName FROM hr_parentdepartment ");

            DataRow row = ParentDeptList.NewRow();

            row[1] = "Select Department";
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

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlPdept.SelectedValue.Trim()), true," Select Sub Depart");


            ddlDepartment.DataTextField = "FullName";
            ddlDepartment.DataValueField = "SDID";
            ddlDepartment.DataSource = SubDeptList;
            ddlDepartment.DataBind();


        }
    }

    //private void BindDepartmentCombo(string cityId)
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_department where city_id = '" + cityId + "' order by FullName asc");
    //        if (dt != null && dt.Rows.Count > 0)
    //        {
    //            DataRow dr = dt.NewRow();
    //            dr["FullName"] = "Please Select Department";
    //            dr["CODE"] = "0";
    //            dt.Rows.InsertAt(dr, 0);
    //            ddlDepartment.DataTextField = "FullName";
    //            ddlDepartment.DataValueField = "CODE";
    //            ddlDepartment.DataSource = dt;
    //            ddlDepartment.DataBind();

    //            rowDept.Visible = true;
    //        }
    //        else
    //        {
    //            rowDept.Visible = false;
    //        }
    //    }
    //}
    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlDepartment.SelectedValue == "0")
        {
            rowEmp.Visible = false;
        }
        else
        {
            chkHeaderAll.Checked = false;
            cblemps.Items.Clear();
            /*string _query = @"select empDetail.EMP_NO,concat(empDetail.NAME,'-',empDetail.EMP_NO) from hr_employeepersonaldetail empDetail
                             inner join hr_employeedepartmentdetails empDept on empDept.Emp_No = empDetail.emp_no
                             where  empDept.DeptCode = '" + ddlDepartment.SelectedValue + @"' and empDetail.generate_salary = 'Y'
                             order by empDetail.EMP_NO";*/

            string _query = @"SELECT empDetail.EMP_NO,CONCAT(empDetail.NAME,'-',empDetail.EMP_NO) FROM hr_employeepersonaldetail empDetail
INNER JOIN hr_employeedepartmentdetails empDept ON empDept.Emp_No = empDetail.emp_no
INNER JOIN hr_subdepartment sd ON sd.`SDID`=empDept.`DeptCode`
WHERE  empDept.DeptCode = '" + ddlDepartment.SelectedValue + @"' AND empDetail.left_date IS NULL AND empDept.ToDate IS NULL
AND empDetail.`P_CITY_CODE`='"+ dropDownCity.SelectedValue + "' ORDER BY empDetail.EMP_NO";
            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, _query);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    cblemps.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

                }
                cblemps.DataBind();
                rowEmp.Visible = true;
            }
            else
            {
                rowEmp.Visible = false;
            }
        }
    }

    protected void adjustAbsent(string emp_no)
    {
        string query = string.Empty;
        query = "SELECT P_CITY_CODE FROM lcs_hr.hr_employeepersonaldetail where EMP_NO = " + Session["userid"];
        using (var con = DAL.GetConnection())
        {
            var cityid = (string)DAL.ExecuteScalar(con, CommandType.Text, query);

            List<MySqlParameter> _mySqlparams1 = new List<MySqlParameter>()
                { 
                new MySqlParameter("pYear",ddlYear.SelectedValue),
                new MySqlParameter("pMonth",ddlMonth.SelectedValue),
                new MySqlParameter("pCityCode",cityid),
                new MySqlParameter("pEmpNo",emp_no)
                };
            try
            {
                var records = DAL.ExecuteNonQuery(DAL.GetConnection(), CommandType.StoredProcedure, "sp_BulkAtAdjustment", _mySqlparams1.ToArray());
                message(records + " Record Inserted.", false);
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Error in Inserting Data.", true);
            }
        }
    }

    protected void ddlPdept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
    }
}