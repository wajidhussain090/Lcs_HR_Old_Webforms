using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Text;


public partial class pay_slips : Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Pay Slips";
        DataRow dr = LCS.checkrights("004", "002", "001"); page_id = "004002001";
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
                    bindCombo(ddldept);
                    dept_CheckedChanged(null, null);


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
        try
        {
            int result = 0;
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(string.Format(@"SELECT    s.YEAR,
  s.MONTH,
  s.Emp_No,
  GetEmpCode(s.emp_no) emp_code,
  CONCAT(CONVERT(s.year,char),CONVERT(s.month,char),right(s.Emp_No,5)) voucherno,
  GetRouteCodeWithName(s.emp_no) NAME,
  GetRoutCode(s.emp_no) route,
  Dept,
  CONCAT(d.FullName,' (',hc.FullName,')') fullname,
  SalaryProcessedDate,
  BasicSalary,
  WorkedDays,
  currentsalary,
  AbsentDays,
RAbsentDays,
  Absent_amt,
  OT_Amount,
  PT_Amount,
  extra_hours,
  extra_hours_amt,
  extra_days,
  extra_days_amt,
  extra_fuel,
  extra_fuel_amt,
  extra_amount,
  Fuel_pday,
  Fuel_days,
  Fuel_Amount,
  CommAmount,
  Allowances,
  deductions,
  Loan,
  loan_balance,
  Advance,
  Tax,
  GrossPay,
  Total_Deduction,
  NetPay,
  CashPayment,
  amount_bank,
  amount_cash,
payment_mode,
  s.Comments,IFNULL(hss.status,'ORIGINAL') status FROM hr_salaryprocessed_hdr s INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO
INNER JOIN hr_department d ON d.Code=s.Dept INNER JOIN hr_city hc ON d.city_id = hc.Code LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no AND s.Year=hss.year AND s.Month=hss.month where s.year=@year and s.month=@month and s.amount_cash <> 0 AND {0} EXISTS(SELECT hrc.Emp_No FROM hr_employeeroutecode hrc WHERE hrc.Emp_No = s.EMP_NO) ", ddlempmode.SelectedValue.Trim() == "00" ? " Not " : ""));
            if (dept.Checked)
            {
                sqlQuery.Append(" and dept=@dept");
            }
            else
            {
                sqlQuery.Append(" and s.Emp_No=@Emp_No");
            }

            sqlQuery.Append(@" order by route asc;SELECT d.* FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.Year=d.Year AND h.Month=d.Month AND h.Emp_No=d.emp_no WHERE h.Year =@year
AND h.Month = @month AND  d.Description NOT IN ('COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','PMCL','Porter','INTL','Stickers-Domestic','Stickers-Local') ");
            if (dept.Checked)
            {
                sqlQuery.Append(" and h.dept=@dept");
            }
            else
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            sqlQuery.Append(@" ORDER BY d.emp_no, d.Type DESC;SELECT d.* FROM hr_salaryprocessed_dtl d INNER JOIN hr_salaryprocessed_hdr h ON h.Year=d.Year AND h.Month=d.Month AND h.Emp_No=d.emp_no WHERE h.Year =@year
AND h.Month = @month AND d.type='A' AND LEFT(d.Description,9) <> 'Allowance' ");
            if (dept.Checked)
            {
                sqlQuery.Append(" and h.dept=@dept");
            }
            else
            {
                sqlQuery.Append(" and h.Emp_No=@Emp_No");
            }
            sqlQuery.Append(" ORDER BY d.emp_no, d.Type DESC;");

            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)));
            _parameters.Add(new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)));
            if (dept.Checked)
            {
                _parameters.Add(new MySqlParameter("@dept", ddldept.SelectedValue));
            }
            else
            {
                _parameters.Add(new MySqlParameter("@emp_no", txtempcode.Text.Trim()));
            }





            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_fetchedData != null)
            {
                if (_fetchedData.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = _fetchedData.Tables[0].Copy();
                    //ReportsClass rptClass = new ReportsClass(
                    //               dt,
                    //               @"Rpts\salaryslip.rpt",
                    //               "Salary Voucher",
                    //               "Leopards Courier Service Pvt. Ltd",
                    //               (Export)ddlExport.SelectedIndex,
                    //               Response
                    //               );
                    //_fetchedData.Tables.RemoveAt(0);
                    //_fetchedData.Tables[0].TableName = "salary_detail";

                    //rptClass.SubReports = _fetchedData;
                    //rptClass.Criteria = criteria;
                    //if(ddlReceipt.SelectedValue == "1")//Without receipt
                    //{
                    //    rptClass.SuppressedSections.Add(16);                        
                    //    //rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = false;
                    //}
                    //else
                    //{
                    //    //rptClass.MainReport.ReportDefinition.Sections[1].SectionFormat.EnableNewPageAfter = true;

                    //}

                    ReportsClass rptClass = new ReportsClass(
               _fetchedData.Tables[0].Copy(),
                                       @"Rpts\salaryslip.rpt",
               "Salary Voucher",
               "Leopards Courier Service Pvt. Ltd",
               (Export)ddlExport.SelectedIndex,
               Response
               );
                    _fetchedData.Tables.RemoveAt(0);
                    _fetchedData.Tables[0].TableName = "Allownces";
                    _fetchedData.Tables[1].TableName = "Commissions";
                    rptClass.SubReports = _fetchedData;
                    rptClass.PrintReport();

                    //rptClass.PrintReport();
                    DataRow[] dr = dt.Select("status='ORIGINAL'");
                    if (dr != null)
                    {
                        if (dr.Count() > 0)
                        {
                            using (var con = DAL.GetConnection())
                            {
                                foreach (var drr in dr)
                                {
                                    int z = DAL.ExecuteNonQuery(con, CommandType.Text, "INSERT INTO hr_salaryvouchers_status VALUES ('" + ddlYear.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + drr["emp_no"].ToString() + "','DUPLICATE','" + StateHelper.userid + "',@date)", new MySqlParameter("@date", DateTime.Now));

                                }
                            }

                        }

                    }


                }
                else
                {
                    throw new ArgumentException("No Data Found.");
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message(ex.Message, true);
        }

    }




    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl);

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddldept.ID)
        {

            dt = LCS.GetDepartments(DAL.GetConnection(), true);
        }

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblvouchertype.InnerText = "Department";
        btnUpload.Text = "Export Pay Slips";
        ddldept.SelectedValue = "00";
        ddldept.Visible = true;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        rfvdept.Enabled = true;
        rfvemp.Enabled = false;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        btnUpload.Text = "Export Pay Slip";
        lblvouchertype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        ddldept.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        rfvdept.Enabled = false;
        rfvemp.Enabled = true;
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];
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
        txtempdesc.Clear();
        txtempcode.Clear();
        txtempdesc.Focus();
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
}