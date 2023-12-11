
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
using System.Threading.Tasks;
using Dapper;
using System.Web.Services;
using AjaxControlToolkit;


public partial class Salaries_process : Page
{
    private List<int> _HolidaysCityWise;
    DataSet Ds = new DataSet();
    DateTime salarydate = new DateTime();
    DataTable fuel_prices = new DataTable();
    decimal FuelAvrgPric = 0;
    DataTable dt_allowance_ded = new DataTable();
    DataTable commission_rate = new DataTable();
    // DataTable tax_slabs = new DataTable();
    List<TaxSlabList> taxSlabList = new List<TaxSlabList>();
    DataTable dt = new DataTable();
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime();
    DateTime tmpenddt = new DateTime();
    public string CityID = "00";

    string qry = "";
    string Department = "";
    int isCommission = 0;
    int isNonCommission = 0;
    int workeddays = 0;
    int absents = 0;
    int Rule_absents = 0;
    int Sundays = 0;
    int Holidays = 0;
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
    decimal extra_amountTaxable = 0;
    TimeSpan shifthours = new TimeSpan();
    decimal allowance = 0;
    decimal deduction = 0;
    decimal PenaltyDeduction = 0;
    decimal fuelCardUsage = 0;
    decimal fuelCardQtyUsage = 0;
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
    int location = 0;
    int isExecutive = 0;
    DateTime appointment_date;
    decimal CODKPIBonus = 0;
    decimal CODKPIDeduction = 0;
    //int TotalWorkedDays = 30;
    //int startday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDay"].ToString());
    //int endday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthEndDay"].ToString());
    //int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDiff"].ToString());
    //DateTime tmpstartdt = new DateTime(); // _year, _month + monthDiff, _dayStart
    //DateTime tmpenddt = new DateTime(); // _year, _month, _dayEnd
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salaries Process";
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
            if (StateHelper.Insert == "1")
            {
                btnUpload.Enabled = true;
            }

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
        bindZone();
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        //  BindBussinessUnitCombo();
    }
    private async Task<int> MasterDetailEntry(DataSet ds, MySqlConnection con)
    {

        // List<string> csvFiles = new List<string>();
        int result = 0;
        var trans = con.BeginTransactionAsync().Result;

        try
        {

            foreach (DataTable _dataTable in ds.Tables)
            {
                //if (_dataTable.TableName == "hr_penalty_fine" && _dataTable.Rows.Count > 0)
                //{


                //    for (int i = 0; i < _dataTable.Rows.Count; i++)
                //    {
                //        string _penaltyID = LCS.GetID("hr_penalty_fine", "ID");

                //        string insertQuery = @"
                //        DELETE FROM `hr_penalty_fine`  WHERE CODE = '" + _dataTable.Rows[i]["Code"].ToString() + "' AND Remarks = 'Carry Forward'  AND DATE(`FineDate`) = '" + Convert.ToDateTime(_dataTable.Rows[i]["FineDate"]).ToString("yyyy-MM-dd") + "'; " +
                //       " INSERT INTO hr_penalty_fine VALUES ('" + _penaltyID.Trim() + "'" +
                //        ",'" + _dataTable.Rows[i]["Code"].ToString() + "' " +
                //        ",'" + _dataTable.Rows[i]["city_id"].ToString() + "' " +
                //        ",'E' " +
                //        "," + 1 + " " +
                //        ",'" + Convert.ToDateTime(_dataTable.Rows[i]["FineDate"]).ToString("yyyy-MM-dd") + "' " +
                //        ",'Carry Forward' " +
                //        ",'" + 0 + "' " +
                //         ",'" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:s") + "' ,NULL,NULL" +
                //         ",'" + _dataTable.Rows[i]["amount"].ToString() + "' " +
                //        ")";




                //        int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, insertQuery.ToString());
                //    }




                //}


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
                                           Extra_Amount_Taxable = Convert.ToDecimal(dr["Extra_Amount_Taxable"]),
                                           Fuel_pday = Convert.ToDecimal(dr["Fuel_pday"]),
                                           Fuel_days = Convert.ToInt32(dr["Fuel_days"]),
                                           Fuel_Amount = Convert.ToDecimal(dr["Fuel_Amount"]),
                                           Fuel_Card_Usage = Convert.ToDecimal(dr["Fuel_Card_Usage"]),
                                           FuelCard_Qty_Usage = Convert.ToDecimal(dr["FuelCard_Qty_Usage"]),
                                           CommAmount = Convert.ToDecimal(dr["CommAmount"]),
                                           CODKPIBonus = Convert.ToDecimal(dr["CODKPIBonus"]),
                                           CODKPIDeduction = Convert.ToDecimal(dr["CODKPIDeduction"]),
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
extra_days_amt, extra_fuel, extra_fuel_amt, Extra_amount,Extra_Amount_Taxable, Fuel_pday, Fuel_days, Fuel_Amount,Fuel_Card_Usage,FuelCard_Qty_Usage, CommAmount
,CODKPIBonus,CODKPIDeduction, Allowances, deductions, Loan, loan_balance, Advance, Tax, GrossPay, Total_Deduction, NetPay, CashPayment, amount_bank, amount_cash, 
Payment_Mode, Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date,  createdStation, CreatedLocation,Type)


VALUES(@year, @month,@emp_No,@dept,@salaryPDate,@basicSalary, @workedDays , @Currentsalary,@absentDays,@rAbsentDays,@absent_amt,
@oT_Amount,@pT_Amount,@extra_hours, @extra_hours_amt,@extra_days, @extra_days_amt,@extra_fuel,@extra_fuel_amt, @extra_amount, @extra_Amount_Taxable, 
 @fuel_pday,@fuel_days,@fuel_Amount,@fuelCardUsage,@fuelCard_QtyUsage,@commAmount,@codBonus,@codDeduct ,@allowances,@deductions, @loan , @loan_balance, @advance ,  @tax, 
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
                        @extra_Amount_Taxable = x.Extra_Amount_Taxable,
                        @fuel_pday = x.Fuel_pday,
                        @fuel_days = x.Fuel_days,
                        @fuel_Amount = x.Fuel_Amount,
                        @fuelCardUsage = x.Fuel_Card_Usage,
                        @fuelCard_QtyUsage = x.FuelCard_Qty_Usage,
                        @commAmount = x.CommAmount,
                        @codBonus = x.CODKPIBonus,
                        @codDeduct = x.CODKPIDeduction,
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






                    //string csvFileName = _dataTable.ConvertDtToCsv();
                    //csvFiles.Add(csvFileName);
                    //MySqlBulkLoader bcp1 = new MySqlBulkLoader(con);
                    //bcp1.TableName = _dataTable.TableName;
                    //bcp1.FieldTerminator = "\t";
                    //bcp1.LineTerminator = "\n";
                    //bcp1.FileName = csvFileName;
                    //bcp1.NumberOfLinesToSkip = 0;
                    //if (_dataTable.TableName == ds.Tables[0].TableName)
                    //{
                    //    result = bcp1.Load();
                    //}
                    //else
                    //{
                    //    bcp1.Load();
                    //}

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

                if (_dataTable.TableName == "hr_penalty_fine" && _dataTable.Rows.Count > 0)
                {
                    List<PenaltyFineList> objFineForwardDetail = new List<PenaltyFineList>();
                    objFineForwardDetail = (from DataRow dr in _dataTable.Rows
                                            select new PenaltyFineList()
                                            {

                                                FineDate = Convert.ToDateTime(dr["FineDate"]).ToString("yyyy-MM-dd"),
                                                Emp_No = dr["Code"].ToString(),
                                                city_id = dr["city_id"].ToString(),
                                                Amount = Convert.ToDecimal(dr["amount"]),


                                            }).ToList();
                    // var trans = await con.BeginTransactionAsync();


                    string query1 = string.Empty;

                    query1 = string.Format(@"DELETE FROM `hr_penalty_fine`  WHERE CODE =  @emp_No AND Remarks = 'Carry Forward'  AND DATE(`FineDate`) = @fineDate; 
SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(ID)+ 1),6) AS Code FROM `hr_penalty_fine`);
INSERT INTO hr_penalty_fine VALUES (@CID, @emp_No,@city,'E', 1,@fineDate ,'Carry Forward', @createdBy,@createdDate,NUll,NUll,@amt);");
                    await con.ExecuteAsync(query1, objFineForwardDetail.Select(x => new
                    {

                        @emp_No = x.Emp_No,
                        @city = x.city_id,
                        @amt = x.Amount,
                        @fineDate = x.FineDate,
                        @createdBy = StateHelper.userid,
                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd hh:mm:s"),


                    }), transaction: trans, commandTimeout: int.MaxValue);


                }
            }

            trans.Commit();
            con.CloseAsync().Wait();
        }
        catch (MySqlException ex)
        {
            trans.Rollback();
            con.CloseAsync().Wait();
            throw ex;
        }
        catch (Exception ex)
        {
            trans.Rollback();
            con.CloseAsync().Wait();
            throw ex;
        }

        return result;

    }

    //M.Yasir 18-nov-17
    //To insert salary into GL
    private int MasterDetailEntryForGl(DataSet ds, MySqlConnection con)
    {

        List<string> csvFiles = new List<string>();
        //string connection = System.Configuration.ConfigurationManager.ConnectionStrings["GL"].ConnectionString;
        //MySqlConnection con = new MySqlConnection(connection);
        //con.Open();
        string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
        ds.Tables[0].TableName = GLCatlog + "finance_salaryprocessed_hdr";

        ds.Tables[1].TableName = GLCatlog + "finance_salaryprocessed_dtl";
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Columns.Contains("Type") == true)
            {
                // ds.Tables[0].Columns.Add("Type", typeof(string));
                ds.Tables[0].Rows[0]["Type"] = paymentmode;
            }
        }
        int result = 1;
        try
        {

            foreach (DataTable _dataTable in ds.Tables)
            {


                string csvFileName = _dataTable.ConvertDtToCsv();
                csvFiles.Add(csvFileName);
                MySqlBulkLoader bcp1 = new MySqlBulkLoader(con);
                bcp1.TableName = _dataTable.TableName;
                bcp1.FieldTerminator = "\t";
                bcp1.LineTerminator = "\n";
                bcp1.FileName = csvFileName;
                bcp1.NumberOfLinesToSkip = 0;
                if (_dataTable.TableName == ds.Tables[0].TableName)
                {
                    result = bcp1.Load();
                }
                else
                {
                    bcp1.Load();
                }

            }
        }
        catch
        {
            throw;
        }
        finally
        {

            try
            {
                foreach (string fileName in csvFiles)
                {
                    File.Delete(fileName);
                }
            }
            catch
            {

            }


        }

        //con.Close();
        return result;

    }
    private void DeleteRecords(MySqlConnection con, string dept)
    {
        string query = string.Empty;
        if (rdcomm.SelectedValue == "0")
        {
            query = "DELETE FROM hr_salaryprocessed_dtl WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN " +
               "(SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' " +
               "AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "')";


            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept), new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

            query = " DELETE h FROM  hr_salaryprocessed_hdr h WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN " +
               "(SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND " +
               "he.emp_status = 'A' AND he.`IsExecutive`=0 AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "' )";


            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept), new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));
           
            query = @"DELETE a FROM hr_employeeloandeduction a INNER JOIN hr_employeedepartmentdetails b ON a.emp_no=b.emp_no
                   WHERE b.deptcode = @dept  AND a.emp_no in (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' 
                AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "' )  AND @salarydate BETWEEN b.fromdate AND IFNULL(b.todate,'2099-08-28') AND a.comments=@comments ";



            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@salarydate", salarydate), new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@dept", dept));
        }
        else if (rdcomm.SelectedValue == "1")
        {

            query = "DELETE FROM hr_salaryprocessed_dtl WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN " +
                "(SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO " +
                "INNER JOIN hr_employeeroutecode rd ON rd.Emp_No = he.EMP_NO  WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' " +
                "AND he.`IsExecutive`=0 AND deptcode = @dept AND @salarydate BETWEEN ed.fromdate AND IFNULL(ed.todate,'2099-08-28') AND he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "' )";

            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept), new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

            query = " DELETE h FROM  hr_salaryprocessed_hdr h WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO INNER JOIN hr_employeeroutecode rd ON rd.Emp_No = he.EMP_NO  WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND deptcode = @dept AND @salarydate BETWEEN ed.fromdate AND IFNULL(ed.todate,'2099-08-28') and he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "' )";
            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept), new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

            query = @"DELETE a FROM hr_employeeloandeduction a INNER JOIN hr_employeedepartmentdetails b ON a.emp_no=b.emp_no
                  WHERE b.deptcode = @dept AND a.emp_no in (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO INNER JOIN hr_employeeroutecode rd ON rd.Emp_No = he.EMP_NO  WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND deptcode = @dept AND @salarydate BETWEEN ed.fromdate AND IFNULL(ed.todate,'2099-08-28')  he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "'  ) AND @salarydate BETWEEN b.fromdate AND IFNULL(b.todate,'2099-08-28') AND a.comments=@comments ";
            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@salarydate", salarydate), new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@dept", dept));
        }
        else
        {
            query = "DELETE FROM hr_salaryprocessed_dtl WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND ed.Emp_No not in (select Emp_No from hr_employeeroutecode where ToDate is null) AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') and he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "'  )";
            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept));

            query = " DELETE h FROM  hr_salaryprocessed_hdr h WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND ed.Emp_No not in (select Emp_No from hr_employeeroutecode where ToDate is null) AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') DELETE FROM hr_salaryprocessed_dtl WHERE SalaryYear=@year AND SalaryMonth=@month and emp_no IN (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND ed.Emp_No not in (select Emp_No from hr_employeeroutecode where ToDate is null) AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') and  he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "'  ) )";
            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept), new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

            query = @"DELETE a FROM hr_employeeloandeduction a INNER JOIN hr_employeedepartmentdetails b ON a.emp_no=b.emp_no
                  WHERE b.deptcode = @dept AND a.emp_no in (SELECT ed.Emp_No FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.`IsExecutive`=0 AND ed.Emp_No not in (select Emp_No from hr_employeeroutecode where ToDate is null) AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "'   ) AND @salarydate BETWEEN b.fromdate AND IFNULL(b.todate,'2099-08-28') AND a.comments=@comments ";
            DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@salarydate", salarydate), new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@dept", dept));
        }

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        if (int.Parse(ddlMonth.SelectedValue) - 1 == 0)
        {
            from = new DateTime(int.Parse(ddlYear.SelectedValue) - 1, 12, 26);
        }
        else
        {
            from = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue) - 1, 26);
        }
        to = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), 25);

        isExecutive = StateHelper.user_role == "023" ? 1 : 0;
        DataTable data = new DataTable();
        tmpstartdt = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), startday).AddMonths(monthDiff);
        tmpenddt = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), endday);
        if (rdcomm.SelectedValue == "0")
        {
            isCommission = 1;
            isNonCommission = 1;
        }
        else if (rdcomm.SelectedValue == "1")
        {
            isCommission = 1;
        }
        else if (rdcomm.SelectedValue == "2")
        {
            isNonCommission = 1;
        }
        station = getUserStation();
        location = GetBranchLocation();
        MySqlTransaction _transaction = null;
        try
        {
            if (LCS.Checkprocessesstatus(dropDownCity.SelectedValue, ddlYear.SelectedValue, ddlMonth.SelectedValue))
            {
                throw new ArgumentException("Salary Process is closed.");
            }
            int result = 0;
            int rowsInsertedGl = 0;
            fixed_extra_days = false;
            using (var con = DAL.GetConnection())
            {
                //New Month Order

                //salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));
                //change here

                salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));
                _loancode = Convert.ToInt32(LCS.GetID("hr_employeeloandeduction", "LDed_No"));

                // Getting Extra Days Citywise
                /* qry = "SELECT heef.Value  FROM hr_employee_extrasdays_fixed heef WHERE heef.City_id='" + dropDownCity.SelectedValue + "'";
                 dt_allowance_ded = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                 if (dt_allowance_ded != null && dt_allowance_ded.Rows.Count > 0)
                 {
                     // fixed_extra_days_value = Convert.ToInt32(dt_allowance_ded.Rows[0][0]);
                     fixed_extra_days = true;
                 }*/
                //*** Getting Fuel Prices ***///
              
               // qry = "SELECT TYPE, Price FROM hr_fuelprices WHERE FromDate  BETWEEN @from AND @to AND TYPE='002' ORDER BY price ASC LIMIT 1";
               
                List<MySqlParameter> _params = new List<MySqlParameter>()
                        {   new MySqlParameter("@salarydate",salarydate.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@from",from.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@to",to.ToString("yyyy/MM/dd")),
                            new MySqlParameter("@dept", DBNull.Value)
                        };

               FuelAvrgPric=LCS.GetFuelAvrfPrice(con, from, to, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));

              //  fuel_prices = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

                //** Getting Tax Detail ***////
                qry = "SELECT htd.sno,htd.LimitFrom,htd.LimitTo,htd.Pct_Amount,htd.Fix_Amount FROM hr_tax_hdr hth INNER JOIN hr_tax_dtl htd ON hth.Code = htd.TaxCode WHERE @salarydate BETWEEN hth.DateFrom AND IFNULL(hth.DateTo,'2099-08-28') ORDER BY htd.sno ASC";
                taxSlabList = con.QueryAsync<TaxSlabList>(qry, new { @salarydate = salarydate.ToString("yyyy/MM/dd") }).Result.ToList(); //DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

                //** Getting Commission Rates
                //qry = "SELECT hcr.DOM_Cash, hcr.DOM_Credit, hcr.LCL_Cash, hcr.LCL_Credit, hcr.LCL_DLD, hcr.PMCL, hcr.INTL, hcr.Porter, hcr.COD FROM hr_comm_rates hcr WHERE hcr.Citycode='" + dropDownCity.SelectedValue + "'";
                //commission_rate = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
                //if (commission_rate.Rows.Count == 0 || commission_rate == null)
                //{
                //    throw new ArgumentException("Commission Rates are not define of selected city.");
                //}

                //(Start)Code Added By Jawad on 17 Nov 2017------- Code for Checking If Salary Process Already Run or Not//
                String ErrDept = "";
                foreach (ListItem item in cbldepartments.Items)
                {

                    if (item.Selected)
                    {
                        //if (CheckDepartmentAlreadyProcessed(con, item.Value, ddlMonth.SelectedValue, ddlYear.SelectedValue))
                        //{
                        //    ErrDept += item.Text + ", ";
                        //}
                        if (CheckDeparmentStatus(con, item.Value, ddlMonth.SelectedValue, ddlYear.SelectedValue, isCommission, isNonCommission, dropDownCity.SelectedValue) == false)
                        {
                            ErrDept += item.Text + ", ";
                        }
                    }
                }
                if (ErrDept.Length > 0)
                {
                    String msg = ErrDept.Substring(0, ErrDept.Length - 2) + " Department(s) Already processed";
                    throw new ArgumentException(msg.ToUpper());
                }
                //(End) Code Added By Jawad on 17 Nov 2017------- Code for Checking If Salary Process Already Run or Not//
                // string st = "Close";
                _transaction = con.BeginTransaction();
                foreach (ListItem item in cbldepartments.Items)
                {
                    //st = con.State.ToString();
                    if (item.Selected)
                    {

                        Department = item.Value;
                        validations(con, salarydate, "test");

                        qry = "SELECT FullName, TYPE, Pct_Amount, Fix_Amount,exclude_absent,Code, glcode FROM hr_allow_ded_details WHERE EmpWise_Flag in('All','" + Department + "')";
                        dt_allowance_ded = DAL.ExecuteDataTable(con, CommandType.Text, qry);

                        //qry = "SELECT ed.Emp_No, DeptCode, DATE(he.APPOINT_DATE) app_date FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.generate_salary='Y' AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') order by code desc";
                        if (rdcomm.SelectedValue == "0")
                        {
                             qry = $@"SELECT ed.Emp_No, DeptCode, DATE(he.APPOINT_DATE) app_date FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO AND ed.`ToDate` IS NULL WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND he.`IsExecutive` = {isExecutive} AND  he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "' order by code desc";
                            
                            _params[3].Value = Department;
                            data = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
                        }
                        else if (rdcomm.SelectedValue == "1")
                        {
                              qry = $"SELECT ed.Emp_No, DeptCode, DATE(he.APPOINT_DATE) app_date FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO AND ed.`ToDate` IS NULL INNER JOIN hr_employeeroutecode rd ON rd.Emp_No = he.EMP_NO  WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND deptcode = @dept AND @salarydate BETWEEN ed.fromdate AND IFNULL(ed.todate,'2099-08-28') AND he.`IsExecutive` = {isExecutive} AND he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "'  order by ed.Code desc";
                           
                            _params[3].Value = Department;
                            data = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
                        }
                        else
                        {
                            qry = $@"SELECT ed.Emp_No, DeptCode, DATE(he.APPOINT_DATE) app_date FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO AND ed.`ToDate` IS NULL WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND ed.Emp_No NOT IN (SELECT Emp_No FROM hr_employeeroutecode WHERE ToDate IS NULL) AND deptcode = @dept AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND he.`IsExecutive` = {isExecutive} he.`P_CITY_CODE`='" + dropDownCity.SelectedValue + "'  ORDER BY ed.Code DESC";
                            _params[3].Value = Department;
                            data = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
                        }

                        if (data != null)
                        {
                            if (data.Rows.Count > 0)
                            {
                                DeleteRecords(con, Department);
                                Ds = ProcessRecords(con, data);
                                result += MasterDetailEntry(Ds, con).Result;


                                bool chkBS = chkBillingStatus.Checked ? true : false;
                                bool chkAtt = chkAttendanceStatus.Checked ? true : false;
                                bool chkAl = chkAll.Checked ? true : false;
                                bool chOneTimeActivity = chkOneTimeActivity.Checked ? true : false;

                                string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(4," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + "," + chkAl + "," + chOneTimeActivity + ")";
                                DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);


                            }
                            else
                            {
                                throw new ArgumentException("No employee to process in " + item.Text.Trim() + " Department");
                            }
                        }

                        int rows = CreateStatusDepartmentWise(con, Department, ddlMonth.SelectedValue, ddlYear.SelectedValue, isCommission, isNonCommission, dropDownCity.SelectedValue);
                    }
                }
                _transaction.Commit();

                //if (Ds != null)
                //{
                //    if (Ds.Tables[0].Rows.Count > 0)
                //    {
                //        for (int i = 0; i < Ds.Tables[0].Rows.Count; i++)
                //        {
                //            string empNo = Ds.Tables[0].Rows[i]["Emp_No"].ToString();
                //            CreateJournalVouchers(con, empNo);
                //        }
                //    }
                //}


                cbldepartments.ClearSelection();

                //Create vouchers here call sp f_sp_PostSalary_New
                // CreateVouchers(con);
                message(result + " Pay Slip(s) generated. ", false);//|| "+ rowsInsertedGl + " Record(s) Inserted in GL
            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }

            message(ex.Message, true);
        }
        catch (MySqlException ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    private DataTable GetTotalFuelPricess(MySqlConnection con)
    {

        string sqlQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',Date(ToDate)) AS ToDate,Price FROM hr_fuelprices  
        WHERE  fromdate BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}' AND IFNULL(todate,'2099-08-28') AND `TYPE`='002' ORDER BY CODE;";

        var fulesPricesDate = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

        return fulesPricesDate;
    }
    private DataSet ProcessRecords(MySqlConnection con, DataTable dt)
    {
        try
        {
          
            #region  Bugy
            Ds = LCS.GetDataTableSchema(con, "hr_salaryprocessed_hdr", "hr_salaryprocessed_dtl", "hr_penalty_fine");
            //change here
            _HolidaysCityWise = LCS.GetHolidaysCityWise(con, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), dropDownCity.SelectedValue, true);
            foreach (DataRow dr in dt.Rows)
            {
                deduction = 0;
                var emp_no = dr["Emp_No"].ToString();
                appointment_date = Convert.ToDateTime(dr["app_date"].ToString());
               


                if (!ProcessSalary(con, emp_no))
                {
                    continue;
                }
                ProcessFixeddays_encashment(appointment_date);
                extras(con, emp_no);
                ProcessPartTime(con, emp_no);
                allowance_deduction(con, emp_no);
                ProcessLoan(con, emp_no);
                ProcessAdvanceSalary(con, emp_no);
                Process_penalty_fine(con, emp_no);
                ProcessCommission(con, emp_no);
                ProcessFuel(con, emp_no);
                ProcessFuelCardAmountPerDay(con, emp_no);
                getgrosspay(con, emp_no);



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
                row["Dept"] = Department;
                row["SalaryProcessedDate"] = DateTime.Now;
                row["BasicSalary"] = basicsalary;
                row["WorkedDays"] = workeddays;
                if (workeddays <= 0)
                {
                    row["NetPay"] = 0;
                    row["Total_Deduction"] = grosspay;
                }
                else
                {
                    row["Total_Deduction"] = total_deductions;
                    row["NetPay"] = grosspay - total_deductions;
                }
                row["currentsalary"] = currentsalary;
                row["AbsentDays"] = absents;
                row["RAbsentDays"] = Rule_absents;
                row["Absent_amt"] = absentamount;
                row["OT_Amount"] = "0";
                row["PT_Amount"] = PartTime;
                row["extra_hours"] = extra_hours;
                row["extra_hours_amt"] = extra_hours_amt;
                row["extra_days"] = extra_days;
                row["extra_days_amt"] = extra_days_amt;
                row["extra_fuel"] = extra_fuel;
                row["extra_fuel_amt"] = extra_fuel_amt;
                row["extra_amount"] = extra_amount;
                row["Extra_Amount_Taxable"] = extra_amountTaxable;
                row["Fuel_pday"] = fuelperday;
                if (fueldays > 0)
                    row["Fuel_days"] = fueldays;
                else
                    row["Fuel_days"] = 0;
                if (fuelamount > 0)
                    row["Fuel_Amount"] = fuelamount;
                else
                    row["Fuel_Amount"] = 0;
                row["Fuel_Card_Usage"] = fuelCardUsage;
                row["FuelCard_Qty_Usage"] = fuelCardQtyUsage;
                row["CommAmount"] = commamount;
                row["CODKPIBonus"] = CODKPIBonus;
                row["CODKPIDeduction"] = CODKPIDeduction;
                row["Allowances"] = allowance;
                row["Deductions"] = deduction+PenaltyDeduction;
                row["Loan"] = loan;
                row["Loan_balance"] = loan_balance;
                row["Advance"] = Advance_salary;
                row["Tax"] = tax;
                row["GrossPay"] = grosspay;
                //     row["Total_Deduction"] = total_deductions;
                //     row["NetPay"] = Math.Round(grosspay - total_deductions);
                row["CashPayment"] = cashamount;
                row["amount_bank"] = Amount_bank;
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
                decimal netPay = grosspay - total_deductions;
                DataRow rowPlnty = Ds.Tables[2].NewRow();
                if (netPay < 0)
                {

                    rowPlnty["Code"] = emp_no;
                    rowPlnty["city_id"] = dropDownCity.SelectedValue.ToString();
                    if (Convert.ToInt32(ddlMonth.SelectedValue) == 12)
                    {
                        rowPlnty["FineDate"] = (int.Parse(ddlYear.SelectedValue) + 1).ToString() + "-" + "01" + "-" + "01";
                    }
                    else
                    {
                        rowPlnty["FineDate"] = ddlYear.SelectedValue.ToString() + "-" + (Convert.ToInt32(ddlMonth.SelectedValue) + 1).ToString() + "-" + "01";
                    }
                    rowPlnty["amount"] = netPay * -1;
                    Ds.Tables[2].Rows.Add(rowPlnty);

                }


                //      }

                // }
                //else
                //{
                //    throw new ArgumentException("Employee No. " + emp_no + "  record not found in PayStructure.");
                //}
            }

            #endregion
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message(ex.Message, true);
        }

        return Ds;

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }
    //public void bindCombo(DropDownList ddl)
    //{
    //    ddl.Items.Clear();
    //    DataTable dt = null;
    //    if (ddl.ID == ddldept.ID)
    //    {
    //        //dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_department where city_id = '" + StateHelper.LocationID + "' ");
    //        dt = LCS.GetDepartments(DAL.GetConnection(), true);
    //    }
    //    //if (dt == null)
    //    //{
    //    //    dt = new DataTable();
    //    //    dt.Columns.Add("col1");
    //    //    dt.Columns.Add("col2");
    //    //}
    //    //if (dt.Rows.Count != 0)
    //    //{
    //    //    dt.DefaultView.Sort = dt.Columns[1].ToString() + " asc";
    //    //}
    //    //DataRow row = dt.NewRow();
    //    //row[1] = "<- Please Select ->";
    //    //row[0] = "00";
    //    //dt.Rows.InsertAt(row, 0);

    //    ddl.DataSource = dt;
    //    ddl.DataTextField = dt.Columns[1].ToString();
    //    ddl.DataValueField = dt.Columns[0].ToString();
    //    ddl.DataBind();
    //}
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
    DateTime from;
    DateTime to;
    private bool ProcessSalary(MySqlConnection con, string emp_no)
    {
        workeddays = 0;
        absents = 0;
        Rule_absents = 0;
        totalfueldays = 0;
        fueldays = 0;
        basicsalary = 0;
        tax_deduct_on = 0;
        paymentmode = "";



    
       

        int noofdays;//= DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
        int[] tempnoofdays = LCS.GetListOfDayss(to, from);
        noofdays = tempnoofdays.Count();

        qry = "SELECT Absents, Sundays,Holidays,Late,Leaves,ruleAbsents,Notout,Early,adjustmentLate,adjustmentAbsent,adjustmentRAbsent FROM hr_employeeattendanceprocess WHERE YEAR='" + ddlYear.SelectedValue + "' AND MONTH='" + ddlMonth.SelectedValue + "' AND emp_no='" + emp_no + "' ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@month",ddlMonth.SelectedValue),
                            new MySqlParameter("@emp_no",emp_no),
                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
        if (dt != null)
        {
            // int absentFromPolicy = ((__late - (__late % 3)) / 3) + ((__halfDay - (__halfDay % 2)) / 2) ;
            if (dt.Rows.Count > 0)
            {
                int adjustmentAbsent = 0; int adjustmentRAbsent = 0; int leaves = 0;
                if (dt.Rows[0]["adjustmentAbsent"].ToString() != "" && dt.Rows[0]["adjustmentAbsent"].ToString() != null)
                    adjustmentAbsent = Convert.ToInt16(dt.Rows[0]["adjustmentAbsent"]);
                if (dt.Rows[0]["adjustmentRAbsent"].ToString() != "" && dt.Rows[0]["adjustmentRAbsent"].ToString() != null)
                    adjustmentRAbsent = Convert.ToInt16(dt.Rows[0]["adjustmentRAbsent"]);
                if (dt.Rows[0]["Leaves"].ToString() != "" && dt.Rows[0]["Leaves"].ToString() != null)
                    leaves = Convert.ToInt16(dt.Rows[0]["Leaves"]);

                Sundays = Convert.ToInt16(dt.Rows[0]["Sundays"]);
                Holidays = Convert.ToInt16(dt.Rows[0]["Holidays"]);
                // workeddays = noofdays - Convert.ToInt16(dt.Rows[0]["Absents"]);
                if (Convert.ToInt16(dt.Rows[0]["Absents"]) <= adjustmentAbsent)
                {
                    absents = 0;
                }
                else
                {
                    absents = Convert.ToInt16(dt.Rows[0]["Absents"]) - adjustmentAbsent ;
                    if (absents < 0)
                    {
                        absents = 0;
                    }
                    //DateTime ghTo = Convert.ToDateTime("05/05/2022");
                    //DateTime after8 = Convert.ToDateTime("05/08/2022");
                    //DateTime after15 = Convert.ToDateTime("05/15/2022");
                    //DateTime after23 = Convert.ToDateTime("05/23/2022");
                    //if (appointment_date > ghTo && appointment_date < after8)
                    //{
                    //    absents += (appointment_date > ghTo ? Holidays + 1 : 0);
                    //}
                    //if (appointment_date > after8 && appointment_date < after15)
                    //{
                    //    absents += (appointment_date > after8 ? Holidays + 2 : 0);
                    //}
                }
                if (Convert.ToInt16(dt.Rows[0]["ruleAbsents"]) <= adjustmentRAbsent)
                {
                    Rule_absents = 0;
                }
                else
                {
                    Rule_absents = Convert.ToInt16(dt.Rows[0]["ruleAbsents"]) - adjustmentRAbsent;
                }

                if (Sundays + Holidays + Rule_absents + absents >= 30)
                {
                    workeddays = 0;
                    totalfueldays = 0;
                }
                else
                {
                    workeddays = noofdays - (absents + Rule_absents);
                    totalfueldays = noofdays - (Sundays + Holidays + absents + Rule_absents+leaves);
                }
                //fueldays = noofdays - (absents + Convert.ToInt16(dt.Rows[0]["Sundays"]) + adjustmentAbsent);      adjustment Absent has to be include in fuel days as per order of Mr. Asif 19 June 2017
                fueldays = noofdays - (absents + Sundays + Holidays + Rule_absents+leaves);
                fueldays = workeddays == 0 ? 0 : fueldays;
                basicsalary = LCS.GetCurrentSalary(con, emp_no, salarydate, out tax_deduct_on, out paymentmode);
                _params.Clear();
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        //qry = "SELECT SalaryAmount, IFNULL(AmtCash,0) amtcash FROM hr_employeesalarydetails WHERE emp_no=@emp_no AND  @salarydate BETWEEN EffectiveFrom AND IFNULL(EffectiveTo,'2099-08-28') ORDER BY CODE DESC LIMIT 1";
        //_params.Add(new MySqlParameter("@emp_no", emp_no));
        //_params.Add(new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

        //dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

        /* if (basicsalary > 0)
         {
             if (paymentmode != "C")
             {
                 if (tax_deduct_on > 0)
                 {


                 }
                 else
                 {

                 }
             }
             else
             {
                 cashamount = 0;
             }



             //Todo : Tax Calculation here.
             //cashamount = 

             return true;
         }*/

    }
    private void ProcessFixeddays_encashment(DateTime appdate)
    {
        if (fixed_extra_days)
        {
            int year = int.Parse(ddlYear.SelectedValue);
            int month = int.Parse(ddlMonth.SelectedValue);
            if (appdate.Year == year && appdate.Month == month)
            {
                if (fueldays > 10)
                {
                    fixed_extra_days_value = 1;
                }
                else
                {
                    fixed_extra_days_value = 0;
                }
            }
            else
            {
                if (fueldays <= 15)
                {
                    fixed_extra_days_value = 1;
                }
                else
                {
                    fixed_extra_days_value = 2;
                }

            }
        }



    }
    private bool ProcessCommission(MySqlConnection con, string emp_no)
    {
        dom_cash = 0;
        dom_credit = 0;
        local_cash = 0;
        local_credit = 0;
        dld = 0;
        pmcl = 0;
        INTL = 0;
        porter = 0;
        cod = 0;
        commamount = 0;
        CODKPIBonus = 0;
        CODKPIDeduction = 0;

        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@month",ddlMonth.SelectedValue),
                            new MySqlParameter("@emp_no",emp_no),
                        };

        qry = "SELECT CommType, SUM(Amount) Amount  FROM hr_employeecommissiondetails WHERE Emp_No=@emp_no AND year=@year AND MONTH=@month GROUP BY CommType";
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow crow in dt.Rows)
                {
                    commamount += Convert.ToDecimal(crow["Amount"]);

                    DataRow row = Ds.Tables[1].NewRow();
                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["type"] = "A";
                    row["Deduction_Type"] = @"\N";
                    row["Description"] = crow["CommType"].ToString() == "D" ? "Stickers-Domestic" : "Stickers-Local";
                    row["glcode"] = 172;
                    row["Amount"] = Convert.ToDecimal(crow["Amount"]);
                    Ds.Tables[1].Rows.Add(row);
                }
            }
        }

        List<string> routeIDs = con.QueryAsync<string>($@"SELECT r.RouteCode FROM hr_employeeroutecode r WHERE r.Emp_No = @emp AND r.citycode = @citycode AND r.ToDate IS NULL  And r.Codetype not in (3) ; ", new { @citycode = dropDownCity.SelectedValue.ToString(), @emp = emp_no }, commandTimeout: int.MaxValue).Result.ToList();
        if (routeIDs != null && routeIDs.Count > 0)
        {
           var  ObjCodKpi = con.Query<CODKPIModel>(@"SELECT cd.Cour_id, cd.CODBonus AS CODBonus,cd.CODDeduction AS CODDeduction FROM hr_codcommission cd 
WHERE cd.month= @month  AND cd.year= @year AND cd.City = @citycode AND cd.Cour_id IN @COUR ;", new { @COUR = routeIDs, @citycode = dropDownCity.SelectedValue.ToString(), @year = ddlYear.SelectedValue, @month = ddlMonth.SelectedValue }, commandTimeout: int.MaxValue).ToList();

            foreach (var item in ObjCodKpi)
            {
                if (item.CODBonus > 0 || item.CODDeduction > 0)
                {
                    DataRow row = Ds.Tables[1].NewRow();
                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["type"] = item.CODBonus > 0 ? "A" : "D";
                    row["Deduction_Type"] = item.CODBonus > 0 ? 23 : 8;
                    row["Description"] = item.CODBonus > 0 ? "COD KPI Incentive" : "COD KPI Deduction";
                    row["glcode"] = item.CODBonus > 0 ? 499 : 149;
                    row["Amount"] = item.CODBonus > 0 ? item.CODBonus : item.CODDeduction;
                   
                    CODKPIBonus += item.CODBonus;
                    CODKPIDeduction += item.CODDeduction;
                    Ds.Tables[1].Rows.Add(row);

                }
            }
        }



        qry = $@"SELECT IFNULL(SUM((DOM_CREDIT+LOCAL_CREDIT+LOCAL_DLD+DomesticDelivery+INTL_CREDIT+COD+OVERNIGHT+YB1KG+YB2KG+YB5KG+YB10KG+YB15KG+YB25KG+FLAYER+DETAIN+OVERLAND+PREPAID+LOVELINE+INTL_CASH+OLE_Credit_Booking+OLE_Dispatch_Proper+OLE_Transit_Dispatch+OLE_Delivery_OPS+OLE_Delivery+MOFA_OTO+MOFA_OTD+Rms_Cod_Booking +
              `CEB_UpTo_2Kg` + `CEB_Above_2Kg` + `Cor_Economy_Booking` + `Cor_Ole_Booking` + `CASH_EXP_BKG_UpTo_2Kg` + `CASH_EXP_BKG_Above_2Kg` + `CASH_Leop_BOX_Above_2Kg`  + `CASH_Economy_Booking` + `CASH_OLE_Booking`+`Insurance_Com`
              ))+(SELECT IFNULL(SUM(Amount),0) FROM `hr_empcommadjdtl` WHERE YEAR = " + ddlYear.SelectedValue + " AND MONTH = " + ddlMonth.SelectedValue + " AND Emp_no = '" + emp_no + "'),0) - IFNULL(SUM(Retail_Deduction),0) As  Commission FROM hr_commissionprocess WHERE YEAR=" + ddlYear.SelectedValue + " AND MONTH=" + ddlMonth.SelectedValue + " AND emp_no= '" + emp_no + "' ";

        // qry = "SELECT IFNULL(SUM((DOM_CREDIT+LOCAL_CREDIT+LOCAL_DLD+DomesticDelivery+INTL_CREDIT+COD+OVERNIGHT+YB1KG+YB2KG+YB5KG+YB10KG+YB15KG+YB25KG+FLAYER+DETAIN+OVERLAND+PREPAID+LOVELINE+INTL_CASH+OLE_Credit_Booking+OLE_Dispatch_Proper+OLE_Transit_Dispatch+OLE_Delivery_OPS+OLE_Delivery+MOFA_OTO+MOFA_OTD+Rms_Cod_Booking))+(SELECT IFNULL(SUM(Amount),0) FROM `hr_empcommadjdtl` WHERE YEAR = " + ddlYear.SelectedValue + " AND MONTH = " + ddlMonth.SelectedValue + " AND Emp_no = '" + emp_no + "'),0) Commission FROM hr_commissionprocess WHERE YEAR=" + ddlYear.SelectedValue + " AND MONTH=" + ddlMonth.SelectedValue + " AND emp_no= '" + emp_no + "' ";

        //        qry = @"SELECT IFNULL(SUM(DOM_CASH),0) DOM_CASH,
        //                  IFNULL(SUM(DOM_CREDIT),0) DOM_CREDIT,
        //                  IFNULL(SUM(LOCAL_CASH),0) LOCAL_CASH,
        //                  IFNULL(SUM(LOCAL_CREDIT),0) LOCAL_CREDIT,
        //                  IFNULL(SUM(LOCAL_DLD),0)LOCAL_DLD,
        //                  IFNULL(SUM(PMCL),0)PMCL,
        //                  IFNULL(SUM(INTL),0)INTL,
        //                  IFNULL(SUM(PORTER),0)PORTER,
        //                  IFNULL(SUM(COD),0)COD FROM hr_commissionprocess WHERE YEAR=@year AND MONTH=@month AND emp_no=@emp_no ";

        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                var curportal = 0;
                var city = "0";
                //dom_cash = Convert.ToInt32(dt.Rows[0]["DOM_CASH"]);
                //dom_credit = Convert.ToInt32(dt.Rows[0]["DOM_CREDIT"]);
                //local_cash = Convert.ToInt32(dt.Rows[0]["LOCAL_CASH"]);
                //local_credit = Convert.ToInt32(dt.Rows[0]["LOCAL_CREDIT"]);
                //dld = Convert.ToInt32(dt.Rows[0]["LOCAL_DLD"]);
                //pmcl = Convert.ToInt32(dt.Rows[0]["PMCL"]);
                //INTL = Convert.ToInt32(dt.Rows[0]["INTL"]);
                //cod = Convert.ToInt32(dt.Rows[0]["COD"]);
                foreach (DataRow dr in dt.Rows)
                {
                    //Porter
                    /*curportal = Convert.ToInt32(dr["PORTER"]);
                    city = dr["citycode"].ToString();
                    if (city == "001")
                    {
                        if (curportal >= 0 && curportal < 5000)
                        {
                            porter += 5000;
                        }
                    }
                    else
                    {
                        porter += curportal;
                    }*/

                    commamount += Convert.ToDecimal(dr["Commission"]);
                }
                //commamount += porter;

                //  commamount = Math.Round()

                DataRow row = Ds.Tables[1].NewRow();

                row["SalaryYear"] = ddlYear.SelectedValue;
                row["SalaryMonth"] = ddlMonth.SelectedValue;
                row["Emp_No"] = emp_no;
                row["type"] = "A";
                row["Deduction_Type"] = @"\N";
                row["Description"] = "Commission";
                row["glcode"] = 172;
                row["Amount"] = commamount; // change here
                Ds.Tables[1].Rows.Add(row);


                //if (dom_cash > 0 || dom_credit > 0 || local_cash > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL > 0 || porter > 0 || cod > 0)
                //{
                //    commamount += dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"]);
                //    commamount += dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"]);
                //    commamount += local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"]);
                //    commamount += local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"]);
                //    commamount += dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"]);
                //    commamount += pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"]);
                //    commamount += INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"]);
                //    commamount += porter;
                //    commamount += cod;

                //    for (int i = 0; i < 9; i++)
                //    {

                //        DataRow row = Ds.Tables[1].NewRow();

                //        row["Year"] = ddlYear.SelectedValue;
                //        row["Month"] = ddlMonth.SelectedValue;
                //        row["Emp_No"] = emp_no;
                //        row["type"] = "A";
                //        row["Deduction_Type"] = @"\N";

                //        if (i == 0 && (dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"])) > 0)
                //        {
                //            row["Description"] = "Domestic Cash";
                //            row["Amount"] = dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 1 && (dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"])) > 0)
                //        {
                //            row["Description"] = "Domestic Credit";
                //            row["Amount"] = dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 2 && (local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"])) > 0)
                //        {
                //            row["Description"] = "Local Cash";
                //            row["Amount"] = local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 3 && (local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"])) > 0)
                //        {
                //            row["Description"] = "Local Credit";
                //            row["Amount"] = local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 4 && (dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"])) > 0)
                //        {
                //            row["Description"] = "DLD";
                //            row["Amount"] = dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 5 && (pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"])) > 0)
                //        {
                //            row["Description"] = "PMCL";
                //            row["Amount"] = pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 6 && (INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"])) > 0)
                //        {
                //            row["Description"] = "INTL";
                //            row["Amount"] = INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"]);
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 7 && porter > 0)
                //        {
                //            row["Description"] = "Porter";
                //            row["Amount"] = porter;
                //            Ds.Tables[1].Rows.Add(row);
                //        }
                //        else if (i == 8 && cod > 0)
                //        {
                //            row["Description"] = "COD";
                //            row["Amount"] = cod;
                //            Ds.Tables[1].Rows.Add(row);
                //        }


                //    }
                //}
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        return true;

    }
    int[] present;
    int[] _DaysInMonth;
    private bool ProcessFuel(MySqlConnection con, string emp_no)
    {
        decimal fperday = 0;
        decimal famount = 0;
        fuelperday = 0;
        fuelamount = 0;
        extra_fuel_amt = 0;
        var tempMonth = 0;
        var tempyear = 0;
        famount = FuelAvrgPric;
        var fuelQuery = "";
        qry = "SELECT Fcode, Emp_No, Fuel_Pday, Fuel_mode,FromDate FROM hr_employeefueldetails  WHERE @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND emp_no=@emp_no ORDER BY CODE DESC LIMIT 1 ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                string fuelMode = string.Empty;
                foreach (DataRow dr in dt.Rows)
                {
                   // famount = 0;
                    fperday = Convert.ToDecimal(dr["Fuel_Pday"]);
                    fuelMode = dr["Fuel_mode"].ToString();
                 /*
                    DataRow[] _dr = fuel_prices.Select("type='" + dr["Fcode"] + "'");
                    if (_dr != null)
                    {
                        if (_dr.Count() > 0)
                        {
                           // famount = Convert.ToDecimal(_dr[0]["Price"]);
                        }
                        else
                        {
                           // famount = 0;
                        }
                    }
                    else
                    {
                     //   famount = 0;
                    }
                  */
                    // Code By Murtaza
                    #region Fuel Days Calulation for current month Recruits
                    var fromDate = Convert.ToDateTime(dr["FromDate"]);
                    int year = int.Parse(ddlYear.SelectedValue);
                    int month = int.Parse(ddlMonth.SelectedValue);
                    if (2022 == 2022 && 5 == 5)
                    {
                        int fDayCounter = 0;
                        List<int> presentDays = new List<int>();
                        qry = @"SELECT DISTINCT att.Day FROM hr_employeeattendance att
WHERE DATE(att.`CHECKTIME`) BETWEEN @from AND @to AND att.emp_no = @emp_no AND att.Status='N'
UNION 
SELECT DISTINCT DAY(adju.adjustmentDate) DAY FROM hr_employeeattandenceadjust adju
WHERE DATE(adju.adjustmentDate) BETWEEN @from AND @to AND adju.emp_no = @emp_no;";
                        var attDays = DAL.ExecuteDataTable(con, CommandType.Text, qry,
                            new MySqlParameter("@from", from.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@to", to.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@emp_no", emp_no));
                        if (attDays != null)
                        {
                            if (attDays.Rows.Count > 0)
                            {
                                foreach (DataRow _day in attDays.Rows)
                                {
                                    presentDays.Add(int.Parse(_day["Day"].ToString()));
                                }
                            }
                            present = presentDays.ToArray();
                        }
                        for (int monthDay = 0; monthDay < presentDays.Count(); monthDay++)
                        {
                            if (present[monthDay] == 26 || present[monthDay] == 27 || present[monthDay] == 28 || present[monthDay] == 29 || present[monthDay] == 30 || present[monthDay] == 31)
                            {
                                if (month - 1 == 0)
                                {
                                    tempMonth = 12;
                                    tempyear = year - 1; ;
                                }
                                else
                                {
                                    tempMonth = month - 1;
                                    tempyear = year;
                                }
                            }
                            else { 
                                tempMonth = month;
                                tempyear = year;
                            }


                            var __day = new DateTime(tempyear, tempMonth, present[monthDay]);

                            if (__day.DayOfWeek != DayOfWeek.Sunday && !_HolidaysCityWise.Contains(present[monthDay]) && presentDays.Contains(present[monthDay]))
                            {
                                if (dr["Fuel_mode"].ToString() == "PD")
                                {
                                    fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
                                             WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE limit 1;";
                                    var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);


                                    fuelamount += fperday * Convert.ToDecimal(dtt.Rows[0][2].ToString());


                                }

                                fDayCounter++;
                            }
                        }
                        totalfueldays = fDayCounter;
                        fueldays = fDayCounter;
                        #endregion
                    }

                    if (dr["Fuel_mode"].ToString() == "PD")
                    {
                        fuelperday += fperday;
                        // fuelamount += (fueldays * fperday) * famount;
                    }
                    else if (dr["Fuel_mode"].ToString() == "FL")
                    {

                        if (appointment_date.Month == month && appointment_date.Year == year)
                        {
                            _DaysInMonth = LCS.GetListOfDayss(to, appointment_date);
                        }
                        else
                        {
                            _DaysInMonth = LCS.GetListOfDayss(to, from);
                        }

                        fperday = (fperday / 30);

                        for (int i = 0; i < _DaysInMonth.Count(); i++)
                        {
                            if (_DaysInMonth[i] == 26 || _DaysInMonth[i] == 27 || _DaysInMonth[i] == 28 || _DaysInMonth[i] == 29 || _DaysInMonth[i] == 30 || _DaysInMonth[i] == 31)
                            {
                                if (month - 1 == 0)
                                {
                                    tempMonth = 12;
                                    tempyear = year - 1; 
                                }
                                else
                                {
                                    tempMonth = month - 1;
                                    tempyear = year;
                                }
                            }
                            else {
                                tempMonth = month;
                                tempyear = year;
                            }

                            var __day = new DateTime(tempyear, tempMonth, _DaysInMonth[i]);

                            fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
                                             WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE limit 1 ;";
                            var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);

                            fuelamount += fperday * Convert.ToDecimal(dtt.Rows[0][2].ToString());
                        }


                        //if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
                        //{
                        //    fueldays = 0;
                        //}
                        //else
                        //{
                        //    fueldays = fueldays + Sundays + Holidays;
                        //    fueldays = fueldays > 30 ? 30 : fueldays;
                        //    totalfueldays = fueldays;
                        //    fperday = (fperday / 30) * famount;
                        //} 

                        //fuelamount += (fueldays * fperday);
                    }
                    else if (dr["Fuel_mode"].ToString() == "FA")
                    {
                        if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
                        {
                            fueldays = 0;
                        }
                        else
                        {
                            fueldays = fueldays + Sundays + Holidays;
                            fueldays = fueldays > 30 ? 30 : fueldays;
                            totalfueldays = fueldays;
                        }

                        fuelamount = (fperday / 30) * totalfueldays;


                    }
                    else
                    {
                        try
                        {
                            if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
                            {
                                fueldays = 0;
                            }
                            else
                            {
                                fueldays = fueldays + Sundays + Holidays;
                            }
                            fuelamount += (fperday / totalfueldays) * fueldays;
                            fperday = (fperday / totalfueldays) / famount;
                        }
                        catch (DivideByZeroException)
                        {
                            fperday = 0;
                        }
                        fuelperday += fperday;
                        //  fuelamount += (fueldays * fperday) * famount;
                    }

                }
                if (extra_fuel > 0)
                {

                    extra_fuel_amt = extra_fuel * famount;
                }
                if (extra_days > 0)
                {
                    if (fuelMode == "FA")
                    {
                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
                        //  extra_fuel = (extra_days * (fperday / 30));
                        extra_fuel_amt += (extra_days * (fperday / 30));
                    }
                    else if (fuelMode == "PD")
                    {
                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
                        //  extra_fuel = extra_fuel + (extra_days * fperday);
                        extra_fuel_amt += (extra_days * fperday) * famount;
                    }
                    else if (fuelMode == "FL")
                    {
                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
                        extra_fuel_amt += (extra_days * fperday);
                    }
                }
            }
            else if (extra_fuel > 0)
            {
              /*  DataRow[] _dr = fuel_prices.Select("type='002'");
                if (_dr != null)
                {
                    if (_dr.Count() > 0)
                    {
                        famount = Convert.ToDecimal(_dr[0]["Price"]);
                        famount = Convert.ToDecimal(_dr[0]["Price"]);
                    }
                    else
                    {
                        famount = 0;
                    }
                }
                else
                {
                    famount = 0;
                } */
                extra_fuel_amt = extra_fuel * famount;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
        return true;
    }
    private void extras(MySqlConnection con, string emp_no)
    {
        shifthours = new TimeSpan();
        extra_hours = 0;
        extra_fuel = 0;
        extra_days = 0;
        extra_amount = 0;
        extra_amountTaxable = 0;


        #region Fixed Extras
        //** Calculation for Fixed Extras
        qry = $@"SELECT IFNULL(Amount,0) Amount ,f.`Extra_TypeID`,ex.`GLID`,ex.`IsTaxable`
FROM hr_employee_extras_fixed f
LEFT JOIN `hr_extratype` ex ON ex.`ETId` = f.`Extra_TypeID`
WHERE emp_no = @emp_no   AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1";
        //qry = "SELECT IFNULL(SUM(Amount),0) Amount FROM hr_employee_extras_fixed WHERE emp_no = @emp_no AND FromDate <= @salarydate ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
                        };

        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {

                decimal efAmount = Convert.ToDecimal(dt.Rows[0]["Amount"]);
                if (efAmount > 0)
                {
                    if (Convert.ToBoolean(dt.Rows[0]["IsTaxable"]))
                    {
                        extra_amountTaxable += efAmount;
                    }
                    else
                    {
                        extra_amount += efAmount;
                    }
                    DataRow row = Ds.Tables[1].NewRow();
                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Extra: " + ((LCS.EExtraType)Convert.ToInt32(dt.Rows[0]["Extra_TypeID"])).ToString();
                    row["Amount"] = efAmount;
                    row["type"] = "E";
                    row["glcode"] = Convert.ToInt32(dt.Rows[0]["GLID"]);
                    row["Deduction_Type"] = Convert.ToInt32(dt.Rows[0]["Extra_TypeID"]); // Deduction_Type only column name value is extratype (Deduction_Type = extratype)
                    Ds.Tables[1].Rows.Add(row);
                }


                if ((absents + Rule_absents) > 0)
                {
                    int noofabsents;
                    if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 28)
                    { noofabsents = 30; }
                    else
                    {
                        noofabsents = absents + Rule_absents;
                    }
                    var perday = Convert.ToDecimal(dt.Rows[0]["Amount"]) / 30;
                    deduction += noofabsents * perday;

                    DataRow row = Ds.Tables[1].NewRow();

                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Extras Absent(s) Deduction: ";
                    row["Amount"] = noofabsents * perday;
                    row["type"] = "D";
                    row["glcode"] = "152";
                    row["Deduction_Type"] = "ED";
                    Ds.Tables[1].Rows.Add(row);
                }
                else
                {
                    deduction += 0;
                }
            }
        }
        _params.Clear();
        #endregion

        #region ShifDefine
        qry = "SELECT Start_Time, End_Time FROM hr_shiftdetails WHERE CODE= (SELECT shiftcode FROM hr_employeeshifttimings WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1)";

        _params.Add(new MySqlParameter("@emp_no", emp_no));
        _params.Add(new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                if (TimeSpan.Parse(dt.Rows[0]["end_time"].ToString()) > TimeSpan.Parse(dt.Rows[0]["start_time"].ToString()))
                {
                    shifthours = TimeSpan.Parse(dt.Rows[0]["end_time"].ToString()) - TimeSpan.Parse(dt.Rows[0]["start_time"].ToString());
                }
                else
                {
                    TimeSpan dayend = new TimeSpan(24, 0, 0);
                    TimeSpan daystart = new TimeSpan(0, 0, 1);
                    shifthours = dayend - TimeSpan.Parse(dt.Rows[0]["start_time"].ToString());
                    shifthours = ((TimeSpan.Parse(dt.Rows[0]["end_time"].ToString()) - daystart) + shifthours).Add(new TimeSpan(0, 0, 0, 1));
                }

            }
            else
            {
                throw new ArgumentException("Shift not defined for Emp_no " + emp_no);
            }
        }
        else
        {
            throw new ArgumentException("Shift not defined for Emp_no " + emp_no);
        }
        #endregion
        
        #region Monthly Extras
        _params.Clear();
        qry = @"SELECT ex.emp_no,ex.extra_type, SUM(ex.`VALUE`) amt,et.`GLID`,et.`IsTaxable`
 FROM hr_employeeextras  ex
 INNER JOIN `hr_extratype` et ON et.`ETId` = ex.`Extra_type`
 WHERE ex.emp_no=@emp_no AND `YEAR`=@year AND `MONTH`=@month AND `Status`=2 GROUP BY ex.emp_no,`YEAR`,`MONTH`,ex.extra_type";

        _params.Add(new MySqlParameter("@emp_no", emp_no));
        _params.Add(new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));
        _params.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
        _params.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));

        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {


                foreach (DataRow dr in dt.Rows)
                {
                    if (Convert.ToInt32(dr["extra_type"]) == (int)LCS.EExtraType.Hour)
                    {
                        extra_hours += Convert.ToDecimal(dr["amt"]);
                    }
                    else if (Convert.ToInt32(dr["extra_type"]) == (int)LCS.EExtraType.Day)
                    {
                        extra_days += Convert.ToDecimal(dr["amt"]);
                    }
                    else if (Convert.ToInt32(dr["extra_type"]) == (int)LCS.EExtraType.Fuel)
                    {
                        extra_fuel += Convert.ToDecimal(dr["amt"]);
                    }
                    else
                    {
                        if (Convert.ToBoolean(dr["IsTaxable"]))
                        {
                            extra_amountTaxable += Convert.ToDecimal(dr["amt"]);
                        }
                        else
                        {
                            extra_amount += Convert.ToDecimal(dr["amt"]);
                        }
                        DataRow row = Ds.Tables[1].NewRow();
                        row["SalaryYear"] = ddlYear.SelectedValue;
                        row["SalaryMonth"] = ddlMonth.SelectedValue;
                        row["Emp_No"] = emp_no;
                        row["Description"] = "Extra: " + ((LCS.EExtraType)Convert.ToInt32(dr["extra_type"])).ToString();
                        row["Amount"] = Convert.ToDecimal(dr["amt"]);
                        row["type"] = "E";
                        row["glcode"] = Convert.ToInt32(dr["GLID"]);
                        row["Deduction_Type"] = dr["extra_type"].ToString(); // Deduction_Type only column name value is extratype (Deduction_Type = extratype)
                        Ds.Tables[1].Rows.Add(row);
                    }



                }



            }
        }


        #endregion

    }

    //private void extras(MySqlConnection con, string emp_no)
    //{
    //    shifthours = new TimeSpan();
    //    extra_hours = 0;
    //    extra_fuel = 0;
    //    extra_days = 0;
    //    extra_amount = 0;



    //    #region Fixed Extras
    //    //** Calculation for Fixed Extras
    //    qry = "SELECT IFNULL(Amount,0) Amount FROM hr_employee_extras_fixed WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1";
    //    //qry = "SELECT IFNULL(SUM(Amount),0) Amount FROM hr_employee_extras_fixed WHERE emp_no = @emp_no AND FromDate <= @salarydate ";
    //    List<MySqlParameter> _params = new List<MySqlParameter>()
    //                    {
    //                        new MySqlParameter("@emp_no",emp_no),
    //                        new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
    //                    };

    //    dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //    if (dt != null)
    //    {
    //        if (dt.Rows.Count > 0)
    //        {
    //            extra_amount += Convert.ToDecimal(dt.Rows[0]["Amount"]);
    //            if ((absents + Rule_absents) > 0)
    //            {
    //                var noofabsents = absents + Rule_absents;
    //                var perday = Convert.ToDecimal(dt.Rows[0]["Amount"]) / 30;
    //                deduction += noofabsents * perday;

    //                DataRow row = Ds.Tables[1].NewRow();

    //                row["SalaryYear"] = ddlYear.SelectedValue;
    //                row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                row["Emp_No"] = emp_no;
    //                row["Description"] = "Extras Absent(s) Deduction: ";
    //                row["Amount"] = noofabsents * perday;
    //                row["type"] = "D";
    //                row["glcode"] = "152";
    //                row["Deduction_Type"] = "ED";
    //                Ds.Tables[1].Rows.Add(row);
    //            }
    //            else
    //            {
    //                deduction += 0;
    //            }
    //        }
    //    }
    //    _params.Clear();
    //    #endregion
    //    #region Monthly Extras
    //    qry = "SELECT emp_no,extra_type, SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=@emp_no AND YEAR=@year AND MONTH=@month GROUP BY emp_no,YEAR,MONTH,extra_type";

    //    _params.Add(new MySqlParameter("@emp_no", emp_no));
    //    _params.Add(new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));
    //    _params.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
    //    _params.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));

    //    dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //    if (dt != null)
    //    {
    //        if (dt.Rows.Count > 0)
    //        {
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                if (dr["extra_type"].ToString().Trim() == "H")
    //                {
    //                    extra_hours += Convert.ToDecimal(dr["amt"]);
    //                }
    //                if (dr["extra_type"].ToString().Trim() == "D")
    //                {
    //                    extra_days += Convert.ToDecimal(dr["amt"]);
    //                }
    //                if (dr["extra_type"].ToString().Trim() == "F")
    //                {
    //                    extra_fuel += Convert.ToDecimal(dr["amt"]);
    //                }
    //                if (dr["extra_type"].ToString().Trim() == "A")
    //                {
    //                    extra_amount += Convert.ToDecimal(dr["amt"]);
    //                }
    //            }
    //            _params.Clear();
    //            #endregion
    //            qry = "SELECT Start_Time, End_Time FROM hr_shiftdetails WHERE CODE= (SELECT shiftcode FROM hr_employeeshifttimings WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC limit 1)";

    //            _params.Add(new MySqlParameter("@emp_no", emp_no));
    //            _params.Add(new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")));

    //            dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //            if (dt != null)
    //            {
    //                if (dt.Rows.Count > 0)
    //                {
    //                    if (TimeSpan.Parse(dt.Rows[0]["end_time"].ToString()) > TimeSpan.Parse(dt.Rows[0]["start_time"].ToString()))
    //                    {
    //                        shifthours = TimeSpan.Parse(dt.Rows[0]["end_time"].ToString()) - TimeSpan.Parse(dt.Rows[0]["start_time"].ToString());
    //                    }
    //                    else
    //                    {
    //                        TimeSpan dayend = new TimeSpan(24, 0, 0);
    //                        TimeSpan daystart = new TimeSpan(0, 0, 1);
    //                        shifthours = dayend - TimeSpan.Parse(dt.Rows[0]["start_time"].ToString());
    //                        shifthours = ((TimeSpan.Parse(dt.Rows[0]["end_time"].ToString()) - daystart) + shifthours).Add(new TimeSpan(0, 0, 0, 1));
    //                    }

    //                }
    //                else
    //                {
    //                    throw new ArgumentException("Shift not defined for Emp_no " + emp_no);
    //                }
    //            }
    //            else
    //            {
    //                throw new ArgumentException("Shift not defined for Emp_no " + emp_no);
    //            }
    //        }
    //    }
    //    else
    //    {
    //    }
    //}
    private void ProcessPartTime(MySqlConnection con, string emp_no)
    {
        PartTime = 0;
        qry = "SELECT Amount FROM hr_employee_parttime WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
                             };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                PartTime = Convert.ToDecimal(dt.Rows[0]["Amount"]);
                if ((absents + Rule_absents) > 0)
                {
                    var noofabsents = absents + Rule_absents;
                    var perday = Convert.ToDecimal(dt.Rows[0]["Amount"]) / 30;
                    deduction += noofabsents * perday;

                    DataRow row = Ds.Tables[1].NewRow();
                    //152 glcode
                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Partime Absent(s) Deduction: ";
                    row["Amount"] = Convert.ToDecimal(noofabsents * perday);
                    row["type"] = "D";
                    row["Deduction_Type"] = "PA";
                    row["glcode"] = "152";
                    //  row["Allow_Code"] = "152";
                    Ds.Tables[1].Rows.Add(row);
                }
                else
                {
                    deduction += 0;
                }
            }
        }
    }
    //talha need to work here 
    private decimal allownce_deduction = 0;
    private void allowance_deduction(MySqlConnection con, string emp_no)
    {
        allownce_deduction = 0;
        if (emp_no == "00000000008448")
        {
            emp_no = emp_no;
        }
        decimal percent_amt = 0;
        decimal allowance_deduction_amount = 0;
        allowance = 0;
        int conditioncount = 0;
        //  deduction = 0;

        if (dt_allowance_ded != null)
        {
            if (dt_allowance_ded.Rows.Count > 0)
            {
                foreach (DataRow dr in dt_allowance_ded.Rows)
                {
                    percent_amt = 0;
                    percent_amt = (basicsalary + cashamount) * Convert.ToDecimal(dr["Pct_Amount"]) / 100;
                    allowance_deduction_amount = percent_amt + Convert.ToDecimal(dr["Fix_Amount"]);

                    if (dr["Type"].ToString() == "A")
                    {
                        allowance += allowance_deduction_amount;
                        if ((absents + Rule_absents) > 0)
                        {
                            if (dr["exclude_absent"].ToString() != "N")
                            {
                                if (dr["exclude_absent"].ToString() == "Q")
                                {
                                    conditioncount = 4;
                                }
                                else
                                {
                                    conditioncount = 30;
                                }
                                decimal dedcount = 0;
                                decimal percount = allowance_deduction_amount / conditioncount;
                                if (dr["exclude_absent"].ToString() == "Q")
                                {
                                    if ((absents + Rule_absents) >= 4)
                                    {
                                        dedcount = allowance_deduction_amount;
                                    }
                                    else
                                    {
                                        if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 28)
                                        { dedcount = 30 * percount; }
                                        else
                                        {
                                            dedcount = (absents + Rule_absents) * percount;
                                        }
                                    }
                                }
                                else
                                {
                                    if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 28)
                                    { dedcount = 30 * percount; }
                                    else
                                    {
                                        dedcount = (absents + Rule_absents) * percount;
                                    }
                                }

                                allownce_deduction += dedcount;

                                DataRow rrow = Ds.Tables[1].NewRow();

                                rrow["SalaryYear"] = ddlYear.SelectedValue;
                                rrow["SalaryMonth"] = ddlMonth.SelectedValue;
                                rrow["Emp_No"] = emp_no;
                                if (dr["Code"] != DBNull.Value)
                                {
                                    if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                                    {
                                        rrow["Allow_Code"] = dr["Code"].ToString();
                                    }
                                }
                                if (dr["glcode"] != DBNull.Value)
                                {
                                    if (!string.IsNullOrEmpty(dr["glcode"].ToString()))
                                    {
                                        rrow["glcode"] = dr["glcode"].ToString();
                                    }
                                }
                                rrow["Description"] = "Allowance Absent(s) Deduction: " + dr["FullName"].ToString();
                                rrow["Amount"] = dedcount;
                                rrow["type"] = "D";
                                rrow["Deduction_Type"] = "AD";
                                Ds.Tables[1].Rows.Add(rrow);
                            }


                        }

                    }
                    if (dr["Type"].ToString() == "D")
                    {
                        allownce_deduction += allowance_deduction_amount;
                    }
                    DataRow row = Ds.Tables[1].NewRow();
                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    if (dr["Code"] != DBNull.Value)
                    {
                        if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                        {
                            row["Allow_Code"] = dr["Code"].ToString();
                        }
                    }
                    if (dr["glcode"] != DBNull.Value)
                    {
                        if (!string.IsNullOrEmpty(dr["glcode"].ToString()))
                        {
                            row["glcode"] = dr["glcode"].ToString();
                        }
                    }
                    row["type"] = dr["Type"].ToString() == "A" ? "A" : "D";
                    row["Description"] = (dr["Type"].ToString() == "A" ? "Allowance: " : "Deduction: ") + dr["FullName"].ToString();
                    row["Amount"] = allowance_deduction_amount;
                    row["Deduction_Type"] = "AD";
                    Ds.Tables[1].Rows.Add(row);
                }
            }
        }
        allowance_deduction_amount = 0;
        conditioncount = 0;
        // qry = "SELECT b.fullname, Emp_No, b.type, b.Pct_Amount, b.Fix_Amount,b.exclude_absent,b.Code, b.glcode FROM hr_employeead_details a INNER JOIN hr_allow_ded_details b ON a.ad_code = b.code WHERE emp_no=@emp_no AND @salarydate BETWEEN EffectiveFrom AND IFNULL(EffectiveTo,'2099-08-28') ORDER BY b.code";
        qry = @"SELECT b.fullname, Emp_No, b.type, b.Pct_Amount, b.Fix_Amount,b.exclude_absent,b.Code,b.glcode FROM hr_employeead_details a 
 INNER JOIN hr_allow_ded_details b ON a.ad_code = b.code 
 WHERE emp_no = @emp_no AND DATE(a.EffectiveFrom) <= @salarydate AND a.`EffectiveTo` IS NULL ORDER BY b.code;";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    percent_amt = 0;
                    percent_amt = (basicsalary + cashamount) * Convert.ToDecimal(dr["Pct_Amount"]) / 100;
                    allowance_deduction_amount = percent_amt + Convert.ToDecimal(dr["Fix_Amount"]);
                    if (dr["Type"].ToString() == "A")
                    {
                        allowance += allowance_deduction_amount;
                        if ((absents + Rule_absents) > 0)
                        {
                            if (dr["exclude_absent"].ToString() != "N")
                            {
                                if (dr["exclude_absent"].ToString() == "Q")
                                {
                                    conditioncount = 4;
                                }
                                else
                                {
                                    conditioncount = 30;
                                }
                                decimal dedcount = 0;
                                decimal percount = allowance_deduction_amount / conditioncount;
                                if (dr["exclude_absent"].ToString() == "Q")
                                {
                                    if ((absents + Rule_absents) >= 4)
                                    {
                                        dedcount = allowance_deduction_amount;
                                    }
                                    else
                                    {
                                        if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 28)
                                        { dedcount = 30 * percount; }
                                        else
                                        {
                                            dedcount = (absents + Rule_absents) * percount;
                                        }
                                    }
                                }
                                else
                                {
                                    if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 28)
                                    { dedcount = 30 * percount; }
                                    else
                                    {
                                        dedcount = (absents + Rule_absents) * percount;
                                    }
                                }


                                allownce_deduction += dedcount;

                                DataRow rrow = Ds.Tables[1].NewRow();

                                rrow["SalaryYear"] = ddlYear.SelectedValue;
                                rrow["SalaryMonth"] = ddlMonth.SelectedValue;
                                rrow["Emp_No"] = emp_no;
                                if (dr["Code"] != DBNull.Value)
                                {
                                    if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                                    {
                                        rrow["Allow_Code"] = dr["Code"].ToString();
                                    }
                                }
                                if (dr["glcode"] != DBNull.Value)
                                {
                                    if (!string.IsNullOrEmpty(dr["glcode"].ToString()))
                                    {
                                        rrow["glcode"] = dr["glcode"].ToString();
                                    }
                                }
                                rrow["Description"] = "Allowance Absent(s) Deduction: " + dr["FullName"].ToString();
                                rrow["Amount"] = dedcount;
                                rrow["type"] = "D";
                                rrow["Deduction_Type"] = "AD";
                                Ds.Tables[1].Rows.Add(rrow);
                            }


                        }

                    }
                    if (dr["Type"].ToString() == "D")
                    {
                        allownce_deduction += allowance_deduction_amount;
                    }
                    DataRow row = Ds.Tables[1].NewRow();
                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    if (dr["Code"] != DBNull.Value)
                    {
                        if (!string.IsNullOrEmpty(dr["Code"].ToString()))
                        {
                            row["Allow_Code"] = dr["Code"].ToString();
                        }
                    }
                    if (dr["glcode"] != DBNull.Value)
                    {
                        if (!string.IsNullOrEmpty(dr["glcode"].ToString()))
                        {
                            row["glcode"] = dr["glcode"].ToString();
                        }
                    }
                    row["type"] = dr["Type"].ToString() == "A" ? "A" : "D";
                    row["Description"] = (dr["Type"].ToString() == "A" ? "Allowance: " : "Deduction: ") + dr["FullName"].ToString();
                    row["Amount"] = allowance_deduction_amount;
                    row["Deduction_Type"] = "AD";
                    Ds.Tables[1].Rows.Add(row);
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
    private void ProcessLoan(MySqlConnection con, string emp_no)
    {
        loan = 0;
        loan_balance = 0;
        decimal Installment_amt = 0;
        decimal balance = 0;

        qry = @"SELECT LD_No, Emp_No, loancode, l.fullname, DisbursedDate, DisbursedAmount, DeductionInstallments, DeductionStartDate,
                (SELECT IFNULL(SUM(DeductionAmount),0) paid  FROM hr_employeeloandeduction b WHERE b.emp_no=a.Emp_No AND b.ld_no=a.LD_No ) 
                paid FROM hr_employeeloandisbursed a INNER JOIN hr_loantypes l ON a.LoanCode=l.Code where a.emp_no=@emp_no AND a.LoanCode <> '009'  AND a.DeductionStartDate <= @salarydate ";

        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),

                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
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

                        loan += Installment_amt;
                        loan_balance += Convert.ToDecimal(dr["DisbursedAmount"]) - (Convert.ToDecimal(dr["paid"]) + Installment_amt);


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


                    /*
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
                                false,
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
                    */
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
        qry = "SELECT Amount FROM hr_advance_salary WHERE emp_no=@emp_no AND YEAR=@year AND MONTH=@month AND STATUS='A'";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@month",ddlMonth.SelectedValue),

                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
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
    private void Process_penalty_fine(MySqlConnection con, string emp_no)
    {
        PenaltyDeduction = 0;
        qry = "SELECT hpf.amount,hpf.Remarks,hpf.Type FROM hr_penalty_fine hpf WHERE DATE(hpf.FineDate) BETWEEN @from AND @to AND hpf.code = @emp_no";

        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@from",from.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@to",to.ToString("yyyy-MM-dd")),

                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    PenaltyDeduction += Convert.ToDecimal(dr["amount"]);
                    DataRow row = Ds.Tables[1].NewRow();

                    row["SalaryYear"] = ddlYear.SelectedValue;
                    row["SalaryMonth"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Penalty/Fine: " + dr["Remarks"];
                    row["Amount"] = Convert.ToDecimal((dr["amount"]));
                    row["type"] = "D";
                    row["glcode"] = 149;
                    row["Deduction_Type"] = dr["type"].ToString();
                    Ds.Tables[1].Rows.Add(row);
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
    private decimal getgrosspay(MySqlConnection con, string emp_no)
    {
        var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
        grosspay = 0;
        total_deductions = 0;
        decimal perday = 0;
        decimal perhour = 0;
        cashamount = 0;
        tax = 0;

        perday = (basicsalary + cashamount) / 30;
        perhour = perday / Convert.ToDecimal(shifthours.TotalHours == 0 || shifthours.TotalHours > 8 || (shifthours.TotalHours > 4 && shifthours.TotalHours < 8) ? 8 : shifthours.TotalHours);

        //Getting Extra Days salaries City wise
        if (fixed_extra_days)
        {
            extra_days += fixed_extra_days_value;
        }

        // Calculate Extras
        extra_days_amt = perday * extra_days;
        extra_hours_amt = perhour * extra_hours;

        // ** change by Faheem on 1-3-2016
        // currentsalary = (30 - (absents + Rule_absents)) * perday;
        currentsalary = basicsalary + cashamount;
        if (workeddays == 0)
        {
            absentamount = 30 * perday;
        }
        else
        {
            absentamount = ((absents + Rule_absents) >= 28 ? 30 : (absents + Rule_absents)) * perday;

        }

        //**** Calculate Gross Pay ***//
        grosspay += basicsalary;
        grosspay += cashamount;
        //grosspay += overtime;
        grosspay += fuelamount;
        grosspay += commamount;
        grosspay += extra_days_amt;
        grosspay += extra_fuel_amt;
        grosspay += extra_hours_amt;
        grosspay += extra_amount;
        grosspay += allowance;
        grosspay += PartTime;
        grosspay += CODKPIBonus;
        //absentamount += allownce_deduction;

        deduction += allownce_deduction; // revert above code .
        //**** Calculate Total Deductions ****/

        total_deductions += absentamount;
        total_deductions += deduction;
        total_deductions += loan;
        total_deductions += Advance_salary;
     //   total_deductions += CODKPIDeduction;
      //  total_deductions += fuelCardUsage;
        // total_deductions += tax;

        //**** Calculation of Bank and Cash amount.
        Amount_bank = 0;
        amount_cash = 0;
        var monthly_deduction = absentamount + deduction + loan + Advance_salary;
        var emptype = LCS.GetEmployeeType(emp_no, con);

        if (paymentmode != "C")
        {
            if (tax_deduct_on > 0)
            {
                /* cashamount = basicsalary - tax_deduct_on;
                 basicsalary = tax_deduct_on;
                 var yearlysalary = tax_deduct_on * 12;
                 var slab = tax_slabs.AsEnumerable()
                             .Where(a => Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(Convert.ToInt32(yearlysalary))).SingleOrDefault();
                 var Pct_Amount = 0m;
                 var Fix_Amount = 0m;
                 var LimitFrom = 0m;
                 if (slab != null)
                 {
                     Pct_Amount = slab.Field<decimal>("Pct_Amount");
                     Fix_Amount = slab.Field<decimal>("Fix_Amount");
                     LimitFrom = slab.Field<decimal>("LimitFrom");
                 }
                 tax = (yearlysalary - LimitFrom) + 1;
                 tax = (tax * Pct_Amount) / 100;
                 tax = tax + Fix_Amount;
                 tax = tax / 12;
                 total_deductions += tax;

                 var totalcash = cashamount + fuelamount + commamount + extra_days_amt + extra_fuel_amt + extra_hours_amt + extra_amount + allowance + PartTime;
                 Amount_bank = basicsalary - tax;
                 if (monthly_deduction >= totalcash)
                 {
                     monthly_deduction = monthly_deduction - totalcash;
                     amount_cash = 0;
                     Amount_bank = Amount_bank - monthly_deduction;
                 }
                 else
                 {

                     amount_cash = totalcash - monthly_deduction;
                     //Amount_bank = basicsalary;
                 }*/

            }
            else
            {
                cashamount = 0;

                amount_cash += fuelamount > 0 ? fuelamount : 0;
                amount_cash += commamount;
                amount_cash += extra_days_amt;
                amount_cash += extra_fuel_amt;
                amount_cash += extra_hours_amt;
                amount_cash += extra_amount;
                amount_cash += CODKPIBonus;

                DateTime fiscalSDate = LCS.StartDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
                DateTime fiscalESDate = LCS.EndDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
                Array noOfMonths = LCS.GetMonths(fiscalSDate, Convert.ToDateTime(ddlMonth.SelectedValue.ToString() + "/01/" + ddlYear.SelectedValue.ToString()));

                string fDate = noOfMonths.Length > 0 ? noOfMonths.GetValue(0).ToString() : fiscalSDate.ToString("yyyy-MM-dd");
                string tDate = noOfMonths.Length > 0 ? noOfMonths.GetValue(noOfMonths.Length - 1).ToString() : fiscalESDate.ToString("yyyy-MM-dd");
                Array forwardNoOfMonths = LCS.GetMonths(Convert.ToDateTime(ddlMonth.SelectedValue.ToString() + "/01/" + ddlYear.SelectedValue.ToString()), fiscalESDate);
                decimal previousExtra_Amount_Taxable = 0;
                decimal previoustax = 0;
                decimal previousSalary = 0;
                
                // CODE CHANGE BY ASIF FOR TAX SLAB
                decimal medicalAllownce = con.QueryFirstOrDefault<decimal>($@"SELECT  IFNULL(al.Fix_Amount,0)  
                FROM hr_employeead_details ad 
                INNER JOIN hr_allow_ded_details al ON al.Code = ad.AD_Code 
                WHERE  ad.EffectiveTo IS NULL  AND al.FullName  LIKE '%MEDICAL%' AND al.Type = 'A' AND al.ShortName = 'MD'
                 AND ad.Emp_No = '{emp_no}'");

               
                if (forwardNoOfMonths.Length < 12)
                {
                    string previousTaxqry = $@"SELECT IFNULL(SUM(tax),0) AS PaidTax
                 , IFNULL(SUM(`Extra_Amount_Taxable`),0) AS Paid_Extra_Amount
                ,IFNULL(SUM(IF(s.`CashPayment`=0, (s.`currentsalary`+s.`PT_Amount`+(s.`Allowances` - {medicalAllownce}  )) , (s.`amount_bank`+s.`Tax`) )),0) AS PaidSalary
                FROM `hr_salaryprocessed_hdr` s
                WHERE  s.`Payment_Mode` <> 'Cash' AND s.`Emp_No` = '{emp_no}' AND
                DATE(CONCAT(s.`SalaryYear`, '-', s.`SalaryMonth`, '-', '01'))
                BETWEEN '{fDate}' AND '{tDate}'; ";

                    DataTable dtPreviousTaxAndSalary = DAL.ExecuteDataTable(con, CommandType.Text, previousTaxqry);
                    if (dtPreviousTaxAndSalary != null && dtPreviousTaxAndSalary.Rows.Count > 0)
                    {
                        previousExtra_Amount_Taxable = Convert.ToDecimal(dtPreviousTaxAndSalary.Rows[0]["Paid_Extra_Amount"]);
                        previoustax = Convert.ToDecimal(dtPreviousTaxAndSalary.Rows[0]["PaidTax"]);
                        previousSalary = Convert.ToDecimal(dtPreviousTaxAndSalary.Rows[0]["PaidSalary"]);
                    }
                }


                decimal remainingMonthSalary = (grosspay - (amount_cash + medicalAllownce)) * forwardNoOfMonths.Length;
                decimal SumTotalYearlySalary = previousSalary + remainingMonthSalary + previousExtra_Amount_Taxable + extra_amountTaxable;

                ///

                var yearlysalary = SumTotalYearlySalary;  //(grosspay- amount_cash) * 12;
                                                          // var slab = tax_slabs.AsEnumerable().Where(a => Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(Convert.ToInt32(yearlysalary))).SingleOrDefault();
                var slab = taxSlabList.Where(a => yearlysalary > a.LimitFrom && yearlysalary < a.LimitTo).FirstOrDefault();
                var Pct_Amount = 0m;
                var Fix_Amount = 0m;
                var LimitFrom = 0m;
                if (slab != null)
                {
                    Pct_Amount = slab.Pct_Amount;
                    Fix_Amount = slab.Fix_Amount;
                    LimitFrom = slab.LimitFrom;
                }
                tax = (yearlysalary - LimitFrom) + 1;
                tax = (tax * Pct_Amount) / 100;
                tax = tax + Fix_Amount;
                tax = tax - previoustax;
                tax = tax / forwardNoOfMonths.Length;
                tax = tax < 0 ? 0 : tax;

                grosspay += extra_amountTaxable;
                // code add by uzair for consultant employee tax
                if (emptype.EmpType == "005")
                {
                    tax = emptype.IsFiler ? ((grosspay - amount_cash) * 11) / 100 : ((grosspay - amount_cash) * 22) / 100;
                }
                total_deductions += tax;
                Amount_bank = grosspay - amount_cash;
                Amount_bank -= total_deductions;
                decimal tempDecution = PenaltyDeduction;
                tempDecution += fuelCardUsage;
                tempDecution += CODKPIDeduction;
                if (tempDecution > 0)
                {
                    tempDecution = (PenaltyDeduction + fuelCardUsage + CODKPIDeduction) - amount_cash;
                    amount_cash = amount_cash - (PenaltyDeduction + fuelCardUsage + CODKPIDeduction);
                    amount_cash = amount_cash <= 0 ? 0 : amount_cash;
                    Amount_bank = tempDecution > 0 ? Amount_bank - tempDecution : Amount_bank;
                }
                total_deductions += PenaltyDeduction;
                total_deductions += fuelCardUsage;
                total_deductions += CODKPIDeduction;




            }

        }
        else
        {
            cashamount = 0;
            grosspay += extra_amountTaxable;
            // code add by uzair for consultant employee tax
            if (emptype.EmpType == "005")
            {
                tax = emptype.IsFiler ? ((grosspay - amount_cash) * 11) / 100 : ((grosspay - amount_cash) * 22) / 100;
            }
            total_deductions += tax + PenaltyDeduction + fuelCardUsage + CODKPIDeduction;
            amount_cash = grosspay - total_deductions;

        }

        return grosspay;

    }
    private void ProcessFuelCardAmountPerDay(MySqlConnection con, string emp_no)
    {
        fuelCardUsage = 0;
        fuelCardQtyUsage = 0;
        qry = $@"SELECT f.`Emp_No`,f.`FuelCardNo`,f.`FromDate`,f.`ToDate` FROM `hr_fuelcarddetail` f 
WHERE f.emp_no=@emp_no
AND ( f.FromDate BETWEEN '2020-05-26' AND '{tmpenddt.ToString("yyyy-MM-dd")}' AND  MONTH(f.ToDate) = @month AND YEAR(f.ToDate)  = @year)
UNION
SELECT f.`Emp_No`,f.`FuelCardNo`,f.`FromDate`,f.`ToDate` FROM `hr_fuelcarddetail` f 
WHERE f.emp_no=@emp_no
AND ( f.FromDate BETWEEN '2020-05-26' AND '{tmpenddt.ToString("yyyy-MM-dd")}' OR  f.ToDate IS NULL) ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@month",ddlMonth.SelectedValue),
                        };
        DataTable dt1 = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt1 != null && dt1.Rows.Count > 0)
        {
            for (int i = 0; i < dt1.Rows.Count; i++)
            {
                string cardNo = dt1.Rows[i]["FuelCardNo"].ToString();


                string cardFromDate = Convert.ToDateTime(dt1.Rows[i]["FromDate"]) < tmpstartdt ? tmpstartdt.ToString("yyyy-MM-dd") : Convert.ToDateTime(dt1.Rows[i]["FromDate"]).ToString("yyyy-MM-dd");
                string cardToDate = dt1.Rows[i]["ToDate"] == DBNull.Value ? tmpenddt.ToString("yyyy-MM-dd") : Convert.ToDateTime(dt1.Rows[i]["ToDate"]).ToString("yyyy-MM-dd");

                qry = string.Empty;
                qry = $@"SELECT IFNULL(SUM(ft.`Quantity`),0) AS  GrossLiters, IFNULL(SUM(`GrossAmount`),0) AS  GrossAmount FROM `hr_fuel_transaction` ft 
WHERE ft.`CardNumber` = '{cardNo}' AND `DeliveryDate` BETWEEN '{cardFromDate}' AND '{cardToDate}';";
                DataTable dt2 = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                if (dt2 != null && dt2.Rows.Count > 0)
                {
                    fuelCardUsage += Convert.ToDecimal(dt2.Rows[0]["GrossAmount"]);
                    fuelCardQtyUsage += Convert.ToDecimal(dt2.Rows[0]["GrossLiters"]);
                }

            }

        }

    }
    private bool CheckDepartmentAlreadyProcessed(MySqlConnection con, string Department, string month, string year)
    {
        DataTable data = new DataTable();
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@dept", int.Parse(Department)),
                            new MySqlParameter("@month",int.Parse(month)),
                            new MySqlParameter("@year", int.Parse(year))
                        };
        qry = "select * from hr_salaryprocessed_hdr where Dept = @dept and SalaryMonth = @month and SalaryYear = @year";
        _params[0].Value = int.Parse(Department);
        _params[1].Value = int.Parse(month);
        _params[2].Value = int.Parse(year);
        data = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (data.Rows.Count > 0)
        {
            return true;
        }

        return false;

    }
    private bool CheckDeparmentStatus(MySqlConnection con, string Department, string month, string year, int commission, int noncommission, string cityID)
    {
        // hr_DeptSalaryProcessStatus
        DataTable data = new DataTable();

        string query = "select * from hr_DeptSalaryProcessStatus where Dept =" + Department + " and month = " + month + " and Year = " + year + " and cityID='" + cityID + "'";
        if (commission == 1)
            query += " and IsCommission=" + commission;
        if (noncommission == 1)
        {
            query += " and IsNonCommission=" + noncommission;
        }
        data = DAL.ExecuteDataTable(con, CommandType.Text, query);
        if (data.Rows.Count > 0)
        {
            return false;
        }

        return true;
    }
    private int CreateStatusDepartmentWise(MySqlConnection con, string Department, string month, string year, int commission, int noncommission, string cityID)
    {
        int result = 0;
        try
        {
            string selectQuery = @"select * from hr_DeptSalaryProcessStatus where month=" + month + " and year=" + year + " and Dept=" + Department + " and cityID='" + cityID + "'";
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, selectQuery);
            if (dt.Rows.Count == 0)
            {
                string query = @" insert into hr_DeptSalaryProcessStatus (month,year,Dept,IsCommission,IsNonCommission,cityID) VALUES (@month,@year,@dept,@iscomm,@isnoncomm,@cityID) ;";
                List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@month",ddlMonth.SelectedValue),
                            new MySqlParameter("@year",ddlYear.SelectedValue),
                            new MySqlParameter("@dept", Department),
                            new MySqlParameter("@iscomm", commission),
                            new MySqlParameter("@isnoncomm", noncommission),
                            new MySqlParameter("@cityID", cityID),                        };
                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query, _params.ToArray());
                result = noOfRowsInserted;
            }
            else
            {
                string query = @" update hr_DeptSalaryProcessStatus  set ";
                if (commission == 1)
                    query += "IsCommission=" + commission;
                if (noncommission == 1)
                {
                    if (commission == 1)
                        query += ", ";
                    query += " IsNonCommission=" + noncommission;
                }
                query += " where month=" + month + " and year=" + year + " and Dept=" + Department + " and cityID='" + cityID + "' ;";
                //List<MySqlParameter> _params = new List<MySqlParameter>()
                //        {
                //            new MySqlParameter("@month",ddlMonth.SelectedValue),
                //            new MySqlParameter("@year",ddlYear.SelectedValue),
                //            new MySqlParameter("@dept", Department),
                //            new MySqlParameter("@iscomm", commission),
                //            new MySqlParameter("@isnoncomm", noncommission),
                //        };
                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                result = noOfRowsInserted;
            }


        }
        catch (Exception ex)
        {
            throw;
        }
        finally
        {

            try
            {
                //foreach (string fileName in csvFiles)
                //{
                //    File.Delete(fileName);
                //}
            }
            catch
            {

            }


        }

        //  con.Close();
        return result;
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
    protected void validations(MySqlConnection con, DateTime salarydate, string department)
    {
        DataTable dt = new DataTable();
        string query = @"SELECT ed.Emp_No, DeptCode FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO " +
                        " INNER JOIN hr_advance_salary has ON he.EMP_NO = has.emp_no WHERE he.emp_status <> 'I' AND has.Year=" + ddlYear.SelectedValue + " AND has.Month='" + ddlMonth.SelectedValue + "' AND has.status<>'A'" +
                        " AND deptcode = '" + department + "' AND @salarydate  BETWEEN fromdate AND IFNULL(todate,'2099-08-28')";
        List<MySqlParameter> para = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, query, para.ToArray());
        if (dt != null && dt.Rows.Count > 0)
        {
            throw new ArgumentException("Pending advance salaries found.");
        }
        // Check salary Process date
        DateTime currentdate = DateTime.Now.Date;
        if (!(Convert.ToBoolean(WebConfigurationManager.AppSettings["OverrideSalaryGeneration"])))
        {
            if (!(currentdate.AddDays(1) >= salarydate))
            {
                throw new ArgumentException("Process Can not run on current working Month");
            }
        }



    }
    //    protected void dropDownCity_SelectedIndexChanged(object sender, EventArgs e)
    //    {
    //        if (dropDownCity.SelectedValue == "00")
    //        {
    //            rowDept.Visible = false;
    //            rowcommission.Visible = false;
    //        }
    //        else
    //        {
    //            chkHeaderAll.Checked = false;
    //            cbldepartments.Items.Clear();
    //            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, @"SELECT DISTINCT d.CODE, FullName FROM hr_department d
    //INNER JOIN `hr_employeedepartmentdetails` dp ON dp.`DeptCode` = d.`Code`  AND dp.`ToDate` IS NULL where city_id = '" + dropDownCity.SelectedValue + "' order by FullName asc");
    //            if (dt != null && dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow dr in dt.Rows)
    //                {
    //                    cbldepartments.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

    //                }
    //                cbldepartments.DataBind();
    //                rowDept.Visible = true;
    //                rowcommission.Visible = true;
    //            }
    //            else
    //            {
    //                rowDept.Visible = false;
    //                rowcommission.Visible = false;
    //            }
    //        }
    //    }
    protected void CreateVouchers(MySqlConnection con)
    {
        try
        {
            string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
            DataTable dtvouchers = DAL.ExecuteDataTable(con, CommandType.Text, "select SalaryMonth,SalaryYear,Emp_No from hr_salaryprocessed_hdr where IsProcessed=0 and Salarymonth=" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + "");
            if (dtvouchers.Rows.Count > 0)
            {
                foreach (DataRow dr in dtvouchers.Rows)
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandText = GLCatlog + "CreateJvForSalary";
                    cmd.CommandTimeout = 1000;
                    cmd.Parameters.AddWithValue("@smonth", Convert.ToInt32(dr["SalaryMonth"].ToString()));
                    cmd.Parameters.AddWithValue("@syear", Convert.ToInt32(dr["SalaryYear"].ToString()));
                    cmd.Parameters.AddWithValue("@empno", dr["Emp_No"].ToString());
                    var a = cmd.ExecuteNonQueryAsync();
                }

            }

        }
        catch (MySqlException exx)
        {
            ErrorLogger.LogError(exx);
            message(exx.Message, true);
        }



    }
    public int getUserStation()
    {
        int station = 0;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select TRIM(LEADING '0' FROM station_id) station  from  hr_city where Code =" + dropDownCity.SelectedValue;
            station = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return station;
    }
    public int GetBranchLocation()
    {
        int location = 0;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select TRIM(LEADING '0' FROM BranchLocation) BranchLocation  from  hr_city where Code =" + dropDownCity.SelectedValue;
            location = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return location;

    }
    public void AssignLeaves(MySqlConnection con, string _dept, DataSet _dss)
    {
        try
        {
            string query = @"select emp.EMP_NO,emp.APPOINT_DATE from hr_employeepersonaldetail emp join hr_employeedepartmentdetails dd
                            on emp.EMP_NO = dd.Emp_No join hr_department d on d.Code = dd.DeptCode
                            where emp.EMP_STATUS <> 'I' and emp.LEFT_DATE is null and dd.ToDate is null and d.Code=" + _dept;
            DataTable dt_emps = DAL.ExecuteDataTable(con, CommandType.Text, query);

            var list = dt_emps.AsEnumerable().Where(x => (x.Field<DateTime>("APPOINT_DATE").Month) != DateTime.Now.Month
                                                    && (x.Field<DateTime>("APPOINT_DATE").Year) != DateTime.Now.Year)
                       .Select(x => x.Field<string>("EMP_NO")).ToList();

            if (list != null)
            {
                if (list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        query = @"select * from TotalLeaves where Year=" + ddlYear.SelectedValue + " and Emp_no= '" + item + "' ";
                        DataTable dtTotalLeaves = DAL.ExecuteDataTable(con, CommandType.Text, query);
                        if (dtTotalLeaves.Rows.Count > 0)
                        {
                            query = @"update TotalLeaves set AlottedLeaves=AlottedLeaves+2.5 where Emp_no='" + item + "' and year=" + ddlYear.SelectedValue + "";
                            int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                        }
                        else
                        {
                            query = @"insert into TotalLeaves(Year,Emp_no,AlottedLeaves,RemainingLeaves,DeductedLeaves,IsActive) 
                            values(" + ddlYear.SelectedValue + ",'" + item + "',2.5,0,0,0) ";
                            int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                        }
                    }
                }
                if (dt_emps != null)
                {
                    if (list.Count != dt_emps.Rows.Count)
                    {
                        list = dt_emps.AsEnumerable().Where(x => (x.Field<DateTime>("APPOINT_DATE").Month) == DateTime.Now.Month
                                                    && (x.Field<DateTime>("APPOINT_DATE").Year) == DateTime.Now.Year)
                            .Select(x => x.Field<string>("EMP_NO")).ToList();
                        if (list.Count > 0)
                        {
                            foreach (var item in list)
                            {
                                var daysworked = _dss.Tables[0].AsEnumerable().Where(x => x.Field<string>("Emp_No") == item)
                                                .Select(x => x.Field<int>("WorkedDays"));
                                if (Convert.ToInt32(daysworked) > 1 && Convert.ToInt32(daysworked) < 11)
                                {
                                    query = @"insert into TotalLeaves(Year,Emp_no,AlottedLeaves,RemainingLeaves,DeductedLeaves,IsActive) 
                                    values(" + ddlYear.SelectedValue + ",'" + item + "',1,0,0,0) ";
                                    int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                                }
                                else if (Convert.ToInt32(daysworked) > 11 && Convert.ToInt32(daysworked) < 21)
                                {
                                    query = @"insert into TotalLeaves(Year,Emp_no,AlottedLeaves,RemainingLeaves,DeductedLeaves,IsActive) 
                                    values(" + ddlYear.SelectedValue + ",'" + item + "',2,0,0,0) ";
                                    int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                                }
                                else
                                {
                                    query = @"insert into TotalLeaves(Year,Emp_no,AlottedLeaves,RemainingLeaves,DeductedLeaves,IsActive) 
                                    values(" + ddlYear.SelectedValue + ",'" + item + "',2.5,0,0,0) ";
                                    int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query);
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error in Leave Processing", true);
        }

    }
    protected void CreateJournalVouchers(MySqlConnection con, string empno)
    {
        try
        {
            string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
            DataTable dtvouchers = DAL.ExecuteDataTable(con, CommandType.Text, "select SalaryMonth,SalaryYear,Emp_No from hr_salaryprocessed_hdr where IsProcessed=0  and SalaryMonth=" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + " and emp_no= '" + empno + "'"); //and IsReprocessed=1
            if (dtvouchers.Rows.Count > 0)
            {
                foreach (DataRow dr in dtvouchers.Rows)
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandText = GLCatlog + "CreateJvForSalary";//"sp_PostSalary";
                    cmd.CommandTimeout = 1000;
                    cmd.Parameters.AddWithValue("@smonth", Convert.ToInt32(dr["SalaryMonth"].ToString()));
                    cmd.Parameters.AddWithValue("@syear", Convert.ToInt32(dr["SalaryYear"].ToString()));
                    cmd.Parameters.AddWithValue("@empno", dr["Emp_No"].ToString());
                    //  cmd.Parameters.AddWithValue("@pType", "H");

                    var a = cmd.ExecuteReaderAsync();
                }

            }

        }
        catch (MySqlException exx)
        {

        }

    }



    //    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues)
    //    {
    //        ParentDeptList = new Dictionary<int, string>();
    //        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
    //        var bUnit = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
    //        string sqlQuery = $@"SELECT pd.`PDID`,pd.`PDName` FROM `hr_parentdepartment` pd
    //WHERE pd.`CompanyId` = 1 AND pd.`BUID` = {bUnit["BUnit"]} AND pd.`IsDeleted` =0
    //ORDER BY pd.`PDName` ASC";

    //        using (var con = DAL.GetConnection())
    //        {

    //            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery);
    //            while (reader.Read())
    //            {
    //                ParentDeptList.Add(Convert.ToInt32(reader["PDID"]), reader["PDName"].ToString());
    //                _departmentsList.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));

    //            }
    //        }


    //        return _departmentsList.ToArray();

    //    }
    //    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //    public static CascadingDropDownNameValue[] GetSubDepartments(string knownCategoryValues, string category)
    //    {
    //       // SubDeptIDs = new Dictionary<int, string>();
    //        List<CascadingDropDownNameValue> _SubdepartmentsList = new List<CascadingDropDownNameValue>();
    //        string sqlQuery = @"SELECT sd.`SDID`,sd.`FullName` AS SubDept FROM `hr_subdepartment` sd WHERE sd.`ParentID` = @pDeptID AND sd.`IsDeleted` =0 ORDER BY sd.`FullName`;";
    //        var PDID = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
    //        using (var con = DAL.GetConnection())
    //        {
    //            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@pDeptID", PDID["Department"]));
    //            while (reader.Read())
    //            {
    //              //  SubDeptIDs.Add(Convert.ToInt32(reader["SDID"]), reader["SubDept"].ToString());
    //                _SubdepartmentsList.Add(new CascadingDropDownNameValue(reader["SubDept"].ToString(), reader["SDID"].ToString()));

    //            }
    //        }


    //        return _SubdepartmentsList.ToArray();

    //    }

    //protected void ddlDepartments_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    int deptID = string.IsNullOrEmpty(ddlDepartments.SelectedValue) ? 0 : Convert.ToInt32(ddlDepartments.SelectedValue);
    //    string deptName = deptID ==0 ? string.Empty : ddlDepartments.SelectedItem.Text;
    //    ParentDeptList = new Dictionary<int, string>();
    //    ParentDeptList.Add(deptID, deptName);
    //}

    //    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    //    {

    //        BindParentDept();
    ////        if (string.IsNullOrEmpty(ddlBU.SelectedValue) || ddlBU.SelectedValue == "0")
    ////        {

    ////            rowDept.Visible = false;
    ////            rowcommission.Visible = false;
    ////        }
    ////        else
    ////        {


    ////            chkHeaderAll.Checked = false;
    ////            ddl_ParentDepart.Items.Clear();
    ////            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, $@"SELECT DISTINCT pd.`PDID`, pd.`PDName` AS  FullName 
    ////FROM hr_subdepartment sd
    ////INNER JOIN `hr_employeedepartmentdetails` dd ON dd.`DeptCode` = sd.`SDID`  AND dd.`ToDate` IS NULL
    ////INNER JOIN `hr_parentdepartment` pd ON sd.`ParentID` = pd.`PDID`
    ////INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = dd.`Emp_No`
    ////WHERE p.`LEFT_DATE` IS NULL AND p.`P_CITY_CODE` = '{dropDownCity.SelectedValue.ToString()}' AND pd.`BUID` = {Convert.ToInt32(ddlBU.SelectedValue)} 
    ////GROUP BY sd.`ParentID`
    ////ORDER BY pd.`PDName` ASC;");
    ////            if (dt != null && dt.Rows.Count > 0)
    ////            {
    ////                foreach (DataRow dr in dt.Rows)
    ////                {
    ////                    ddl_ParentDepart.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

    ////                }
    ////                ddl_ParentDepart.DataBind();
    ////                rowDept.Visible = false;
    ////                rowcommission.Visible = false;
    ////                ddl_ParentDepart_SelectedIndexChanged(null, null);
    ////            }
    ////            else
    ////            {
    ////                rowDept.Visible = false;
    ////                rowcommission.Visible = false;
    ////            }
    ////        }
    //    }

    //    protected void ddl_ParentDepart_SelectedIndexChanged(object sender, EventArgs e)
    //    {
    //        if (string.IsNullOrEmpty(ddl_ParentDepart.SelectedValue) || ddl_ParentDepart.SelectedValue == "0")
    //        {

    //            rowDept.Visible = false;
    //            rowcommission.Visible = false;
    //        }
    //        else
    //        {


    //            chkHeaderAll.Checked = false;
    //            cbldepartments.Items.Clear();
    //            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, $@"SELECT DISTINCT sd.`SDID`, sd.`FullName` AS  FullName 
    //FROM hr_subdepartment sd
    //INNER JOIN `hr_employeedepartmentdetails` dd ON dd.`DeptCode` = sd.`SDID`  AND dd.`ToDate` IS NULL
    //INNER JOIN `hr_parentdepartment` pd ON sd.`ParentID` = pd.`PDID`
    //INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = dd.`Emp_No`
    //WHERE p.`LEFT_DATE` IS NULL AND p.`P_CITY_CODE` = '{dropDownCity.SelectedValue.ToString()}' AND pd.`BUID` = {Convert.ToInt32(ddlBU.SelectedValue)} 
    //AND sd.parentID ='{ddl_ParentDepart.SelectedValue.ToString()}'  
    //ORDER BY pd.`PDName` ASC;");
    //            if (dt != null && dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow dr in dt.Rows)
    //                {
    //                    cbldepartments.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

    //                }
    //                cbldepartments.DataBind();
    //                rowDept.Visible = true;
    //                rowcommission.Visible = true;
    //            }
    //            else
    //            {
    //                rowDept.Visible = false;
    //                rowcommission.Visible = false;
    //            }
    //        }
    //    }

    protected void dropDownCity_SelectedIndexChanged1(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(dropDownCity.SelectedValue) || dropDownCity.SelectedValue =="00")
        {
            rowDept.Visible = false;
            rowcommission.Visible = false;
        }
        else
        {
            isExecutive = StateHelper.user_role == "023" ? 1 : 0;
            chkHeaderAll.Checked = false;
            cbldepartments.Items.Clear();
            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, $@"SELECT  sd.`SDID`, sd.`FullName` AS  FullName ,COUNT(dd.`Emp_No`)
FROM hr_subdepartment sd
INNER JOIN `hr_employeedepartmentdetails` dd ON dd.`DeptCode` = sd.`SDID`  AND dd.`ToDate` IS NULL
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = dd.`Emp_No`
WHERE p.`LEFT_DATE` IS NULL AND p.`IsExecutive`={isExecutive} AND  p.`P_CITY_CODE` = '" +dropDownCity.SelectedValue+ "' GROUP BY sd.`SDID` ORDER BY sd.`FullName` ASC ;");
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    cbldepartments.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

                }
                cbldepartments.DataBind();
                rowDept.Visible = true;
                rowcommission.Visible = true;
            }
            else
            {
                rowDept.Visible = false;
                rowcommission.Visible = false;
            }
        }
    }

    //private void BindBussinessUnitCombo()
    //{

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
    //        DataRow row = bussinessUnit.NewRow();
    //        row[1] = "Please Select";
    //        row[0] = "0";
    //        bussinessUnit.Rows.InsertAt(row, 0);
    //        if (bussinessUnit != null)
    //        {
    //            ddlBU.DataTextField = "Name";
    //            ddlBU.DataValueField = "BUID";
    //            ddlBU.DataSource = bussinessUnit;
    //            ddlBU.DataBind();
    //        }
    //    }
    //}

    //private void BindParentDept()
    //{
    //    using (var con = DAL.GetConnection())
    //    {

    //        var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true);


    //        ddl_ParentDepart.DataTextField = "PDName";
    //        ddl_ParentDepart.DataValueField = "PDID";
    //        ddl_ParentDepart.DataSource = ParentDeptList;
    //        ddl_ParentDepart.DataBind();


    //    }
    //}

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

    protected void bindZone()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT CODE, FullName  FROM `hr_regionalzones` WHERE CODE IN (SELECT `RZoneCode` FROM `hr_city` WHERE CODE IN  ({0}))", StateHelper.usercities));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            ddlZone.DataTextField = "FullName";
            ddlZone.DataValueField = "CODE";
            ddlZone.DataSource = dt;
            ddlZone.DataBind();
        }

    }

    protected  void bindCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;",ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "00";
            dt.Rows.InsertAt(row, 0);
            dropDownCity.DataTextField = "FullName";
            dropDownCity.DataValueField = "Code";
            dropDownCity.DataSource = dt;
            dropDownCity.DataBind();
        }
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



    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        bindCity();
    }
}




