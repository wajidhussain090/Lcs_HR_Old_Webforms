using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;
using System.Xml.Serialization;



public partial class LoanView : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Loan View";
        DataRow dr = LCS.checkrights("004","002","009"); page_id = "004002009";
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
        if(Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {
                    departDiv.Visible = false;
                    buttonscheck();
                    bindCombo(ddlcity);
                    dept_CheckedChanged(null,null);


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
       
    protected void btnsave_Click(object sender,EventArgs e)
    {
        try
        {
            ResetPage();


            using(var con = DAL.GetConnection())
            {
                BindDepartGrid(con);
                //BindEmpGrid(con,txtempcode.Text);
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
    void BindEmpGrid(MySqlConnection con,string empNo)
    {

        StringBuilder sqlQuery = new StringBuilder();
        sqlQuery.Append(@"select LD_No, Emp_No, DisbursedDate, DeductionStartDate, DeductionInstallments, DisbursedAmount, Reason from hr_employeeloandisbursed where emp_no = @Emp_No; 

                        select DeductionDate, Emp_No, DeductionAmount, LD_No from hr_employeeloandeduction where emp_no = @Emp_No; 
                        select SalaryProcessedDate, salaryyear, salarymonth, emp_no, loan from hr_salaryprocessed_hdr  where emp_no = @Emp_No and loan > 0;");

        List<MySqlParameter> _parameters = new List<MySqlParameter>();
        _parameters.Add(new MySqlParameter("@emp_no", empNo));



        DataSet _fetchedData = DAL.ExecuteDataset(con, CommandType.Text,sqlQuery.ToString(),_parameters.ToArray());

        tblSalary.Visible = true;
        grdEarnings.DataSource = _fetchedData.Tables[0];
        grdEarnings.DataBind();

        grdAllownceDeductioin.DataSource = _fetchedData.Tables[1];
        grdAllownceDeductioin.DataBind();

        grdDeductions.DataSource = _fetchedData.Tables[2];
        grdDeductions.DataBind();
    }

    private void BindDepartGrid(MySqlConnection _connection)
    {
        string sqlQuery = @"SELECT c.FullName AS City, emp.emp_no, DATE(emp.APPOINT_DATE) AS APPOINT_DATE, emp.NAME, emp.NIC_NO, d.FullName AS Dept, 
j.fullname AS Desg, xxb.Loan, xxb.SysDed, xxb.SalDed FROM hr_employeepersonaldetail emp
INNER JOIN hr_employeedepartmentdetails ed ON emp.emp_no = ed.emp_no AND ed.todate IS NULL
INNER JOIN hr_employeejobdetails ej ON ej.emp_no = emp.emp_no AND ej.effectiveto IS NULL
INNER JOIN hr_subdepartment d ON d.`SDID` = ed.deptcode
INNER JOIN hr_jobs j ON j.code = ej.jobcode 
INNER JOIN hr_city c ON c.code = emp.p_city_code
INNER JOIN (
SELECT emp_no, SUM(Loan) AS Loan, SUM(SysDed) AS SysDed, SUM(SalDed) AS SalDed FROM (
SELECT emp_no, SUM(disbursedamount) AS Loan, 0 AS SysDed, 0 AS SalDed FROM hr_employeeloandisbursed GROUP BY emp_no UNION
SELECT emp_no, 0 AS Loan, SUM(DeductionAmount) AS SysDed, 0 AS SalDed FROM hr_employeeloandeduction GROUP BY emp_no UNION
SELECT emp_no, 0 AS Loan, 0 AS SysDed, SUM(Loan) AS SalDed FROM hr_salaryprocessed_hdr GROUP BY emp_no HAVING SUM(Loan) > 0) AS xb 
GROUP BY emp_no) 
AS xxb ON xxb.emp_no = emp.emp_no
where emp.left_date is null and emp.p_city_code = @cityID;";
        List<MySqlParameter> _list = new List<MySqlParameter>(){
        new MySqlParameter("@cityID",ddlcity.SelectedValue.Trim())        
        
        };

        var resultSet = DAL.ExecuteDataTable(_connection,CommandType.Text,sqlQuery,_list.ToArray());
        if(resultSet != null)
        {
            if(resultSet.Rows.Count > 0)
            {
                grdDepart.DataSource = resultSet;
                grdDepart.DataBind();
                departDiv.Visible = true;
            }
            else
            {
                ResetPage();
            }
        }
        else
        {
            ResetPage();
        }
    }

    private void ResetPage()
    {

        RebindGrids();
        grdDepart.DataSource = null;
        grdDepart.DataBind();

        departDiv.Visible = false;


    }
    private void RebindGrids()
    {
        grdAllownceDeductioin.DataSource = null;
        grdAllownceDeductioin.DataBind();

        grdDeductions.DataSource = null;
        grdDeductions.DataBind();

        grdEarnings.DataSource = null;
        grdEarnings.DataBind();


    }
    protected void btnreset_Click(object sender,EventArgs e)
    {
        Response.Redirect(Request.RawUrl);

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddlcity.ID)
        {
            dt = LCS.GetCities(DAL.GetConnection(), "001", StateHelper.userid, true);
        }

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void dept_CheckedChanged(object sender,EventArgs e)
    {
        lblvouchertype.InnerText = "City";
        btnUpload.Text = "View Pay Slips";
        ddlcity.SelectedValue = "00";
        ddlcity.Visible = true;
        rfvdept.Enabled = true;
    }
    protected void emp_CheckedChanged(object sender,EventArgs e)
    {
        btnUpload.Text = "View Pay Slip";
        lblvouchertype.InnerText = "Employee";
        ddlcity.Visible = false;
        rfvdept.Enabled = false;
        ResetPage();
    }
    protected void lblEmpNo_Click(object sender,EventArgs e)
    {
        try
        {
            RebindGrids();
            LinkButton empLnk = (LinkButton)sender;
            using(var con = DAL.GetConnection())
            {
                BindEmpGrid(con,empLnk.Text.Trim());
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
}
/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
[System.Xml.Serialization.XmlRootAttribute(Namespace = "",IsNullable = false)]
public partial class EmployeeSalaries
{

    private EmployeeSalariesSalaryHeaders[] salaryHeadersField;

    private EmployeeSalariesSalaryDetailsEarningsDeductions[] salaryDetailsEarningsDeductionsField;

    private EmployeeSalariesSalaryDetailsCommissions[] salaryDetailsCommissionsField;

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SalaryHeaders")]
    public EmployeeSalariesSalaryHeaders[] SalaryHeaders
    {
        get
        {
            return this.salaryHeadersField;
        }
        set
        {
            this.salaryHeadersField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SalaryDetailsEarningsDeductions")]
    public EmployeeSalariesSalaryDetailsEarningsDeductions[] SalaryDetailsEarningsDeductions
    {
        get
        {
            return this.salaryDetailsEarningsDeductionsField;
        }
        set
        {
            this.salaryDetailsEarningsDeductionsField = value;
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlElementAttribute("SalaryDetailsCommissions")]
    public EmployeeSalariesSalaryDetailsCommissions[] SalaryDetailsCommissions
    {
        get
        {
            return this.salaryDetailsCommissionsField;
        }
        set
        {
            this.salaryDetailsCommissionsField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryHeaders
{

    private ushort yEARField;

    private byte mONTHField;

    private string emp_NoField;

    private string emp_codeField;

    private string vouchernoField;

    private string nAMEField;
    private DateTime APPOINT_DATEField;

    private string Emp_WalletNumber;

    private string routeField;

    private string deptField;

    private string fullnameField;

    private System.DateTime salaryProcessedDateField;

    private decimal basicSalaryField;

    private byte workedDaysField;

    private decimal currentsalaryField;

    private byte absentDaysField;

    private byte rAbsentDaysField;

    private decimal absent_amtField;

    private decimal oT_AmountField;

    private decimal pT_AmountField;

    private decimal extra_hoursField;

    private decimal extra_hours_amtField;

    private decimal extra_daysField;

    private decimal extra_days_amtField;

    private decimal extra_fuelField;

    private decimal extra_fuel_amtField;

    private decimal extra_amountField;

    private decimal fuel_pdayField;

    private byte fuel_daysField;

    private decimal fuel_AmountField;

    private decimal commAmountField;

    private decimal allowancesField;

    private decimal deductionsField;

    private decimal loanField;

    private decimal loan_balanceField;

    private decimal advanceField;

    private decimal taxField;

    private decimal grossPayField;

    private decimal total_DeductionField;

    private decimal netPayField;

    private decimal cashPaymentField;

    private decimal amount_bankField;

    private decimal amount_cashField;

    private string payment_modeField;

    private string commentsField;

    private string statusField;

    /// <remarks/>
    public ushort YEAR
    {
        get
        {
            return this.yEARField;
        }
        set
        {
            this.yEARField = value;
        }
    }

    /// <remarks/>
    public byte SalaryMONTH
    {
        get
        {
            return this.mONTHField;
        }
        set
        {
            this.mONTHField = value;
        }
    }

    /// <remarks/>
    public string Emp_No
    {
        get
        {
            return this.emp_NoField;
        }
        set
        {
            this.emp_NoField = value;
        }
    }

    /// <remarks/>
    public string emp_code
    {
        get
        {
            return this.emp_codeField;
        }
        set
        {
            this.emp_codeField = value;
        }
    }

    /// <remarks/>
    public string voucherno
    {
        get
        {
            return this.vouchernoField;
        }
        set
        {
            this.vouchernoField = value;
        }
    }
    public string WalletNumber
    {
        get
        {
            return this.Emp_WalletNumber;
        }
        set
        {
            this.Emp_WalletNumber = value;
        }
    }

    /// <remarks/>
    public string NAME
    {
        get
        {
            return this.nAMEField;
        }
        set
        {
            this.nAMEField = value;
        }
    }


    public DateTime APPOINT_DATE
    {
        get
        {
            return APPOINT_DATEField;
        }
        set
        {
            APPOINT_DATEField = value;
        }
    }


    /// <remarks/>
    public string route
    {
        get
        {
            return this.routeField;
        }
        set
        {
            this.routeField = value;
        }
    }

    /// <remarks/>
    public string Dept
    {
        get
        {
            return this.deptField;
        }
        set
        {
            this.deptField = value;
        }
    }

    /// <remarks/>
    public string fullname
    {
        get
        {
            return this.fullnameField;
        }
        set
        {
            this.fullnameField = value;
        }
    }

    /// <remarks/>
    public System.DateTime SalaryProcessedDate
    {
        get
        {
            return this.salaryProcessedDateField;
        }
        set
        {
            this.salaryProcessedDateField = value;
        }
    }

    /// <remarks/>
    public decimal BasicSalary
    {
        get
        {
            return this.basicSalaryField;
        }
        set
        {
            this.basicSalaryField = value;
        }
    }

    /// <remarks/>
    public byte WorkedDays
    {
        get
        {
            return this.workedDaysField;
        }
        set
        {
            this.workedDaysField = value;
        }
    }

    /// <remarks/>
    public decimal currentsalary
    {
        get
        {
            return this.currentsalaryField;
        }
        set
        {
            this.currentsalaryField = value;
        }
    }

    /// <remarks/>
    public byte AbsentDays
    {
        get
        {
            return this.absentDaysField;
        }
        set
        {
            this.absentDaysField = value;
        }
    }

    /// <remarks/>
    public byte RAbsentDays
    {
        get
        {
            return this.rAbsentDaysField;
        }
        set
        {
            this.rAbsentDaysField = value;
        }
    }

    /// <remarks/>
    public decimal Absent_amt
    {
        get
        {
            return this.absent_amtField;
        }
        set
        {
            this.absent_amtField = value;
        }
    }

    /// <remarks/>
    public decimal OT_Amount
    {
        get
        {
            return this.oT_AmountField;
        }
        set
        {
            this.oT_AmountField = value;
        }
    }

    /// <remarks/>
    public decimal PT_Amount
    {
        get
        {
            return this.pT_AmountField;
        }
        set
        {
            this.pT_AmountField = value;
        }
    }

    /// <remarks/>
    public decimal extra_hours
    {
        get
        {
            return this.extra_hoursField;
        }
        set
        {
            this.extra_hoursField = value;
        }
    }

    /// <remarks/>
    public decimal extra_hours_amt
    {
        get
        {
            return this.extra_hours_amtField;
        }
        set
        {
            this.extra_hours_amtField = value;
        }
    }

    /// <remarks/>
    public decimal extra_days
    {
        get
        {
            return this.extra_daysField;
        }
        set
        {
            this.extra_daysField = value;
        }
    }

    /// <remarks/>
    public decimal extra_days_amt
    {
        get
        {
            return this.extra_days_amtField;
        }
        set
        {
            this.extra_days_amtField = value;
        }
    }

    /// <remarks/>
    public decimal extra_fuel
    {
        get
        {
            return this.extra_fuelField;
        }
        set
        {
            this.extra_fuelField = value;
        }
    }

    /// <remarks/>
    public decimal extra_fuel_amt
    {
        get
        {
            return this.extra_fuel_amtField;
        }
        set
        {
            this.extra_fuel_amtField = value;
        }
    }

    /// <remarks/>
    public decimal extra_amount
    {
        get
        {
            return this.extra_amountField;
        }
        set
        {
            this.extra_amountField = value;
        }
    }

    /// <remarks/>
    public decimal Fuel_pday
    {
        get
        {
            return this.fuel_pdayField;
        }
        set
        {
            this.fuel_pdayField = value;
        }
    }

    /// <remarks/>
    public byte Fuel_days
    {
        get
        {
            return this.fuel_daysField;
        }
        set
        {
            this.fuel_daysField = value;
        }
    }

    /// <remarks/>
    public decimal Fuel_Amount
    {
        get
        {
            return this.fuel_AmountField;
        }
        set
        {
            this.fuel_AmountField = value;
        }
    }

    /// <remarks/>
    public decimal CommAmount
    {
        get
        {
            return this.commAmountField;
        }
        set
        {
            this.commAmountField = value;
        }
    }

    /// <remarks/>
    public decimal Allowances
    {
        get
        {
            return this.allowancesField;
        }
        set
        {
            this.allowancesField = value;
        }
    }

    /// <remarks/>
    public decimal deductions
    {
        get
        {
            return this.deductionsField;
        }
        set
        {
            this.deductionsField = value;
        }
    }

    /// <remarks/>
    public decimal Loan
    {
        get
        {
            return this.loanField;
        }
        set
        {
            this.loanField = value;
        }
    }

    /// <remarks/>
    public decimal loan_balance
    {
        get
        {
            return this.loan_balanceField;
        }
        set
        {
            this.loan_balanceField = value;
        }
    }

    /// <remarks/>
    public decimal Advance
    {
        get
        {
            return this.advanceField;
        }
        set
        {
            this.advanceField = value;
        }
    }

    /// <remarks/>
    public decimal Tax
    {
        get
        {
            return this.taxField;
        }
        set
        {
            this.taxField = value;
        }
    }

    /// <remarks/>
    public decimal GrossPay
    {
        get
        {
            return this.grossPayField;
        }
        set
        {
            this.grossPayField = value;
        }
    }

    /// <remarks/>
    public decimal Total_Deduction
    {
        get
        {
            return this.total_DeductionField;
        }
        set
        {
            this.total_DeductionField = value;
        }
    }

    /// <remarks/>
    public decimal NetPay
    {
        get
        {
            return this.netPayField;
        }
        set
        {
            this.netPayField = value;
        }
    }

    /// <remarks/>
    public decimal CashPayment
    {
        get
        {
            return this.cashPaymentField;
        }
        set
        {
            this.cashPaymentField = value;
        }
    }

    /// <remarks/>
    public decimal amount_bank
    {
        get
        {
            return this.amount_bankField;
        }
        set
        {
            this.amount_bankField = value;
        }
    }

    /// <remarks/>
    public decimal amount_cash
    {
        get
        {
            return this.amount_cashField;
        }
        set
        {
            this.amount_cashField = value;
        }
    }

    /// <remarks/>
    public string payment_mode
    {
        get
        {
            return this.payment_modeField;
        }
        set
        {
            this.payment_modeField = value;
        }
    }

    /// <remarks/>
    public string Comments
    {
        get
        {
            return this.commentsField;
        }
        set
        {
            this.commentsField = value;
        }
    }

    /// <remarks/>
    public string status
    {
        get
        {
            return this.statusField;
        }
        set
        {
            this.statusField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryDetailsEarningsDeductions
{

    private ushort yearField;

    private byte monthField;

    private string emp_noField;

    private string descriptionField;

    private decimal amountField;

    private string deduction_TypeField;

    private string typeField;

    /// <remarks/>
    public ushort Year
    {
        get
        {
            return this.yearField;
        }
        set
        {
            this.yearField = value;
        }
    }

    /// <remarks/>
    public byte Month
    {
        get
        {
            return this.monthField;
        }
        set
        {
            this.monthField = value;
        }
    }

    /// <remarks/>
    public string emp_no
    {
        get
        {
            return this.emp_noField;
        }
        set
        {
            this.emp_noField = value;
        }
    }

    /// <remarks/>
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    public string Deduction_Type
    {
        get
        {
            return this.deduction_TypeField;
        }
        set
        {
            this.deduction_TypeField = value;
        }
    }

    /// <remarks/>
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }
}

/// <remarks/>
[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
public partial class EmployeeSalariesSalaryDetailsCommissions
{

    private ushort yearField;

    private byte monthField;

    private string emp_noField;

    private string descriptionField;

    private decimal amountField;

    private string typeField;

    /// <remarks/>
    public ushort Year
    {
        get
        {
            return this.yearField;
        }
        set
        {
            this.yearField = value;
        }
    }

    /// <remarks/>
    public byte Month
    {
        get
        {
            return this.monthField;
        }
        set
        {
            this.monthField = value;
        }
    }

    /// <remarks/>
    public string emp_no
    {
        get
        {
            return this.emp_noField;
        }
        set
        {
            this.emp_noField = value;
        }
    }

    /// <remarks/>
    public string Description
    {
        get
        {
            return this.descriptionField;
        }
        set
        {
            this.descriptionField = value;
        }
    }

    /// <remarks/>
    public decimal Amount
    {
        get
        {
            return this.amountField;
        }
        set
        {
            this.amountField = value;
        }
    }

    /// <remarks/>
    public string type
    {
        get
        {
            return this.typeField;
        }
        set
        {
            this.typeField = value;
        }
    }
}






