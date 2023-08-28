using AjaxControlToolkit;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Transaction_DeathCompensation : System.Web.UI.Page
{
    #region DataMember
    string page_id = "";
    #endregion
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Death Compensation";
        DataRow dr = LCS.checkrights("003", "003", "011"); page_id = "003003011";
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
                   // buttonscheck();
                    //BindCityCombo();

                  
                        if (StateHelper.Insert == "1")
                        {
                            btnProcess.Enabled = true;
                        }
                    else
                    {
                        btnProcess.Enabled = false;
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
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx", Request);
            Session.Abandon();
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }

    #region HelperMethods
    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
    }
    //private void BindCityCombo()
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        var cities = LCS.GetCities(_connection, "001", StateHelper.userid, true);
    //        if (cities != null)
    //        {
    //            dropDownCity.DataTextField = "FullName";
    //            dropDownCity.DataValueField = "Code";
    //            dropDownCity.DataSource = cities;
    //            dropDownCity.DataBind();
    //        }
    //    }
    //}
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

    DataSet Ds = new DataSet();
    decimal basicsalary = 0;
    DateTime salarydate = new DateTime();
    decimal tax_deduct_on = 0;
    string paymentmode = "";
    decimal currentsalary = 0;
    decimal grosspay = 0;
    decimal amount_cash = 0;
    decimal loan = 0;
    decimal loan_balance = 0;
    int _loancode = 0;
    string _loanDeductionCode = "";
    decimal Advance_salary = 0;
    int station = 0;
    int location = 0;
    decimal total_deductions = 0;
    private DataSet ProcessRecords(MySqlConnection con, DataRow dr)
    {
        try
        {

       
            #region  Bugy
            Ds = LCS.GetDataTableSchema(con, "hr_salaryprocessed_hdr", "hr_salaryprocessed_dtl");
            var emp_no = dr["Emp_No"].ToString();
            var appointment_date = Convert.ToDateTime(dr["app_date"].ToString());
            var dept = dr["DeptCode"].ToString();
            salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));
            basicsalary = LCS.GetCurrentSalary(con, emp_no, salarydate, out tax_deduct_on, out paymentmode);
            currentsalary = basicsalary;
            grosspay = basicsalary;
            amount_cash = basicsalary;
            //change here
            ProcessLoan(con, emp_no);
            ProcessAdvanceSalary(con, emp_no);
            station = getUserStation();
            location = GetBranchLocation();
           

            //**** Calculate Total Deductions ****/
   

            total_deductions += loan;
            total_deductions += Advance_salary;



            var CurrentFlag = "";
                if (paymentmode == "C")
                {
                    CurrentFlag = "Cash";
                }
                else if (paymentmode == "Q")
                {
                    CurrentFlag = "Cheuqe";
                    paymentmode = "B";
                }
                else
                {
                    CurrentFlag = "Bank";
                }


                DataRow row = Ds.Tables[0].NewRow();

                row["SalaryYear"] = ddlYear.SelectedValue;
                row["SalaryMonth"] = ddlMonth.SelectedValue;
                row["Emp_No"] = emp_no;
                row["Dept"] = dept;
                row["SalaryProcessedDate"] = DateTime.Now;
                row["BasicSalary"] = basicsalary;
                row["WorkedDays"] = 0;
              
                row["currentsalary"] = currentsalary;
                row["AbsentDays"] = 0;
                row["RAbsentDays"] = 0;
                row["Absent_amt"] = 0;
                row["OT_Amount"] = "0";
                row["PT_Amount"] = 0;
                row["extra_hours"] = 0;
                row["extra_hours_amt"] = 0;
                row["extra_days"] = 0;
                row["extra_days_amt"] = 0;
                row["extra_fuel"] = 0;
                row["extra_fuel_amt"] = 0;
                row["extra_amount"] = 0;
                row["Fuel_days"] = 0; 
                row["Fuel_pday"] = 0;
                row["Fuel_Amount"] = 0;
                row["CommAmount"] = 0;
                row["Allowances"] = 0;
                row["Deductions"] = 0;
                row["Loan"] = loan;
                row["Loan_balance"] = loan_balance;
                row["Advance"] = Advance_salary;
                row["Tax"] = 0;
                row["GrossPay"] = grosspay;
                row["Total_Deduction"] = total_deductions;
                row["NetPay"] = Math.Round(grosspay - total_deductions);
                row["CashPayment"] = 0;
                row["amount_bank"] = 0;
                row["amount_cash"] = amount_cash;
                row["Payment_mode"] = CurrentFlag;
                row["Comments"] = "Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue;
                row["CreatedBy"] = StateHelper.userid;
                row["Created_Date"] = DateTime.Now;
                row["UpdatedBy"] = StateHelper.userid;
                row["Updated_Date"] = DateTime.Now;
                row["Type"] = paymentmode;
                row["createdStation"] = station;
                row["CreatedLocation"] = location;
                //additional columns
                row["IsPrint"] = 0;
                row["IsPaid"] = 0;
                row["IsViewable"] = 0;
                row["IsProcessed"] = 0;
                row["error"] = DBNull.Value;
                row["isShiftedtoarrears"] = 0;
                row["Arrears"] = DBNull.Value;
                row["dupCount"] = 0;
                row["IsReverse"] = 0;
                row["Pvtype"] = DBNull.Value;
                row["IsReprocessed"] = 0;

                row["IsCPVMade"] = 0;
                row["IsBPVMade"] = 0;
                row["CPVCount"] = 0;

                Ds.Tables[0].Rows.Add(row);

           

            #endregion
      
       
        return Ds;
        }
        catch 
        {
            throw new ArgumentException("Error");
        }
    }
    private void DeleteRecords(MySqlConnection con, DataRow dr)
    {
        string query = string.Empty;
        var empNo = dr["Emp_No"].ToString();

        query = "DELETE FROM hr_salaryprocessed_dtl WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no = @EmpNo;";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@EmpNo", empNo));

        query = " DELETE h FROM  hr_salaryprocessed_hdr h WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no = @EmpNo";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@EmpNo", empNo));

        query = @"DELETE a FROM hr_employeeloandeduction a WHERE  a.emp_no  = @EmpNo AND a.comments=@comments; ";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@EmpNo", empNo));

    }
    private async Task<int> MasterDetailEntry(DataSet ds, MySqlConnection con)
    {

        // List<string> csvFiles = new List<string>();
        int result = 0;

        try
        {

            foreach (DataTable _dataTable in ds.Tables)
            {
                var trans = await con.BeginTransactionAsync();
              
                try
                {



                    if (_dataTable.TableName == "hr_salaryprocessed_hdr" && _dataTable.Rows.Count > 0)
                    {

                        List<SalaryProcessHeader> objSalaryHeader = new List<SalaryProcessHeader>();
                        objSalaryHeader = (from DataRow dr in _dataTable.Rows
                                           select new SalaryProcessHeader()
                                           {

                                               SalaryYear = Convert.ToInt32(dr["SalaryYear"]),
                                               SalaryMonth = Convert.ToInt32(dr["SalaryMonth"]),
                                               Emp_No = dr["Emp_No"].ToString(),
                                               Dept = dr["Dept"].ToString(),
                                               BasicSalary = Convert.ToDecimal(dr["BasicSalary"]),
                                               WorkedDays = Convert.ToInt32(dr["WorkedDays"]),
                                               currentsalary = Convert.ToDecimal(dr["currentsalary"]),
                                               AbsentDays = Convert.ToInt32(dr["AbsentDays"]),
                                               RAbsentDays = Convert.ToInt32(dr["RAbsentDays"]),
                                               Absent_amt = Convert.ToDecimal(dr["Absent_amt"]),
                                               OT_Amount = Convert.ToDecimal(dr["OT_Amount"]),
                                               PT_Amount = Convert.ToDecimal(dr["PT_Amount"]),
                                               extra_hours = Convert.ToDecimal(dr["extra_hours"]),
                                               extra_hours_amt = Convert.ToDecimal(dr["extra_hours_amt"]),
                                               extra_days = Convert.ToDecimal(dr["extra_days"]),
                                               extra_days_amt = Convert.ToDecimal(dr["extra_days_amt"]),
                                               extra_fuel = Convert.ToDecimal(dr["extra_fuel"]),
                                               extra_fuel_amt = Convert.ToDecimal(dr["extra_fuel_amt"]),
                                               Extra_amount = Convert.ToDecimal(dr["Extra_amount"]),
                                               Fuel_pday = Convert.ToDecimal(dr["Fuel_pday"]),
                                               Fuel_days = Convert.ToInt32(dr["Fuel_days"]),
                                               Fuel_Amount = Convert.ToDecimal(dr["Fuel_Amount"]),
                                               CommAmount = Convert.ToDecimal(dr["CommAmount"]),
                                               Allowances = Convert.ToDecimal(dr["Allowances"]),
                                               deductions = Convert.ToDecimal(dr["deductions"]),
                                               Loan = Convert.ToDecimal(dr["Loan"]),
                                               loan_balance = Convert.ToDecimal(dr["loan_balance"]),
                                               Advance = Convert.ToDecimal(dr["Advance"]),
                                               Tax = Convert.ToDecimal(dr["Tax"]),
                                               GrossPay = Convert.ToDecimal(dr["GrossPay"]),
                                               Total_Deduction = Convert.ToDecimal(dr["Total_Deduction"]),
                                               NetPay = Convert.ToDecimal(dr["NetPay"]),
                                               CashPayment = Convert.ToDecimal(dr["CashPayment"]),
                                               amount_bank = Convert.ToDecimal(dr["amount_bank"]),
                                               amount_cash = Convert.ToDecimal(dr["amount_cash"]),
                                               Payment_Mode = dr["Payment_Mode"].ToString(),
                                               Comments = dr["Comments"].ToString(),
                                               createdStation = Convert.ToInt32(dr["createdStation"]),
                                               CreatedLocation = Convert.ToInt32(dr["CreatedLocation"]),
                                               Type = dr["Type"].ToString(),

                                           }).ToList();
                        string query = string.Empty;

                        query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_salaryprocessed_hdr` (SalaryYear, SalaryMonth, Emp_No, Dept, SalaryProcessedDate, BasicSalary, WorkedDays, 
currentsalary, AbsentDays, RAbsentDays, Absent_amt, OT_Amount, PT_Amount, extra_hours, extra_hours_amt, extra_days, 
extra_days_amt, extra_fuel, extra_fuel_amt, Extra_amount, Fuel_pday, Fuel_days, Fuel_Amount, CommAmount, Allowances, 
deductions, Loan, loan_balance, Advance, Tax, GrossPay, Total_Deduction, NetPay, CashPayment, amount_bank, amount_cash, 
Payment_Mode, Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date,  createdStation, CreatedLocation,Type)


VALUES(@year, @month,@emp_No,@dept,@salaryPDate,@basicSalary, @workedDays , @Currentsalary,@absentDays,@rAbsentDays,@absent_amt,
@oT_Amount,@pT_Amount,@extra_hours, @extra_hours_amt,@extra_days, @extra_days_amt,@extra_fuel,@extra_fuel_amt, @extra_amount, 
 @fuel_pday,@fuel_days,@fuel_Amount,@commAmount ,@allowances,@deductions, @loan , @loan_balance, @advance ,  @tax, 
@grossPay,@total_Deduction,@netPay,@cashPayment ,@amount_bank , @amount_cash,@Payment_Mode ,  @comments ,@createdBy, @createdDate,
@updatedBy,@updatedDate,@createdStation, @createdLocation,@type)"
            );
                        result = await con.ExecuteAsync(query, objSalaryHeader.Select(x => new
                        {
                            @year = x.SalaryYear,
                            @month = x.SalaryMonth,
                            @emp_No = x.Emp_No,
                            @dept = x.Dept,
                            @salaryPDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            @basicSalary = x.BasicSalary,
                            @workedDays = x.WorkedDays,
                            @Currentsalary = x.currentsalary,
                            @absentDays = x.AbsentDays,
                            @rAbsentDays = x.RAbsentDays,
                            @absent_amt = x.Absent_amt,
                            @oT_Amount = x.OT_Amount,
                            @pT_Amount = x.PT_Amount,
                            @extra_hours = x.extra_hours,
                            @extra_hours_amt = x.extra_hours_amt,
                            @extra_days = x.extra_days,
                            @extra_days_amt = x.extra_days_amt,
                            @extra_fuel = x.extra_fuel,
                            @extra_fuel_amt = x.extra_fuel_amt,
                            @extra_amount = x.Extra_amount,
                            @fuel_pday = x.Fuel_pday,
                            @fuel_days = x.Fuel_days,
                            @fuel_Amount = x.Fuel_Amount,
                            @commAmount = x.CommAmount,
                            @allowances = x.Allowances,
                            @deductions = x.deductions,
                            @loan = x.Loan,
                            @loan_balance = x.loan_balance,
                            @advance = x.Advance,
                            @tax = x.Tax,
                            @grossPay = x.GrossPay,
                            @total_Deduction = x.Total_Deduction,
                            @netPay = x.NetPay,
                            @cashPayment = x.CashPayment,
                            @amount_bank = x.amount_bank,
                            @amount_cash = x.amount_cash,
                            @Payment_Mode = x.Payment_Mode,
                            @comments = x.Comments,
                            @createdBy = StateHelper.userid,
                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            @updatedBy = StateHelper.userid,
                            @updatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            @createdStation = x.createdStation,
                            @createdLocation = x.CreatedLocation,
                            @type = x.Type,

                        }), transaction: trans, commandTimeout: int.MaxValue);





                    }

                    if (_dataTable.TableName == "hr_salaryprocessed_dtl" && _dataTable.Rows.Count > 0)
                    {
                        List<SalaryProcessDetail> objSalaryDetail = new List<SalaryProcessDetail>();
                        objSalaryDetail = (from DataRow dr in _dataTable.Rows
                                           select new SalaryProcessDetail()
                                           {

                                               SalaryYear = Convert.ToInt32(dr["SalaryYear"]),
                                               SalaryMonth = Convert.ToInt32(dr["SalaryMonth"]),
                                               Emp_No = dr["Emp_No"].ToString(),
                                               Description = dr["Description"].ToString(),
                                               Amount = Convert.ToDecimal(dr["Amount"]),
                                               Deduction_Type = dr["Deduction_Type"].ToString(),
                                               type = dr["type"].ToString(),
                                               Allow_Code = dr["Allow_Code"].ToString(),
                                               glcode = dr["glcode"].ToString(),

                                           }).ToList();
                        // var trans = await con.BeginTransactionAsync();


                        string query1 = string.Empty;

                        query1 = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_salaryprocessed_dtl` (SalaryYear, SalaryMonth, emp_no, Description, Amount, Deduction_Type, type, Allow_Code, glcode)
   VALUES(@year, @month,@emp_No,@desc,@amt,@dType,@type,@allownceCode,@glcode)"
            );
                        await con.ExecuteAsync(query1, objSalaryDetail.Select(x => new
                        {
                            @year = x.SalaryYear,
                            @month = x.SalaryMonth,
                            @emp_No = x.Emp_No,
                            @desc = x.Description,
                            @amt = x.Amount,
                            @dType = x.Deduction_Type,
                            @type = x.type,
                            @allownceCode = x.Allow_Code,
                            @glcode = x.glcode,

                        }), transaction: trans, commandTimeout: int.MaxValue);


                    }





                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    con.CloseAsync().Wait();
                    throw ex;
                }



                trans.Commit();

            }


        }
        catch (Exception ex)
        {

            con.CloseAsync().Wait();
            throw ex;

        }
        finally
        {

            //try
            //{
            //    foreach (string fileName in csvFiles)
            //    {
            //        File.Delete(fileName);
            //    }
            //}
            //catch
            //{

            //}


        }
        return result;

    }

    private void ProcessLoan(MySqlConnection con, string emp_no)
    {
        loan = 0;
        loan_balance = 0;
        decimal Installment_amt = 0;
        decimal balance = 0;

      string  qry = "SELECT LD_No, Emp_No, loancode, l.fullname, DisbursedDate, DisbursedAmount, DeductionInstallments, DeductionStartDate, (SELECT IFNULL(SUM(DeductionAmount),0) paid  FROM hr_employeeloandeduction b WHERE b.emp_no=a.Emp_No AND b.ld_no=a.LD_No limit 1) paid FROM hr_employeeloandisbursed a INNER JOIN hr_loantypes l ON a.LoanCode=l.Code where a.emp_no=@emp_no  AND a.DeductionStartDate <= @salarydate ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),

                        };
      DataTable  dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {

                foreach (DataRow dr in dt.Rows)
                {
                    _loanDeductionCode = (_loancode).ToString("0000000000");
                    Installment_amt = 0; balance = 0;
                    if (Convert.ToDecimal(dr["DisbursedAmount"]) > Convert.ToDecimal(dr["paid"]))
                    {
                        Installment_amt = Convert.ToDecimal(dr["DisbursedAmount"]) / Convert.ToDecimal(dr["DeductionInstallments"]);
                        balance = Convert.ToDecimal(dr["DisbursedAmount"]) - Convert.ToDecimal(dr["paid"]);
                        if (Installment_amt > balance)
                        {
                            Installment_amt = balance;
                        }
                    }
                    loan += Installment_amt;
                    loan_balance += Convert.ToDecimal(dr["DisbursedAmount"]) - (Convert.ToDecimal(dr["paid"]) + Installment_amt);

                    if (Installment_amt > 0)
                    {
                        //DataRow row = Ds.Tables[1].NewRow();

                        //row["Year"] = ddlYear.SelectedValue;
                        //row["Month"] = ddlMonth.SelectedValue;
                        //row["Emp_No"] = emp_no;
                        //row["Description"] = "Loan: " + dr["fullname"];
                        //row["Amount"] = Installment_amt;
                        //row["type"] = "D";
                        //Ds.Tables[1].Rows.Add(row);

                        _params.Clear();

                        qry = @"INSERT INTO hr_employeeloandeduction
VALUES
  (
    @LDed_No,
    @LD_No,
    @Emp_No,
    @LoanCode,
    @DeductionDate,
    @DeductionAmount,
    @Balance,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";

                        _params.Add(new MySqlParameter("@LDed_No", _loanDeductionCode));
                        _params.Add(new MySqlParameter("@LD_No", dr["LD_No"]));
                        _params.Add(new MySqlParameter("@Emp_No", emp_no));
                        _params.Add(new MySqlParameter("@LoanCode", dr["loancode"]));
                        _params.Add(new MySqlParameter("@DeductionDate", DateTime.Now));
                        _params.Add(new MySqlParameter("@DeductionAmount", Installment_amt));
                        _params.Add(new MySqlParameter("@Balance", Convert.ToDecimal(dr["DisbursedAmount"]) - (Convert.ToDecimal(dr["paid"]) + Installment_amt)));
                        _params.Add(new MySqlParameter("@Comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue));
                        _params.Add(new MySqlParameter("@createdby", StateHelper.userid));
                        _params.Add(new MySqlParameter("@Created_Date", DateTime.Now));
                        _params.Add(new MySqlParameter("@updatedby", StateHelper.userid));
                        _params.Add(new MySqlParameter("@Updated_Date", DateTime.Now));

                        int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, _params.ToArray());

                        if (noOfRowsInserted == -1)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }
                        _loancode++;
                    }

                }

            }
            else
            {

            }
        }
        else
        {

        }

    }
    private void ProcessAdvanceSalary(MySqlConnection con, string emp_no)
    {
        Advance_salary = 0;
      string  qry = "SELECT Amount FROM hr_advance_salary WHERE emp_no=@emp_no AND YEAR=@year AND MONTH=@month AND STATUS='A'";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@month",ddlMonth.SelectedValue),

                        };
       DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Advance_salary += Convert.ToDecimal(dr["Amount"]);
                }
            }
            else
            {
            }
        }
        else
        {
        }
    }
    public int getUserStation()
    {
        int station = 0;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select TRIM(LEADING '0' FROM station_id) station  from  hr_city where Code =" + (string.IsNullOrEmpty(ddlCity.SelectedValue)?StateHelper.LocationID: ddlCity.SelectedValue);
            station = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return station;
    }
    public int GetBranchLocation()
    {
        int location = 0;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select TRIM(LEADING '0' FROM BranchLocation) BranchLocation  from  hr_city where Code =" + (string.IsNullOrEmpty(ddlCity.SelectedValue) ? StateHelper.LocationID : ddlCity.SelectedValue);
            location = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return location;

    }
    #endregion

    #region Events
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
    #endregion
    protected void btnProcess_Click(object sender, EventArgs e)
    {
        try
        {

       
        using (var con = DAL.GetConnection())
        {
           

            int result = 0;
            DataTable data = new DataTable();
            string qry = $@"SELECT * FROM (

SELECT s.`Emp_No`,s.`Dept` As `DeptCode`, DATE(he.APPOINT_DATE) app_date ,COUNT(s.`Emp_No`) AS TotalVouchers
FROM `hr_salaryprocessed_hdr` s
INNER JOIN hr_employeeterminationdetails ter ON ter.`Emp_No` = s.`Emp_No`
INNER JOIN hr_employeepersonaldetail he ON s.Emp_No = he.EMP_NO
INNER JOIN `hr_city` c ON c.`Code` = he.`P_CITY_CODE`
WHERE ter.`LeavingReason` = 'Death'  
AND DATE(CONCAT(s.`SalaryYear`,'-',s.`SalaryMonth`,'-01')) >= DATE(CONCAT(YEAR(he.`LEFT_DATE`),'-',MONTH(he.`LEFT_DATE`),'-01')) 
AND `Settlement` = 'N' ";

            if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
            {

                qry += " AND c.`RZoneCode`  = '" + ddlZone.SelectedValue + "' ";
            }

            if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
            {
                qry += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

            }
            else
            {
                qry += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
            }


            qry += " GROUP BY he.`Emp_No`  ORDER BY s.`Emp_No`) AS xb WHERE xb.TotalVouchers<6; ";






            data = DAL.ExecuteDataTable(con, CommandType.Text, qry);
            
                
                if (data!=null && data.Rows.Count>0)
            {
                MySqlTransaction _transaction = con.BeginTransaction();
                for (int i = 0; i < data.Rows.Count; i++)
                {
                    DataRow dr = data.Rows[i];
                    string empNo = data.Rows[i]["Emp_No"].ToString();
                    DeleteRecords(con, dr);
                    Ds = ProcessRecords(con, dr);
                    result += MasterDetailEntry(Ds, con).Result;
                }
                _transaction.Commit();

              

            }

                #region Report
                string ReportQuery = $@"
SELECT    s.SalaryYear AS YEAR,
  s.SalaryMonth AS MONTH,
  s.Emp_No,
  GetEmpCode(s.emp_no) emp_code,
p.APPOINT_DATE,
  CONCAT(CONCAT(CONVERT(s.SalaryYear,CHAR),CONVERT(s.Salarymonth,CHAR),RIGHT(s.Emp_No,5)),' | ',IFNULL(p.Emp_WalletNumber,'N/A')) voucherno,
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
 '' AS Fuel_Mode,
  Fuel_Amount,
Fuel_Card_Usage,
FuelCard_Qty_Usage,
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
  s.Comments,IFNULL(hss.status,'ORIGINAL') STATUS FROM hr_salaryprocessed_hdr s 
  INNER JOIN hr_employeepersonaldetail p ON s.Emp_No=p.EMP_NO  -- and p.generate_salary = 'Y'
INNER JOIN hr_subdepartment d ON d.`SDID`=s.Dept 
INNER JOIN hr_city hc ON hc.`Code` = p.`P_CITY_CODE`

LEFT JOIN hr_salaryvouchers_status hss ON s.Emp_No = hss.emp_no 
AND s.SalaryYear=hss.year AND s.SalaryMonth=hss.month 
WHERE s.Salaryyear=@year AND s.Salarymonth=@month AND s.amount_cash <> 0 AND 
  s.Emp_No IN ( 
  
SELECT  ed.`Emp_No` 
FROM hr_employeedepartmentdetails ed 
INNER JOIN hr_employeeterminationdetails ter ON ter.`Emp_No` = ed.`Emp_No`
INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO 
INNER JOIN `hr_salaryprocessed_hdr` s ON he.`EMP_NO`=s.`Emp_No` 
WHERE ter.`LeavingReason` = 'Death'  
AND `Settlement` = 'N' ";

                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    ReportQuery += " AND hc.`RZoneCode`  = '" + ddlZone.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    ReportQuery += "  AND hc.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

                }
                else
                {
                    ReportQuery += "  AND  hc.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }


                ReportQuery += $@" AND s.`SalaryMonth` = @month AND s.`SalaryYear` = @year ORDER BY s.`Emp_No` ); 

SELECT d.SalaryYear AS YEAR, d.SalaryMonth AS MONTH, d.emp_no, d.Description, d.Amount, d.Deduction_Type, d.type, d.Allow_Code, d.glcode 
 FROM hr_salaryprocessed_dtl d 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=d.SalaryYear AND h.SalaryMonth=d.SalaryMonth AND h.Emp_No=d.emp_no WHERE h.SalaryYear =@year
AND h.SalaryMonth = @month AND  d.Description NOT IN ('Commission','COD','DLD','Domestic Cash','Domestic Credit','Local Cash','Local Credit','PMCL','Porter','INTL','Stickers-Domestic','Stickers-Local')  

AND h.Emp_No IN (SELECT  ed.`Emp_No` 
FROM hr_employeedepartmentdetails ed 
INNER JOIN hr_employeeterminationdetails ter ON ter.`Emp_No` = ed.`Emp_No`
INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO 
INNER JOIN `hr_city` c ON c.`Code` =he.`P_CITY_CODE`
INNER JOIN `hr_salaryprocessed_hdr` s ON he.`EMP_NO`=s.`Emp_No` 
WHERE ter.`LeavingReason` = 'Death'  
AND `Settlement` = 'N' ";
                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    ReportQuery += " AND c.`RZoneCode`  = '" + ddlZone.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    ReportQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

                }
                else
                {
                    ReportQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }
                ReportQuery += "   AND s.`SalaryMonth` = @month AND s.`SalaryYear` = @year ORDER BY s.`Emp_No`) ORDER BY d.emp_no, d.Type DESC;";




                ReportQuery += @"SELECT h.SalaryYear AS YEAR, h.SalaryMonth AS MONTH, h.emp_no, 'Domestic credit' AS  Description , hc.DOM_CREDIT AS Amount FROM hr_commissionprocess hc 
 INNER JOIN hr_salaryprocessed_hdr h ON h.SalaryYear=hc.Year AND h.SalaryMonth=hc.Month AND h.Emp_No=hc.emp_no
 WHERE h.SalaryYear =@year AND h.SalaryMonth = @month AND h.Emp_No IN (  SELECT  ed.`Emp_No` 
FROM hr_employeedepartmentdetails ed 
INNER JOIN hr_employeeterminationdetails ter ON ter.`Emp_No` = ed.`Emp_No`
INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO 
INNER JOIN `hr_city` c ON c.`Code` =he.`P_CITY_CODE`
INNER JOIN `hr_salaryprocessed_hdr` s ON he.`EMP_NO`=s.`Emp_No` 
WHERE ter.`LeavingReason` = 'Death'  
AND `Settlement` = 'N' ";
                if (!string.IsNullOrEmpty(ddlZone.SelectedValue) && ddlZone.SelectedValue != "00")
                {

                    ReportQuery += " AND c.`RZoneCode`  = '" + ddlZone.SelectedValue + "' ";
                }

                if (!string.IsNullOrEmpty(ddlCity.SelectedValue) && ddlCity.SelectedValue != "00")
                {
                    ReportQuery += "  AND c.`Code`= '" + ddlCity.SelectedValue.Trim() + "'";

                }
                else
                {
                    ReportQuery += "  AND  c.`Code` in (SELECT city_code FROM `lcs_user_location` WHERE Userid = '" + StateHelper.userid + "')";
                }

                ReportQuery += " AND s.`SalaryMonth` = @month AND s.`SalaryYear` = @year ORDER BY s.`Emp_No`);";
            List<MySqlParameter> _parameters = new List<MySqlParameter>();
            _parameters.Add(new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)));
            _parameters.Add(new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)));
          
            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, ReportQuery.ToString(), _parameters.ToArray());

            if (_fetchedData != null)
            {
                DataTable dt = _fetchedData.Tables[0].Copy();
                ReportsClass rptClass = new ReportsClass(
             _fetchedData.Tables[0].Copy(),
                              @"Rpts\salaryslip.rpt",
      "Death Compensation Voucher",
      "Leopards Courier Service Pvt. Ltd",
      (Export)0,
      Response
      );

                _fetchedData.Tables.RemoveAt(0);
                _fetchedData.Tables[0].TableName = "Allownces";
                _fetchedData.Tables[1].TableName = "Commissions";
                rptClass.SubReports = _fetchedData;
                rptClass.PrintReport();

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow drr in dt.Rows)
                        {
                            if (drr["status"].ToString() == "ORIGINAL")
                            {
                                DAL.ExecuteNonQuery(con, CommandType.Text, "INSERT INTO hr_salaryvouchers_status VALUES ('" + ddlYear.SelectedValue + "','" + ddlMonth.SelectedValue + "','" + drr["emp_no"].ToString() + "','DUPLICATE','" + StateHelper.userid + "',@date)", new MySqlParameter("@date", DateTime.Now));
                            }
                            else
                            {
                                DAL.ExecuteNonQuery(con, CommandType.Text, "update hr_salaryvouchers_status set Created_Date = CONCAT(Created_Date,'~',NOW()) where emp_no='" + drr["emp_no"].ToString() + "' and year='" + ddlYear.SelectedValue + "' and month='" + ddlMonth.SelectedValue + "'");
                            }


                        }

                    }

                }
            }


            #endregion

            message(result + " Pay Slip(s) generated. ", false);

          

        }
        }
        catch (Exception ex)
        {
            message(ex.Message, true);
        }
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
}

public class SalaryProcessHeader
{
    public int SalaryYear { get; set; }
    public int SalaryMonth { get; set; }
    public string Emp_No { get; set; }
    public string Dept { get; set; }
    public string SalaryProcessedDate { get; set; }
    public decimal BasicSalary { get; set; }
    public int WorkedDays { get; set; }
    public decimal currentsalary { get; set; }
    public int AbsentDays { get; set; }
    public int RAbsentDays { get; set; }
    public decimal Absent_amt { get; set; }
    public decimal OT_Amount { get; set; }
    public decimal PT_Amount { get; set; }
    public decimal extra_hours { get; set; }
    public decimal extra_hours_amt { get; set; }
    public decimal extra_days { get; set; }
    public decimal extra_days_amt { get; set; }
    public decimal extra_fuel { get; set; }
    public decimal extra_fuel_amt { get; set; }
    public decimal Extra_amount { get; set; }
    public decimal Fuel_pday { get; set; }
    public int Fuel_days { get; set; }
    public decimal Fuel_Amount { get; set; }
    public decimal CommAmount { get; set; }
    public decimal Allowances { get; set; }
    public decimal deductions { get; set; }
    public decimal Loan { get; set; }
    public decimal loan_balance { get; set; }
    public decimal Advance { get; set; }
    public decimal Tax { get; set; }
    public decimal GrossPay { get; set; }
    public decimal Total_Deduction { get; set; }
    public decimal NetPay { get; set; }
    public decimal CashPayment { get; set; }
    public decimal amount_bank { get; set; }
    public decimal amount_cash { get; set; }
    public string Payment_Mode { get; set; }
    public string Comments { get; set; }
    public string CreatedBy { get; set; }
    public string Created_Date { get; set; }
    public string UpdatedBy { get; set; }
    public string Updated_Date { get; set; }
    public int IsPrint { get; set; }
    public int IsPaid { get; set; }
    public int createdStation { get; set; }
    public int CreatedLocation { get; set; }
    public string Type { get; set; }
    public int IsViewable { get; set; }
    public int IsProcessed { get; set; }
    public string error { get; set; }
    public int isShiftedtoarrears { get; set; }
    public decimal Arrears { get; set; }
    public int dupCount { get; set; }
    public int IsReverse { get; set; }
    public string Pvtype { get; set; }
    public int IsReprocessed { get; set; }
    public int IsCPVMade { get; set; }
    public int IsBPVMade { get; set; }
    public int CPVCount { get; set; }

}
public class SalaryProcessDetail
{
    public int SalaryYear { get; set; }
    public int SalaryMonth { get; set; }
    public string Emp_No { get; set; }
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public string Deduction_Type { get; set; }
    public string type { get; set; }
    public string Allow_Code { get; set; }
    public string glcode { get; set; }
}