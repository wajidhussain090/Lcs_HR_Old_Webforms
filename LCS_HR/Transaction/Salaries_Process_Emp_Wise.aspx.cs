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

public partial class Salaries_Process_Emp_Wise : Page
{
    private List<int> _HolidaysCityWise;
    DataSet Ds = new DataSet();
    DataSet DsDifference = new DataSet();
    DateTime salarydate = new DateTime();
    DataTable fuel_prices = new DataTable();

    DataTable dt_allowance_ded = new DataTable();
    DataTable commission_rate = new DataTable();
    List<TaxSlabList> taxSlabList = new List<TaxSlabList>();
    DataTable dt = new DataTable();
    int startday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDay"].ToString());
    int endday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthEndDay"].ToString());
    int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDiff"].ToString());
    DateTime tmpstartdt = new DateTime();
    DateTime tmpenddt = new DateTime();

    string qry = "";
    string Department = "";
    string Emp_code = string.Empty;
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
    int user_id = 0;
    decimal FuelAvrgPric = 0;
    decimal FuelAvrgPric1 = 0;
    DateTime appointment_date;

    //int TotalWorkedDays = 30;
    //int startday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDay"].ToString());
    //int endday = Convert.ToInt32(ConfigurationManager.AppSettings["MonthEndDay"].ToString());
    //int monthDiff = Convert.ToInt32(ConfigurationManager.AppSettings["MonthStartDiff"].ToString());
    decimal CODKPIBonus = 0;
    decimal CODKPIDeduction = 0;
    decimal totalfuelamount = 0;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee wise Salary Re-Process";
        DataRow dr = LCS.checkrights("003", "003", "010"); page_id = "003003010";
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


    private async Task<int> Tax_correct(DataSet ds, MySqlConnection con)
    {
        int result = 0;

        using (var trans = await con.BeginTransactionAsync())
        {
            try
            {
                foreach (DataTable _dataTable in ds.Tables)
                {
                    if (_dataTable.TableName == "hr_salaryprocessed_hdr" && _dataTable.Rows.Count > 0)
                    {

                        var taxDetails = _dataTable.AsEnumerable().Select(dr => new
                        {
                            Emp_No = dr.Field<string>("Emp_No"),
                            SalaryYear = dr.Field<int>("SalaryYear"),
                            SalaryMonth = dr.Field<int>("SalaryMonth"),
                            Payment_Mode = dr.Field<string>("Payment_Mode")
                        }).Distinct().ToList();
                        var excludedEmpNos = new List<string>
{
"00000000013203", "00000000013548", "00000000032787","00000000032864","00000000013203","00000000013548",
    "00000000032837", "00000000032838", "00000000032857",
    "00000000032861", "00000000032864", "00000000032865"
};

                        if (taxDetails.Any(td => !excludedEmpNos.Contains(td.Emp_No)))
                        {
                            if (taxDetails.Any(td => td.Payment_Mode != "Cash"))
                            {
                                // Create the temporary table in a single step
                                var createTempTableQuery = @"
                            DROP TEMPORARY TABLE IF EXISTS TempTax;
                            CREATE TEMPORARY TABLE TempTax (
                                emp_no VARCHAR(50),
                                Monthlysalary DECIMAL(10, 2),
                                Annualsalary DECIMAL(10, 2),
                                AnnualTax DECIMAL(10, 2),
                                MonthlyTax DECIMAL(10, 2)
                            );";
                                await con.ExecuteAsync(createTempTableQuery, transaction: trans);

                                // Bulk insert into the temporary table
                                foreach (var taxDetail in taxDetails)
                                {
                                    var insertIntoTempTableQuery = @"
                                INSERT INTO TempTax (emp_no, Monthlysalary, Annualsalary)
                                SELECT 
                                    hdr.emp_no, 
                                    hdr.FixGross - IFNULL(dtl.amount, 0) AS Monthlysalary, 
                                    (hdr.FixGross - IFNULL(dtl.amount, 0)) * 12 AS Annualsalary
                                FROM 
                                    hr_salaryprocessed_hdr hdr
                                LEFT JOIN 
                                    hr_salaryprocessed_dtl dtl ON hdr.emp_no = dtl.emp_no 
                                    AND dtl.salarymonth = @SalaryMonth 
                                    AND dtl.salaryyear = @SalaryYear 
                                    AND dtl.glcode = 167
                                WHERE 
                                    hdr.emp_no = @Emp_No 
                                    AND hdr.salarymonth = @SalaryMonth 
                                    AND hdr.salaryyear = @SalaryYear 
                                    AND hdr.payment_mode = @Payment_Mode";

                                    await con.ExecuteAsync(insertIntoTempTableQuery, new
                                    {
                                        SalaryMonth = taxDetail.SalaryMonth,
                                        SalaryYear = taxDetail.SalaryYear,
                                        Emp_No = taxDetail.Emp_No,
                                        Payment_Mode = taxDetail.Payment_Mode
                                    }, transaction: trans);
                                }

                                // Update the TempTax table with tax calculations
                                var updateTaxCalculationQuery = @"
                            UPDATE TempTax
                            SET AnnualTax = CASE
                                WHEN Annualsalary <= 600000 THEN 0
                                WHEN Annualsalary <= 1200000 THEN (0.05 * (Annualsalary - 600000))
                                WHEN Annualsalary <= 2200000 THEN (30000 + 0.15 * (Annualsalary - 1200000))
                                WHEN Annualsalary <= 3200000 THEN (180000 + 0.25 * (Annualsalary - 2200000))
                                WHEN Annualsalary <= 4100000 THEN (430000 + 0.30 * (Annualsalary - 3200000))
                                ELSE (700000 + 0.35 * (Annualsalary - 4100000))
                            END,
                            MonthlyTax = AnnualTax / 12;";
                                await con.ExecuteAsync(updateTaxCalculationQuery, transaction: trans);

                                // Bulk update the hr_salaryprocessed_hdr table with MonthlyTax and other fields
                                //foreach (var taxDetail in taxDetails)
                                //{
                                //    var updateSalaryHdrQuery = @"
                                //UPDATE hr_salaryprocessed_hdr hdr
                                //JOIN TempTax tt ON hdr.emp_no = tt.emp_no
                                //SET 
                                //    hdr.tax = tt.MonthlyTax,
                                //    hdr.NetPay = hdr.Grosspay - hdr.Total_deduction - tt.MonthlyTax,
                                //    hdr.amount_bank = hdr.fixgross - tt.MonthlyTax,
                                //    hdr.amount_cash = hdr.NetPay - hdr.amount_bank,
                                //    hdr.Total_deduction = hdr.Total_deduction + tt.MonthlyTax
                                //WHERE hdr.emp_no = @Emp_No
                                //AND hdr.salaryyear = @SalaryYear
                                //AND hdr.salarymonth = @SalaryMonth";

                                //    result = await con.ExecuteAsync(updateSalaryHdrQuery, new
                                //    {
                                //        Emp_No = taxDetail.Emp_No,
                                //        SalaryYear = taxDetail.SalaryYear,
                                //        SalaryMonth = taxDetail.SalaryMonth
                                //    }, transaction: trans);

                                // Define the list of specific emp_no values
                                var specificEmpNos = new HashSet<string>
{
    "00000000000002", "00000000000111", "00000000000268", "00000000000284", "00000000001979",
    "00000000001981", "00000000003186", "00000000003188", "00000000003193", "00000000003194",
    "00000000003400", "00000000004155", "00000000005072", "00000000007173", "00000000012021",
    "00000000012746", "00000000013781", "00000000013782", "00000000014597", "00000000016514",
    "00000000016877", "00000000016911", "00000000018275", "00000000019278", "00000000019656",
    "00000000020759", "00000000020828", "00000000024267", "00000000025374", "00000000026211",
    "00000000027441", "00000000027974", "00000000028982", "00000000029344", "00000000031020",
    "00000000031393", "00000000032376", "00000000032912", "00000000032914", "00000000036185",
    "00000000041132"
};

                                foreach (var taxDetail in taxDetails)
                                {
                                    string updateSalaryHdrQuery;

                                    // Check if the current emp_no is in the specific list
                                    if (specificEmpNos.Contains(taxDetail.Emp_No))
                                    {
                                        updateSalaryHdrQuery = @"
            UPDATE hr_salaryprocessed_hdr hdr
JOIN TempTax tt ON hdr.emp_no = tt.emp_no
SET
    -- Update PF using the oldpf function
    hdr.PF = oldpf(@Emp_No, NOW()),
    hdr.cashpayment = hdr.NewBasic * 0.0833 - hdr.PF ,
    
    -- Update Grosspay
    hdr.Grosspay = hdr.Grosspay + (hdr.NewBasic * 0.0833 - hdr.PF),
    
    -- Adjust Total_deduction by first subtracting the existing tax
    hdr.Total_deduction = hdr.Total_deduction - hdr.tax,
    
    -- Update tax from TempTax
    hdr.tax = tt.MonthlyTax ,
    
    -- Recalculate NetPay
    hdr.NetPay = hdr.Grosspay - hdr.Total_deduction - tt.MonthlyTax - hdr.PF,
    
    -- Calculate amount_bank based on fixgross
    hdr.amount_bank = hdr.fixgross - tt.MonthlyTax - hdr.PF,
    
    -- Initial amount_cash calculation
    hdr.amount_cash = hdr.NetPay - hdr.amount_bank,
    
    -- Re-add the updated tax to Total_deduction
    hdr.Total_deduction = hdr.Total_deduction + tt.MonthlyTax,
    
    -- Add PF to Total_deduction
    hdr.Total_deduction = hdr.Total_deduction + hdr.PF,
    
    -- Adjust amount_bank if amount_cash is negative and amount_bank > 0
    hdr.amount_bank = CASE
        WHEN (hdr.NetPay - hdr.amount_bank + (hdr.NewBasic * 0.0833 - hdr.PF)) < 0 AND hdr.amount_bank > 0 
        THEN GREATEST(hdr.amount_bank + (hdr.NetPay - hdr.amount_bank + (hdr.NewBasic * 0.0833 - hdr.PF)), 0)
        ELSE hdr.amount_bank
    END,
    
    -- Recalculate amount_cash after adjusting amount_bank
    hdr.amount_cash = hdr.NetPay - hdr.amount_bank,
    
    -- Ensure NetPay is non-negative
    hdr.NetPay = GREATEST(hdr.NetPay, 0),
    
    -- Ensure amount_bank is non-negative
    hdr.amount_bank = GREATEST(hdr.amount_bank, 0)

WHERE hdr.emp_no = @Emp_No
  AND hdr.salaryyear = @SalaryYear
  AND hdr.salarymonth = @SalaryMonth;
        ";
                                    }
                                    else
                                    {
                                        updateSalaryHdrQuery = @"
           UPDATE hr_salaryprocessed_hdr hdr
JOIN TempTax tt ON hdr.emp_no = tt.emp_no
SET 
    hdr.Total_deduction = hdr.Total_deduction - hdr.tax,
    hdr.tax = tt.MonthlyTax,
    hdr.NetPay = hdr.Grosspay - hdr.Total_deduction - tt.MonthlyTax,
    hdr.amount_bank = hdr.fixgross - tt.MonthlyTax,
    hdr.amount_cash = hdr.NetPay - hdr.amount_bank,
    hdr.Total_deduction = hdr.Total_deduction + tt.MonthlyTax,
    
    -- Adjust hdr.amount_bank if hdr.amount_cash is negative, but only if hdr.amount_bank > 0
    hdr.amount_bank = CASE 
        WHEN hdr.amount_cash < 0 AND hdr.amount_bank > 0
        THEN GREATEST(hdr.amount_bank + hdr.amount_cash, 0) -- Deduct from amount_bank, but never below 0
        ELSE hdr.amount_bank -- No change to amount_bank
    END,

    -- Recalculate hdr.amount_cash after adjusting hdr.amount_bank
    hdr.amount_cash = CASE 
        WHEN hdr.amount_cash < 0 AND hdr.amount_bank > 0
        THEN LEAST(0, hdr.amount_cash + hdr.amount_bank) -- Adjust hdr.amount_cash, allowing it to remain negative if necessary
        ELSE hdr.amount_cash -- No change if not negative
    END,

    -- Ensure NetPay is non-negative
    hdr.NetPay = GREATEST(hdr.NetPay, 0),

    -- Ensure amount_bank is non-negative
    hdr.amount_bank = GREATEST(hdr.amount_bank, 0)

WHERE hdr.emp_no = @Emp_No
AND hdr.salaryyear = @SalaryYear
AND hdr.salarymonth = @SalaryMonth;
        ";
                                    }

                                    result = await con.ExecuteAsync(updateSalaryHdrQuery, new
                                    {
                                        Emp_No = taxDetail.Emp_No,
                                        SalaryYear = taxDetail.SalaryYear,
                                        SalaryMonth = taxDetail.SalaryMonth
                                    }, transaction: trans);
                                }




                                trans.Commit();
                            }

                            if (taxDetails.Any(td => td.Payment_Mode == "Cash"))
                            {
                                // Update tax to 0 for Cash payment mode
                                var updateTaxForCashQuery = @"
        UPDATE hr_salaryprocessed_hdr 
        SET tax = 0 
        WHERE salaryyear = @SalaryYear 
          AND salarymonth = @SalaryMonth 
          AND payment_mode = 'Cash';";
                                await con.ExecuteAsync(updateTaxForCashQuery, new
                                {
                                    SalaryYear = 2025,
                                    SalaryMonth = 3
                                }, transaction: trans);

                                // Update Total_deduction for Cash payment mode
                                var updateTotalDeductionForCashQuery = @"
        UPDATE hr_salaryprocessed_hdr 
        SET Total_deduction = deductions + Loan + Advance + Tax + Absent_amt + Fuel_Card_Usage 
        WHERE salaryyear = @SalaryYear 
          AND salarymonth = @SalaryMonth 
          AND payment_mode = 'Cash';";
                                await con.ExecuteAsync(updateTotalDeductionForCashQuery, new
                                {
                                    SalaryYear = 2025,
                                    SalaryMonth = 3
                                }, transaction: trans);

                                // Update NetPay for Cash payment mode
                                var updateNetPayForCashQuery = @"
        UPDATE hr_salaryprocessed_hdr
        SET netpay = Grosspay - Total_deduction
        WHERE salaryyear = @SalaryYear
          AND salarymonth = @SalaryMonth 
          AND payment_mode = 'Cash';";
                                await con.ExecuteAsync(updateNetPayForCashQuery, new
                                {
                                    SalaryYear = 2025,
                                    SalaryMonth = 3
                                }, transaction: trans);

                                // Update amount_cash for Cash payment mode
                                var updateAmountCashForCashQuery = @"
        UPDATE hr_salaryprocessed_hdr 
        SET amount_cash = Netpay
        WHERE salaryyear = @SalaryYear
          AND salarymonth = @SalaryMonth
          AND payment_mode = 'Cash';";
                                await con.ExecuteAsync(updateAmountCashForCashQuery, new
                                {
                                    SalaryYear = 2025,
                                    SalaryMonth = 3
                                }, transaction: trans);

                                // Set amount_bank to 0 for Cash payment mode
                                var updateAmountBankForCashQuery = @"
        UPDATE hr_salaryprocessed_hdr 
        SET amount_bank = 0 
        WHERE salaryyear = @SalaryYear 
          AND salarymonth = @SalaryMonth 
          AND payment_mode = 'Cash';";
                                await con.ExecuteAsync(updateAmountBankForCashQuery, new
                                {
                                    SalaryYear = 2025,
                                    SalaryMonth = 3
                                }, transaction: trans);
                            }

                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                trans.Rollback();
                throw;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                throw;
            }
        }
        return result;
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

                    List<SalaryProcessHeaderEmpWise> objSalaryHeader = new List<SalaryProcessHeaderEmpWise>();
                    objSalaryHeader = (from DataRow dr in _dataTable.Rows
                                       select new SalaryProcessHeaderEmpWise()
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
                                           SalaryAdjustmentExtraFixed = SalaryAdjustmentExtraFixed(dr["Emp_No"].ToString()),
                                           TotalFixedGross = TotalFixedGross(dr["Emp_No"].ToString()),
                                           NewBasic = NewBasicSalary(dr["Emp_No"].ToString()),
                                           FixGross = FixGrossSalary(dr["Emp_No"].ToString()),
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
                                           Type = dr["Type"].ToString()


                                       }).ToList();
                    string query = string.Empty;

                    query = string.Format(@"
      INSERT INTO `lcs_hr`.`hr_salaryprocessed_hdr` (SalaryYear, SalaryMonth, Emp_No, Dept, SalaryProcessedDate, BasicSalary, WorkedDays, 
    currentsalary, AbsentDays, RAbsentDays, Absent_amt, OT_Amount, PT_Amount, extra_hours, extra_hours_amt, extra_days, 
    extra_days_amt, extra_fuel, extra_fuel_amt, Extra_amount,Extra_Amount_Taxable, Fuel_pday, Fuel_days, Fuel_Amount,Fuel_Card_Usage,FuelCard_Qty_Usage, CommAmount
    ,CODKPIBonus,CODKPIDeduction, Allowances, deductions, Loan, loan_balance, Advance, Tax, GrossPay, Total_Deduction, NetPay, CashPayment, amount_bank, amount_cash, 
    Payment_Mode, Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date,  createdStation, CreatedLocation,Type,SalaryAdExtraFixed,TotalFixGross,NewBasic,FixGross)


    VALUES(@year, @month,@emp_No,@dept,@salaryPDate,@basicSalary, @workedDays , @Currentsalary,@absentDays,@rAbsentDays,@absent_amt,
    @oT_Amount,@pT_Amount,@extra_hours, @extra_hours_amt,@extra_days, @extra_days_amt,@extra_fuel,@extra_fuel_amt, @extra_amount,@extra_Amount_Taxable, 
     @fuel_pday,@fuel_days,@fuel_Amount,@fuelCardUsage,@fuelCard_QtyUsage,@commAmount,@codBonus,@codDeduct ,@allowances,@deductions, @loan , @loan_balance, @advance ,  @tax, 
    @grossPay,@total_Deduction,@netPay,@cashPayment ,@amount_bank , @amount_cash,@Payment_Mode ,  @comments ,@createdBy, @createdDate,
    @updatedBy,@updatedDate,@createdStation, @createdLocation,@type,@SalaryAdExtraFixed,@TotalFixGross,@NewBasic,@FixGross)"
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
                        @SalaryAdExtraFixed = x.SalaryAdjustmentExtraFixed,
                        @TotalFixGross = x.TotalFixedGross,
                        NewBasic = x.NewBasic,
                        @FixGross = x.FixGross,
                        @grossPay = x.GrossPay + x.SalaryAdjustmentExtraFixed,
                        @total_Deduction = x.Total_Deduction,
                        //  @netPay = x.NetPay,
                        @netPay = x.GrossPay + x.SalaryAdjustmentExtraFixed - x.Total_Deduction,
                        @cashPayment = x.CashPayment,
                        // @amount_cash = x.amount_cash,

                        @amount_bank = x.amount_bank,
                        @amount_cash = x.GrossPay + x.SalaryAdjustmentExtraFixed - x.Total_Deduction - x.amount_bank,
                        @Payment_Mode = x.Payment_Mode,
                        @comments = x.Comments,
                        @createdBy = StateHelper.userid,
                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        @updatedBy = StateHelper.userid,
                        @updatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        @createdStation = x.createdStation,
                        @createdLocation = x.CreatedLocation,
                        @type = x.Type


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

                    List<SalaryProcessDetailEmpWise> objSalaryDetail = new List<SalaryProcessDetailEmpWise>();
                    objSalaryDetail = (from DataRow dr in _dataTable.Rows
                                       select new SalaryProcessDetailEmpWise()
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
      INSERT IGNORE INTO `lcs_hr`.`hr_salaryprocessed_dtl` (SalaryYear, SalaryMonth, emp_no, Description, Amount, Deduction_Type, type, Allow_Code, glcode)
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
                    List<PenaltyFineListEmpWise> objFineForwardDetail = new List<PenaltyFineListEmpWise>();
                    objFineForwardDetail = (from DataRow dr in _dataTable.Rows
                                            select new PenaltyFineListEmpWise()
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


                // trans.Commit();



                //var taxDetails = _dataTable.AsEnumerable().Select(dr => new
                //{
                //    Emp_No = dr.Field<string>("Emp_No"),
                //    SalaryYear = dr.Field<int>("SalaryYear"),
                //    SalaryMonth = dr.Field<int>("SalaryMonth"),
                //    //Payment_Mode = dr.Field<string>("Payment_Mode")
                //}).Distinct().ToList();

                //// Create the temporary table
                //var createTempTableQuery = @"
                //         DROP TEMPORARY TABLE IF EXISTS TempTax;
                //        CREATE TEMPORARY TABLE TempTax (
                //            emp_no VARCHAR(50),
                //            Monthlysalary DECIMAL(10, 2),
                //            Annualsalary DECIMAL(10, 2),
                //            AnnualTax DECIMAL(10, 2),
                //            MonthlyTax DECIMAL(10, 2)
                //        );";
                //await con.ExecuteAsync(createTempTableQuery, transaction: trans);

                //foreach (var taxDetail in taxDetails)
                //{
                //    // Insert data into the temporary table
                //    var insertIntoTempTableQuery = @"
                //            INSERT INTO TempTax (emp_no, Monthlysalary, Annualsalary)
                //            SELECT 
                //                hdr.emp_no, 
                //                hdr.FixGross - IFNULL(dtl.amount, 0) AS Monthlysalary, 
                //                (hdr.FixGross - IFNULL(dtl.amount, 0)) * 12 AS Annualsalary
                //            FROM 
                //                hr_salaryprocessed_hdr hdr
                //            LEFT JOIN 
                //                hr_salaryprocessed_dtl dtl ON hdr.emp_no = dtl.emp_no 
                //                AND dtl.salarymonth = @SalaryMonth 
                //                AND dtl.salaryyear = @SalaryYear 
                //                AND dtl.glcode = 167
                //            WHERE 
                //                hdr.emp_no = @Emp_No 
                //                AND hdr.salarymonth = @SalaryMonth 
                //                AND hdr.salaryyear = @SalaryYear 
                //                AND hdr.payment_mode = @Payment_Mode";

                //    await con.ExecuteAsync(insertIntoTempTableQuery, new
                //    {
                //        SalaryMonth = taxDetail.SalaryMonth,
                //        SalaryYear = taxDetail.SalaryYear,
                //        Emp_No = taxDetail.Emp_No,
                //        Payment_Mode = "Bank"
                //    }, transaction: trans);

                //    // Update the TempTax table with tax calculations
                //    var updateTaxCalculationQuery = @"
                //            UPDATE TempTax
                //            SET AnnualTax = CASE
                //                WHEN Annualsalary <= 600000 THEN 0
                //                WHEN Annualsalary <= 1200000 THEN (0.05 * (Annualsalary - 600000))
                //                WHEN Annualsalary <= 2200000 THEN (30000 + 0.15 * (Annualsalary - 1200000))
                //                WHEN Annualsalary <= 3200000 THEN (180000 + 0.25 * (Annualsalary - 2200000))
                //                WHEN Annualsalary <= 4100000 THEN (430000 + 0.30 * (Annualsalary - 3200000))
                //                ELSE (700000 + 0.35 * (Annualsalary - 4100000))
                //            END;";
                //    await con.ExecuteAsync(updateTaxCalculationQuery, transaction: trans);

                //    // Update MonthlyTax in the TempTax table
                //    var updateMonthlyTaxQuery = @"
                //            UPDATE TempTax
                //            SET MonthlyTax = AnnualTax / 12;";
                //    await con.ExecuteAsync(updateMonthlyTaxQuery, transaction: trans);

                //    // Select MonthlyTax from TempTax for the given employee
                //    var selectTaxQuery = @"
                //            SELECT MonthlyTax 
                //            FROM TempTax 
                //            WHERE emp_no = @Emp_No;";
                //    var monthlyTax = await con.ExecuteScalarAsync<decimal>(selectTaxQuery, new { Emp_No = taxDetail.Emp_No }, transaction: trans);

                //    // Update the hr_salaryprocessed_hdr table with MonthlyTax
                //    var updateSalaryHdrQuery = @"
                //            UPDATE hr_salaryprocessed_hdr
                //            SET tax = @MonthlyTax
                //            WHERE emp_no = @Emp_No
                //            AND salaryyear = @SalaryYear
                //            AND salarymonth = @SalaryMonth";
                //    result = await con.ExecuteAsync(updateSalaryHdrQuery, new
                //    {
                //        Emp_No = taxDetail.Emp_No,
                //        SalaryYear = taxDetail.SalaryYear,
                //        SalaryMonth = taxDetail.SalaryMonth,
                //        MonthlyTax = monthlyTax
                //    }, transaction: trans);


                //    var NetPay = @"
                //            UPDATE hr_salaryprocessed_hdr
                //            SET NetPay = Grosspay - Total_deduction - tax
                //            WHERE emp_no = @Emp_No
                //            AND salaryyear = @SalaryYear
                //            AND salarymonth = @SalaryMonth";
                //    result = await con.ExecuteAsync(NetPay, new
                //    {
                //        Emp_No = taxDetail.Emp_No,
                //        SalaryYear = taxDetail.SalaryYear,
                //        SalaryMonth = taxDetail.SalaryMonth,
                //        MonthlyTax = monthlyTax
                //    }, transaction: trans);

                //    var amount_bank = @"
                //            UPDATE hr_salaryprocessed_hdr
                //            SET amount_bank = fixgross - tax
                //            WHERE emp_no = @Emp_No
                //            AND salaryyear = @SalaryYear
                //            AND salarymonth = @SalaryMonth";
                //    result = await con.ExecuteAsync(amount_bank, new
                //    {
                //        Emp_No = taxDetail.Emp_No,
                //        SalaryYear = taxDetail.SalaryYear,
                //        SalaryMonth = taxDetail.SalaryMonth,
                //        MonthlyTax = monthlyTax
                //    }, transaction: trans);

                //    var amount_cash = @"
                //            UPDATE hr_salaryprocessed_hdr
                //            SET amount_cash = netpay - amount_bank
                //            WHERE emp_no = @Emp_No
                //            AND salaryyear = @SalaryYear
                //            AND salarymonth = @SalaryMonth";
                //    result = await con.ExecuteAsync(amount_cash, new
                //    {
                //        Emp_No = taxDetail.Emp_No,
                //        SalaryYear = taxDetail.SalaryYear,
                //        SalaryMonth = taxDetail.SalaryMonth,
                //        MonthlyTax = monthlyTax
                //    }, transaction: trans);

                //    var Total_deduction = @"
                //            UPDATE hr_salaryprocessed_hdr
                //            SET Total_deduction = Total_deduction - tax 
                //            WHERE emp_no = @Emp_No
                //            AND salaryyear = @SalaryYear
                //            AND salarymonth = @SalaryMonth";
                //    result = await con.ExecuteAsync(Total_deduction, new
                //    {
                //        Emp_No = taxDetail.Emp_No,
                //        SalaryYear = taxDetail.SalaryYear,
                //        SalaryMonth = taxDetail.SalaryMonth,
                //        MonthlyTax = monthlyTax
                //    }, transaction: trans);




                //}




            }

            trans.Commit();
            //con.CloseAsync().Wait();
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
    private int MasterDetailEntryForTemp(DataSet ds, MySqlConnection con)
    {

        List<string> csvFiles = new List<string>();

        ds.Tables[0].TableName = "hr_salaryprocessed_hdr_temp";

        ds.Tables[1].TableName = "hr_salaryprocessed_dtl_temp";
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

        //    con.Close();
        return result;

    }

    private void DeleteRecords(MySqlConnection con, string Emp_code)
    {
        string query = @"DELETE FROM hr_salaryprocessed_dtl WHERE emp_no=@emp_no  AND SalaryYear=@year AND SalaryMonth=@month";


        int rowsaffected = DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));

        query = " DELETE h FROM  hr_salaryprocessed_hdr h WHERE  h.emp_no = @emp_no AND h.SalaryYear = @year AND h.SalaryMonth = @month";
        rowsaffected += DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));

        //  query = @"DELETE a FROM hr_employeeloandeduction a INNER JOIN hr_employeedepartmentdetails b ON a.emp_no=b.emp_no
        //          WHERE b.emp_no = @emp_no AND @salarydate BETWEEN b.fromdate AND IFNULL(b.todate,'2099-08-28') AND a.comments=@comments ";

        // rowsaffected += DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@salarydate", salarydate), new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@emp_no", Emp_code));
    }

    private void DeleteLogDetail(MySqlConnection con, string Emp_code)
    {
        string query = @"delete from hr_Logsalaryprocessed_dtl where emp_no=@emp_no  AND SalaryYear=@year AND SalaryMonth=@month";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));



        query = @"DELETE a FROM hr_employeeloandeduction a INNER JOIN hr_employeedepartmentdetails b ON a.emp_no=b.emp_no
                  WHERE b.emp_no = @emp_no AND @salarydate BETWEEN b.fromdate AND IFNULL(b.todate,'2099-08-28') AND a.comments=@comments  ";
        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@salarydate", salarydate), new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@emp_no", Emp_code));


    }
    private bool DeleteRecordsFromGl(MySqlConnection con, string Emp_code)
    {
        //string connection = System.Configuration.ConfigurationManager.ConnectionStrings["GL"].ConnectionString;
        //MySqlConnection con = new MySqlConnection(connection);
        //con.Open();
        string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
        bool isproceed = false;
        string query1 = @"DELETE FROM " + GLCatlog + "finance_salaryprocessed_dtl WHERE emp_no=@emp_no  AND SalaryYear=@year AND SalaryMonth=@month";
        string query2 = " DELETE FROM " + GLCatlog + "finance_salaryprocessed_hdr WHERE  emp_no = @emp_no AND SalaryYear = @year AND SalaryMonth = @month";
        string queryhdr = @"select * from " + GLCatlog + "finance_salaryprocessed_hdr WHERE  emp_no = @emp_no AND SalaryYear = @year AND SalaryMonth = @month";
        DataTable dthdr = DAL.ExecuteDataTable(con, CommandType.Text, queryhdr, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));
        if (dthdr.Rows.Count > 0)
        {
            if (dthdr.Rows[0]["IsViewable"] != DBNull.Value)
            {
                if (!string.IsNullOrEmpty(dthdr.Rows[0]["IsViewable"].ToString()))
                {
                    if (Convert.ToBoolean(dthdr.Rows[0]["IsViewable"].ToString()) == false)
                    {

                        DAL.ExecuteNonQuery(con, CommandType.Text, query1, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));
                        DAL.ExecuteNonQuery(con, CommandType.Text, query2, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));
                        isproceed = true;
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(dthdr.Rows[0]["IsPaid"].ToString()))
                        {
                            if (!Convert.ToBoolean(dthdr.Rows[0]["IsPaid"].ToString()))
                            {
                                try
                                {
                                    MySqlCommand cmd = new MySqlCommand();
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Connection = con;
                                    cmd.CommandText = GLCatlog + "f_sp_PostSalary_New";
                                    cmd.CommandTimeout = 1000;
                                    cmd.Parameters.AddWithValue("@month", ddlMonth.SelectedValue);
                                    cmd.Parameters.AddWithValue("@year", ddlYear.SelectedValue);
                                    cmd.Parameters.AddWithValue("@empno", Emp_code);
                                    cmd.Parameters.AddWithValue("@pType", "R");

                                    cmd.ExecuteNonQueryAsync();
                                    DAL.ExecuteNonQuery(con, CommandType.Text, query1, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));
                                    DAL.ExecuteNonQuery(con, CommandType.Text, query2, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));
                                    //con.Close();
                                }
                                catch (MySqlException exx)
                                {
                                    isproceed = false;
                                    //  con.Close();
                                }
                                isproceed = true;
                            }
                            else
                            {
                                int oldsal = getOldNetSalary(Emp_code);
                                string insert = @"INSERT INTO " + GLCatlog + "finance_salaryProcessApproval(Emp_no,month,year,Old_NetSalary,New_NetSalary,Hr_DeptId) values ('" + Emp_code + "'," + int.Parse(ddlMonth.SelectedValue) + "," + int.Parse(ddlYear.SelectedValue) + "," + oldsal + "," + Math.Round(grosspay - total_deductions) + "," + Department + ")";
                                int rowsaffected = DAL.ExecuteNonQuery(con, CommandType.Text, insert);
                                isproceed = false;
                            }
                        }
                        else
                        {
                            //int oldsal = getOldNetSalary(Emp_code);
                            //string insert = @"INSERT INTO " + GLCatlog + "finance_salaryProcessApproval(Emp_no,month,year,Old_NetSalary,New_NetSalary,Hr_DeptId) values ('" + Emp_code + "'," + int.Parse(ddlMonth.SelectedValue) + "," + int.Parse(ddlYear.SelectedValue) + "," + oldsal + "," + Math.Round(grosspay - total_deductions) + "," + Department + ")";
                            //int rowsaffected = DAL.ExecuteNonQuery(con, CommandType.Text, insert);
                            //isproceed = false;
                            try
                            {
                                MySqlCommand cmd = new MySqlCommand();
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Connection = con;
                                cmd.CommandText = GLCatlog + "f_sp_PostSalary_New";
                                cmd.CommandTimeout = 1000;
                                cmd.Parameters.AddWithValue("@month", ddlMonth.SelectedValue);
                                cmd.Parameters.AddWithValue("@year", ddlYear.SelectedValue);
                                cmd.Parameters.AddWithValue("@empno", Emp_code);
                                cmd.Parameters.AddWithValue("@pType", "R");

                                cmd.ExecuteNonQueryAsync();
                                // DAL.ExecuteNonQuery(con, CommandType.Text, query1, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));

                                MySqlCommand cmd1 = new MySqlCommand();
                                cmd1.CommandType = CommandType.Text;
                                cmd1.Connection = con;
                                cmd1.CommandText = query1;
                                cmd1.CommandTimeout = 1000;
                                cmd1.Parameters.AddWithValue("@month", ddlMonth.SelectedValue);
                                cmd1.Parameters.AddWithValue("@year", ddlYear.SelectedValue);
                                cmd1.Parameters.AddWithValue("@empno", Emp_code);

                                cmd1.ExecuteNonQuery();

                                MySqlCommand cmd2 = new MySqlCommand();
                                cmd2.CommandType = CommandType.Text;
                                cmd2.Connection = con;
                                cmd2.CommandText = query2;
                                cmd2.CommandTimeout = 1000;
                                cmd2.Parameters.AddWithValue("@month", ddlMonth.SelectedValue);
                                cmd2.Parameters.AddWithValue("@year", ddlYear.SelectedValue);
                                cmd2.Parameters.AddWithValue("@empno", Emp_code);

                                cmd2.ExecuteNonQuery();

                                //DAL.ExecuteNonQuery(con, CommandType.Text, query2, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));
                                //con.Close();
                            }
                            catch (MySqlException exx)
                            {
                                isproceed = false;
                                //  con.Close();
                            }
                            isproceed = true;
                        }

                    }
                }
            }
        }
        else
            isproceed = true;

        return isproceed;
    }

    protected void CreateReversalVouchers(MySqlConnection con, string empno, int isReprocessed)
    {
        try
        {
            string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
            DataTable dtvouchers = DAL.ExecuteDataTable(con, CommandType.Text, "select SalaryMonth,SalaryYear,Emp_No from hr_salaryprocessed_hdr where SalaryMonth=" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + " and emp_no= '" + empno + "'");
            if (dtvouchers.Rows.Count > 0)
            {
                foreach (DataRow dr in dtvouchers.Rows)
                {
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.CommandText = GLCatlog + "CreateJvReversalForSalary";//"sp_PostSalary";
                    cmd.CommandTimeout = 1000;
                    cmd.Parameters.AddWithValue("@smonth", Convert.ToInt32(dr["SalaryMonth"].ToString()));
                    cmd.Parameters.AddWithValue("@syear", Convert.ToInt32(dr["SalaryYear"].ToString()));
                    cmd.Parameters.AddWithValue("@empno", dr["Emp_No"].ToString());
                    cmd.Parameters.AddWithValue("@isReprocessed", isReprocessed);
                    //  cmd.Parameters.AddWithValue("@pType", "H");

                    var v = cmd.ExecuteReaderAsync();
                }
            }

        }
        catch (MySqlException exx)
        {

        }

    }

    protected void CreateJournalVouchers(MySqlConnection con, string empno)
    {
        try
        {
            string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
            DataTable dtvouchers = DAL.ExecuteDataTable(con, CommandType.Text,
                "select SalaryMonth,SalaryYear,Emp_No from hr_salaryprocessed_hdr " +
                "where IsProcessed=0 and SalaryMonth=" + ddlMonth.SelectedValue +
                " and SalaryYear=" + ddlYear.SelectedValue + " and emp_no= '" + empno + "'"); //and IsReprocessed=1

            if (dtvouchers.Rows.Count > 0)
            {
                foreach (DataRow dr in dtvouchers.Rows)
                {
                    // Update the finance_vouchersubsidary table
                    string updateQuery = @"
    UPDATE lcs_finance.finance_vouchersubsidary
    SET IsDeleted = 1
    WHERE payeeid = @empno 
      AND narration LIKE CONCAT('%', @narration, '%') 
      AND vouchernumber LIKE CONCAT(@vouchernumber, '%')";

                    using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, con))
                    {
                        // Adding parameters to the query
                        updateCmd.Parameters.AddWithValue("@empno", dr["Emp_No"]); // Assuming dr["Emp_No"] is a string or convertible.
                        updateCmd.Parameters.AddWithValue("@narration", "for 12 2024"); // Avoid hardcoding; consider making this configurable.
                        updateCmd.Parameters.AddWithValue("@vouchernumber", "JV");      // Pass only the prefix without wildcards.

                        // Execute the query
                        updateCmd.ExecuteNonQuery();
                    }


                    // Execute the stored procedure
                    MySqlCommand cmd = new MySqlCommand
                    {
                        CommandType = CommandType.StoredProcedure,
                        Connection = con,
                        CommandText = GLCatlog + "createnewjv", // Stored procedure name
                        CommandTimeout = 1000
                    };
                    cmd.Parameters.AddWithValue("@empno", dr["Emp_No"].ToString());
                    cmd.ExecuteReaderAsync();
                }
            }
        }
        catch (MySqlException exx)
        {

        }
    }


    //protected void CreateJournalVouchers(MySqlConnection con, string empno)
    //{
    //    try
    //    {
    //        string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
    //        DataTable dtvouchers = DAL.ExecuteDataTable(con, CommandType.Text, "select SalaryMonth,SalaryYear,Emp_No from hr_salaryprocessed_hdr where IsProcessed=0  and SalaryMonth=" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + " and emp_no= '" + empno + "'"); //and IsReprocessed=1
    //        if (dtvouchers.Rows.Count > 0)
    //        {
    //            foreach (DataRow dr in dtvouchers.Rows)
    //            {
    //                MySqlCommand cmd = new MySqlCommand();
    //                cmd.CommandType = CommandType.StoredProcedure;
    //                cmd.Connection = con;
    //                cmd.CommandText = GLCatlog + "createnewjv";//"sp_PostSalary";
    //                cmd.CommandTimeout = 1000;
    //              //  cmd.Parameters.AddWithValue("@smonth", Convert.ToInt32(dr["SalaryMonth"].ToString()));
    //               // cmd.Parameters.AddWithValue("@syear", Convert.ToInt32(dr["SalaryYear"].ToString()));
    //                cmd.Parameters.AddWithValue("@empno", dr["Emp_No"].ToString());
    //                //  cmd.Parameters.AddWithValue("@pType", "H");

    //                var a = cmd.ExecuteReaderAsync();
    //            }

    //        }

    //    }
    //    catch (MySqlException exx)
    //    {

    //    }

    //}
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

        DataTable data = new DataTable();
        DataTable dtHDR = new DataTable();
        station = getUserStation();
        location = GetBranchLocation();
        user_id = getUserIdApproval(station);
        string msg = string.Empty;
        MySqlTransaction _transaction = null;
        MySqlConnection con = null;
        tmpstartdt = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), startday).AddMonths(monthDiff);
        tmpenddt = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), endday);

        try
        {
            if (LCS.Checkprocessesstatus(dropDownCity.SelectedValue, ddlYear.SelectedValue, ddlMonth.SelectedValue))
                throw new ArgumentException("Salary Process is closed.");

            int result = 0; int rowsDiff = 0; int isReprocessed = 1; int rowsTemp = 0;
            //int rowsinsertedGl = 0;
            fixed_extra_days = false;
            using (con = DAL.GetConnection())
            {
                //New Month Order
                //salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));
                //change here
                salarydate = new DateTime(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue)));

                _loancode = Convert.ToInt32(LCS.GetID("hr_employeeloandeduction", "LDed_No"));

                // Getting Extra Days Citywise
                /*   qry = "SELECT heef.Value  FROM hr_employee_extrasdays_fixed heef WHERE heef.City_id='" + dropDownCity.SelectedValue + "'";
                   dt_allowance_ded = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                   if (dt_allowance_ded != null && dt_allowance_ded.Rows.Count > 0)
                   {
                       // fixed_extra_days_value = Convert.ToInt32(dt_allowance_ded.Rows[0][0]);
                       fixed_extra_days = true;
                   }*/
                //*** Getting Fuel Prices ***///
                //   qry = "SELECT TYPE, Price FROM hr_fuelprices WHERE FromDate  BETWEEN @from AND @to AND TYPE='002' ORDER BY price ASC LIMIT 1";
                List<MySqlParameter> _params = new List<MySqlParameter>()
                        {   new MySqlParameter("@salarydate",salarydate.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@from",from.ToString("yyyy-MM-dd")),
                            new MySqlParameter("@to",to.ToString("yyyy/MM/dd")),
                            new MySqlParameter("@emp_no", DBNull.Value)
                        };
                //   fuel_prices = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

                FuelAvrgPric = LCS.GetFuelAvrfPrice(con, from, to, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                FuelAvrgPric1 = LCS.GetFuelAvrfPrice1(con, from, to, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                //** Getting Tax Detail ***////
                qry = "SELECT htd.sno,htd.LimitFrom,htd.LimitTo,htd.Pct_Amount,htd.Fix_Amount FROM hr_tax_hdr hth INNER JOIN hr_tax_dtl htd ON hth.Code = htd.TaxCode WHERE @salarydate BETWEEN hth.DateFrom AND IFNULL(hth.DateTo,'2099-08-28') ORDER BY htd.sno ASC";
                taxSlabList = con.QueryAsync<TaxSlabList>(qry, new { @salarydate = salarydate.ToString("yyyy/MM/dd") }).Result.ToList(); //DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

                List<string> tenpEmp = new List<string>();

                //qry = "SELECT Emp_no FROM tempemp;";
                /*tenpEmp = con.QueryAsync<string>(qry).Result.ToList();*/ //DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());



                //       _transaction = con.BeginTransaction();
                /* transaction hum islye hata rhe hyn qk at the same time gl se records delete krne the aur insert krne the 
                 * to yahan per code phat rha tha, n transaction rule said that in this senario you have to update in this senario jani..*/
                foreach (ListItem item in cblemps.Items)
                {
                    if (con.State == ConnectionState.Closed) con.Open();

                    if (item.Selected)
                    {
                        Emp_code = item.Value;
                        //Validations M.Yasir
                        //18-november-17
                        //  DataTable dtAlreadyProcessed = IsSalaryAlreadyProcessed(Emp_code);
                        //   DataTable dtPrinted = IsAlreadyPrinted(Emp_code);
                        //if(dtAlreadyProcessed.Rows.Count > 0)
                        // string connection = con.State.ToString();
                        if (true)
                        {

                            {
                                validations(con, salarydate, "test");
                                Department = ddlSubDepartments.SelectedValue;
                                qry = "SELECT FullName, TYPE, Pct_Amount, Fix_Amount,exclude_absent,Code, glcode FROM hr_allow_ded_details WHERE EmpWise_Flag in('All','" + Department + "')";
                                dt_allowance_ded = DAL.ExecuteDataTable(con, CommandType.Text, qry);

                                //qry = "SELECT ed.Emp_No, DeptCode, DATE(he.APPOINT_DATE) app_date FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.generate_salary='Y' AND he.EMP_NO = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') order by code desc";
                                qry = "SELECT ed.Emp_No, DeptCode, DATE(he.APPOINT_DATE) app_date FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO AND ed.ToDate IS NULL WHERE he.dual_job_approve <> 'N' AND he.emp_status = 'A' AND he.EMP_NO = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') order by code desc";
                                _params[3].Value = Emp_code;
                                data = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
                                qry = @"Select * from hr_salaryprocessed_hdr where SalaryMonth=" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + " and  emp_no='" + Emp_code + "';";
                                // qry = @"Select * from hr_DeptSalaryProcessStatus where month=" + ddlMonth.SelectedValue + " and year=" + ddlYear.SelectedValue + " and  Dept='" + ddlDepartment.SelectedValue + "';";
                                dtHDR = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                                DataTable dtAlreadyProcessed = DAL.ExecuteDataTable(con, CommandType.Text, "select * from hr_DeptSalaryProcessStatus where Month=" + ddlMonth.SelectedValue + " and Year=" + ddlYear.SelectedValue + " and  Dept=" + ddlSubDepartments.SelectedValue + " and cityID='" + dropDownCity.SelectedValue + "' ");
                                if (data != null)
                                {
                                    if (data.Rows.Count > 0)
                                    {

                                        /*
                                         ** IsPaid and isReProcess checks here
                                         */
                                        if (dtAlreadyProcessed.Rows.Count >= 0)
                                        {
                                            DeleteLogDetail(con, Emp_code);
                                            Ds = ProcessRecords(con, data);
                                            MaintainLog(con, Emp_code);
                                            if (dtHDR.Rows.Count > 0)
                                            {
                                                if (!(Convert.ToBoolean(dtHDR.Rows[0]["IsPaid"])) && !(Convert.ToBoolean(dtHDR.Rows[0]["IsReprocessed"])))// never paid
                                                {
                                                    //do nothing
                                                    isReprocessed = 0;

                                                    CreateReversalVouchers(con, Emp_code, isReprocessed);
                                                    //DeleteLogDetail(con, Emp_code);
                                                    //MaintainLog(con, Emp_code);
                                                    DeleteRecords(con, Emp_code);
                                                    result += MasterDetailEntry(Ds, con).Result;
                                                    result += Tax_correct(Ds, con).Result;
                                                    // CreateJournalVouchers(con, Emp_code);
                                                }
                                                else if (!(Convert.ToBoolean(dtHDR.Rows[0]["IsPaid"])) && (Convert.ToBoolean(dtHDR.Rows[0]["IsReprocessed"])))// didnt paid last diff entry
                                                {
                                                    //add diff in prev difference... update difference here
                                                    isReprocessed = 1;
                                                    CreateReversalVouchers(con, Emp_code, isReprocessed);
                                                    DeleteRecords(con, Emp_code);
                                                    result += MasterDetailEntry(Ds, con).Result; ;
                                                    result += Tax_correct(Ds, con).Result;
                                                    rowsDiff += UpdateDifference(con, Emp_code);
                                                    // CreateJournalVouchers(con, Emp_code);
                                                }
                                                else // ispaid
                                                {

                                                    message("Salary has been Paid", true);
                                                    return;
                                                    //then delete difference and move new one into old.
                                                    /*  bool isAlreadyApproval = IsAreadyInApproval(con, Emp_code);
                                                      if (isAlreadyApproval == false)
                                                      {
                                                          rowsTemp += MasterDetailEntryForTemp(Ds, con);
                                                          result += CreateApproval(con, Emp_code);
                                                          msg += item.Text.Trim() + "'s Salary is pending in approval";
                                                          //  throw new ArgumentException("Already Paid " + item.Text.Trim() + "'s Salary");
                                                      }
                                                      else
                                                      {
                                                          msg += "Already In approval " + item.Text.Trim() + "'s Salary";
                                                          //  throw new ArgumentException("Already In approval " + item.Text.Trim() + "");
                                                      }*/
                                                }
                                            }
                                            else
                                            {
                                                DeleteRecords(con, Emp_code);
                                                result += MasterDetailEntry(Ds, con).Result;
                                                result += Tax_correct(Ds, con).Result;
                                                //  CreateJournalVouchers(con, Emp_code);
                                            }


                                            bool chkBS = chkBillingStatus.Checked ? true : false;
                                            bool chkAtt = chkAttendanceStatus.Checked ? true : false;
                                            bool chkAl = chkAll.Checked ? true : false;
                                            bool chOneTimeActivity = chkOneTimeActivity.Checked ? true : false;

                                            string confirmationQuery = @"INSERT INTO `hr_acknowledgment` VALUES(5," + StateHelper.userid + ",Now()," + chkBS + "," + chkAtt + "," + chkAl + "," + chOneTimeActivity + ")";
                                            DAL.ExecuteNonQuery(con, CommandType.Text, confirmationQuery);

                                        }
                                        else
                                        {
                                            throw new ArgumentException(item.Text.Trim() + " salary has not been processed Department wise");
                                        }
                                    }
                                    else
                                    {
                                        throw new ArgumentException("Can not process " + item.Text.Trim() + "'s Salary");
                                    }
                                }
                            }

                        }
                        else
                        {
                            throw new ArgumentException(item.Text.Trim() + "'s No Record Found!");
                        }

                    }


                    con.Close();
                }
                //     _transaction.Commit();

                cblemps.ClearSelection();
                if (!string.IsNullOrEmpty(msg))
                    message(msg, false);//|| " + rowsinsertedGl + " Record(s) Inserted in GL
                else
                    message(result + " Pay Slip(s) generated.", false);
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




                DeleteLogDetail(con, Emp_code);
                DeleteRecords(con, Emp_code);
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


                DeleteLogDetail(con, Emp_code);
                DeleteRecords(con, Emp_code);
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message(Emp_code + "Database Error", true);

        }
        catch (Exception ex)
        {
            try
            {
                if (_transaction != null)
                    if (_transaction.Connection != null)
                        if (_transaction.Connection.State == ConnectionState.Open)
                            _transaction.Rollback();


                DeleteLogDetail(con, Emp_code);
                DeleteRecords(con, Emp_code);
            }
            catch (Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    private DataSet ProcessRecords(MySqlConnection con, DataTable dt)
    {

        Ds = LCS.GetDataTableSchema(con, "hr_salaryprocessed_hdr", "hr_salaryprocessed_dtl", "hr_penalty_fine");
        _HolidaysCityWise = LCS.GetHolidaysCityWise(con, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue), dropDownCity.SelectedValue, true);
        foreach (DataRow dr in dt.Rows)
        {
            deduction = 0;
            var emp_no = dr["Emp_No"].ToString();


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


            //var CurrentFlag = "";
            //if (paymentmode == "C")
            //{
            //    CurrentFlag = "Cash";
            //}
            //else if (paymentmode == "Q")
            //{
            //    CurrentFlag = "Cheuqe";
            //    paymentmode = "B";
            //}
            //else
            //{
            //    CurrentFlag = "Bank";
            //}




            //DataRow row = Ds.Tables[0].NewRow();

            //row["SalaryYear"] = ddlYear.SelectedValue;
            //row["SalaryMonth"] = ddlMonth.SelectedValue;
            //row["Emp_No"] = emp_no;
            //row["Dept"] = Department;
            //row["SalaryProcessedDate"] = DateTime.Now;
            //row["BasicSalary"] = basicsalary;
            //row["WorkedDays"] = workeddays;
            //if (workeddays <= 0)
            //{
            //    row["NetPay"] = 0;
            //    //  row["Total_Deduction"] = grosspay;
            //    row["Total_Deduction"] = total_deductions;
            //}
            //else
            //{
            //    row["Total_Deduction"] = total_deductions;
            //    row["NetPay"] = grosspay - total_deductions;
            //}

            //row["currentsalary"] = currentsalary;
            //row["AbsentDays"] = absents;
            //row["RAbsentDays"] = Rule_absents;
            //row["Absent_amt"] = absentamount;
            //row["OT_Amount"] = "0";
            //row["PT_Amount"] = PartTime;
            //row["extra_hours"] = extra_hours;
            //row["extra_hours_amt"] = extra_hours_amt;
            //row["extra_days"] = extra_days;
            //row["extra_days_amt"] = extra_days_amt;
            //row["extra_fuel"] = extra_fuel;
            //row["extra_fuel_amt"] = extra_fuel_amt;
            //row["extra_amount"] = extra_amount;
            //row["Extra_Amount_Taxable"] = extra_amountTaxable;
            //row["Fuel_pday"] = fuelperday;
            //if (fueldays > 0)
            //    row["Fuel_days"] = fueldays;
            //else
            //    row["Fuel_days"] = 0;
            //if (totalfuelamount > 0)
            //    row["Fuel_Amount"] = totalfuelamount;
            //else
            //    row["Fuel_Amount"] = 0;
            //row["Fuel_Card_Usage"] = fuelCardUsage;
            //row["FuelCard_Qty_Usage"] = fuelCardQtyUsage;
            //row["CommAmount"] = commamount;
            //row["CODKPIBonus"] = CODKPIBonus;
            //row["CODKPIDeduction"] = CODKPIDeduction;
            //row["Allowances"] = allowance;
            //row["Deductions"] = deduction + PenaltyDeduction;
            //row["Loan"] = loan;
            //row["Loan_balance"] = loan_balance;
            //row["Advance"] = Advance_salary;
            //row["Tax"] = tax;
            //row["GrossPay"] = grosspay;
            ////    row["Total_Deduction"] = total_deductions;
            ////     row["NetPay"] = Math.Round(grosspay - total_deductions);
            //row["CashPayment"] = cashamount;
            //row["amount_bank"] = Amount_bank;
            //row["amount_cash"] = amount_cash;
            //row["Payment_mode"] = CurrentFlag;
            //row["Comments"] = "Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue;
            //row["CreatedBy"] = StateHelper.userid;
            //row["Created_Date"] = DateTime.Now;
            //row["UpdatedBy"] = StateHelper.userid;
            //row["Updated_Date"] = DateTime.Now;
            //row["createdStation"] = station;
            //row["CreatedLocation"] = location;
            //row["Type"] = paymentmode;

            ////additional columns
            //row["IsPrint"] = 0;
            //row["IsPaid"] = 0;
            //row["IsViewable"] = 0;
            //row["IsProcessed"] = 0;
            //row["error"] = DBNull.Value;
            //row["isShiftedtoarrears"] = 0;
            //row["Arrears"] = DBNull.Value;
            //row["dupCount"] = 0;
            //row["IsReverse"] = 0;
            //row["Pvtype"] = DBNull.Value;
            //row["IsReprocessed"] = 0;
            //row["IsCPVMade"] = 0;
            //row["IsBPVMade"] = 0;
            //row["CPVCount"] = 0;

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
                //  row["Total_Deduction"] = grosspay;
                row["Total_Deduction"] = total_deductions;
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
            row["Deductions"] = deduction + PenaltyDeduction;
            row["Loan"] = loan;
            row["Loan_balance"] = loan_balance;
            row["Advance"] = Advance_salary;
            row["Tax"] = tax;
            row["GrossPay"] = grosspay;
            //    row["Total_Deduction"] = total_deductions;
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
            row["createdStation"] = station;
            row["CreatedLocation"] = location;
            row["Type"] = paymentmode;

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
            string chkfinedate = string.Empty;
            if (Convert.ToInt32(ddlMonth.SelectedValue) == 12)
            {
                chkfinedate = (int.Parse(ddlYear.SelectedValue) + 1).ToString() + "-" + "01" + "-" + "01";

            }
            else
            {
                chkfinedate = ddlYear.SelectedValue.ToString() + "-" + (Convert.ToInt32(ddlMonth.SelectedValue) + 1).ToString() + "-" + "01";

            }

            if (netPay < 0)
            {

                rowPlnty["Code"] = emp_no;
                rowPlnty["city_id"] = dropDownCity.SelectedValue.ToString();
                rowPlnty["FineDate"] = chkfinedate;
                rowPlnty["amount"] = netPay * -1;
                Ds.Tables[2].Rows.Add(rowPlnty);

            }
            else
            {
                qry = " SELECT * FROM hr_penalty_fine WHERE  CODE='" + emp_no + "' AND Remarks = 'Carry Forward' AND DATE (`FineDate`) = '" + chkfinedate + "'; ";
                DataTable dtCheckPlenty = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                if (dtCheckPlenty != null && dtCheckPlenty.Rows.Count > 0)
                {
                    int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, "DELETE FROM `hr_penalty_fine`  WHERE CODE =  '" + emp_no + "' AND Remarks = 'Carry Forward'  AND DATE(`FineDate`) ='" + chkfinedate + "'");
                }
            }



        }
        return Ds;
    }

    private DataSet ProcessDifference(MySqlConnection con, string empcode, DataSet newSal)
    {
        /*Unused function ... zero meter*/
        DsDifference = LCS.GetDataTableSchema(con, "Diff_hr_salaryprocessed_hdr", "Diff_hr_salaryprocessed_dtl");
        string queryHdr = @"select * from hr_salaryprocessed_hdr where SalaryMonth =" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + " and emp_no = '" + empcode + "' ";
        string queryDtl = @"select * from hr_salaryprocessed_dtl where SalaryMonth =" + ddlMonth.SelectedValue + " and SalaryYear=" + ddlYear.SelectedValue + " and emp_no = '" + empcode + "' ";
        DataTable dtOldHdr = DAL.ExecuteDataTable(con, queryHdr);
        DataTable dtOldDtl = DAL.ExecuteDataTable(con, queryDtl);


        DataRow row = DsDifference.Tables[0].NewRow();

        row["SalaryYear"] = ddlYear.SelectedValue;
        row["SalaryMonth"] = ddlMonth.SelectedValue;
        row["Emp_No"] = empcode;
        row["Dept"] = Department;
        row["SalaryProcessedDate"] = DateTime.Now;
        row["BasicSalary"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["BasicSalary"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["BasicSalary"]);
        row["WorkedDays"] = workeddays;
        if (workeddays == 0)
        {
            row["NetPay"] = 0;
            row["Total_Deduction"] = grosspay;
        }
        else
        {
            row["Total_Deduction"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Total_Deduction"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Total_Deduction"]);
            row["NetPay"] = Math.Round(Convert.ToDecimal(newSal.Tables[0].Rows[0]["GrossPay"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Total_Deduction"]));
        }
        row["currentsalary"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["currentsalary"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["currentsalary"]);
        row["AbsentDays"] = Convert.ToInt32(newSal.Tables[0].Rows[0]["AbsentDays"]);
        row["RAbsentDays"] = Convert.ToInt32(newSal.Tables[0].Rows[0]["RAbsentDays"]);
        row["Absent_amt"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Absent_amt"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Absent_amt"]);
        row["OT_Amount"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["OT_Amount"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["OT_Amount"]);
        row["PT_Amount"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["PT_Amount"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["PT_Amount"]);
        row["extra_hours"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_hours"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_hours"]);
        row["extra_hours_amt"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_hours_amt"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_hours_amt"]);
        row["extra_days"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_days"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_days"]);
        row["extra_days_amt"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_days_amt"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_days_amt"]);
        row["extra_fuel"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_fuel"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_fuel"]);
        row["extra_fuel_amt"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_fuel_amt"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_fuel_amt"]);
        row["extra_amount"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["extra_amount"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["extra_amount"]);
        row["Fuel_pday"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Fuel_pday"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Fuel_pday"]);
        row["Fuel_days"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Fuel_days"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Fuel_days"]);
        row["Fuel_Amount"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Fuel_Amount"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Fuel_Amount"]);
        row["CommAmount"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["CommAmount"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["CommAmount"]);
        row["Allowances"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Allowances"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Allowances"]);
        row["Deductions"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Deductions"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Deductions"]);
        row["Loan"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Loan"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Loan"]);
        row["Loan_balance"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Loan_balance"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Loan_balance"]);
        row["Advance"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Advance"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Advance"]);
        row["Tax"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["Tax"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["Tax"]);
        row["GrossPay"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["GrossPay"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["GrossPay"]);
        row["CashPayment"] = Convert.ToDecimal(newSal.Tables[0].Rows[0]["CashPayment"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["CashPayment"]);
        row["amount_bank"] = Math.Round(Convert.ToDecimal(newSal.Tables[0].Rows[0]["amount_bank"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["amount_bank"]));
        row["amount_cash"] = Math.Round(Convert.ToDecimal(newSal.Tables[0].Rows[0]["amount_cash"]) - Convert.ToDecimal(dtOldHdr.Rows[0]["amount_cash"]));
        row["Payment_mode"] = newSal.Tables[0].Rows[0]["Payment_mode"].ToString();
        row["Comments"] = "Salary Difference of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue;
        row["CreatedBy"] = StateHelper.userid;
        row["Created_Date"] = DateTime.Now;
        row["UpdatedBy"] = StateHelper.userid;
        row["Updated_Date"] = DateTime.Now;
        row["createdStation"] = station;
        row["Type"] = newSal.Tables[0].Rows[0]["Type"].ToString();

        //additional columns
        row["IsViewable"] = 0;
        row["IsProcessed"] = 0;
        row["error"] = DBNull.Value;
        row["isShiftedtoarrears"] = 0;
        row["Arrears"] = DBNull.Value;
        row["dupCount"] = 0;
        row["IsReverse"] = 0;
        row["Pvtype"] = DBNull.Value;
        row["IsReprocessed"] = 0;

        Ds.Tables[0].Rows.Add(row);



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




        // int noofdays;//= DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
        // int[] tempnoofdays = LCS.GetListOfDayss(to, from);
        // noofdays = tempnoofdays.Count();
        int noofdays = 28;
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
            if (dt.Rows.Count > 0)
            {
                int adjustmentAbsent = 0; int adjustmentRAbsent = 0; int leaves = 0;
                if (dt.Rows[0]["adjustmentAbsent"].ToString() != "" && dt.Rows[0]["adjustmentAbsent"].ToString() != null)
                    adjustmentAbsent = Convert.ToInt16(dt.Rows[0]["adjustmentAbsent"]);
                if (dt.Rows[0]["adjustmentRAbsent"].ToString() != "" && dt.Rows[0]["adjustmentRAbsent"].ToString() != null)
                    adjustmentRAbsent = Convert.ToInt16(dt.Rows[0]["adjustmentRAbsent"]);
                if (dt.Rows[0]["Leaves"].ToString() != "" && dt.Rows[0]["Leaves"].ToString() != null)
                    leaves = Convert.ToInt16(dt.Rows[0]["Leaves"]);
                // workeddays = noofdays - Convert.ToInt16(dt.Rows[0]["Absents"]);
                Sundays = Convert.ToInt16(dt.Rows[0]["Sundays"]);
                Holidays = Convert.ToInt16(dt.Rows[0]["Holidays"]);
                if (Convert.ToInt16(dt.Rows[0]["Absents"]) <= adjustmentAbsent)
                {
                    absents = 0;
                }
                else
                {
                    absents = Convert.ToInt16(dt.Rows[0]["Absents"]) - adjustmentAbsent; //-leaves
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
                    //if (appointment_date > after15 && appointment_date > after23)
                    //{
                    //    absents += (appointment_date > after8 ? Holidays + 3 : 0);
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
                    totalfueldays = noofdays - (Sundays + Holidays + absents + Rule_absents + leaves);
                }

                //fueldays = noofdays - (absents + Convert.ToInt16(dt.Rows[0]["Sundays"]) + adjustmentAbsent);      adjustment Absent has to be include in fuel days as per order of Mr. Asif 19 June 2017
                fueldays = noofdays - (absents + Sundays + Holidays + Rule_absents + leaves);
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

        List<string> routeIDs = con.QueryAsync<string>($@"SELECT r.RouteCode FROM hr_employeeroutecode r WHERE r.Emp_No = @emp AND r.citycode = @citycode AND r.ToDate IS NULL And r.Codetype not in (3) ; ", new { @citycode = dropDownCity.SelectedValue.ToString(), @emp = emp_no }, commandTimeout: int.MaxValue).Result.ToList();
        if (routeIDs != null && routeIDs.Count > 0)
        {
            var ObjCodKpi = con.Query<CODKPIModel>(@"SELECT cd.Cour_id, cd.CODBonus AS CODBonus,cd.CODDeduction AS CODDeduction FROM hr_codcommission cd 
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

        qry = $@"SELECT 
IFNULL(SUM((
IFNULL(DOM_CREDIT,0)
+
IFNULL(LOCAL_CREDIT,0)
+
IFNULL(LOCAL_DLD,0)
+
IFNULL(DomesticDelivery,0)
+
IFNULL(INTL_CREDIT,0)
+
IFNULL(COD,0)
+
IFNULL(OVERNIGHT,0)
+
IFNULL(YB1KG,0)
+
IFNULL(YB2KG,0)
+
IFNULL(YB5KG,0)
+
IFNULL(YB10KG,0)
+
IFNULL(YB15KG,0)
+
IFNULL(YB25KG,0)
+
IFNULL(FLAYER,0)
+
IFNULL(DETAIN,0)
+
IFNULL(OVERLAND,0)
+
IFNULL(PREPAID,0)
+
IFNULL(LOVELINE,0)
+
IFNULL(INTL_CASH,0)
+
IFNULL(OLE_Credit_Booking,0)
+
IFNULL(OLE_Dispatch_Proper,0)
+
IFNULL(OLE_Transit_Dispatch,0)
+
IFNULL(OLE_Delivery_OPS,0)
+
IFNULL(OLE_Delivery,0)
+
IFNULL(MOFA_OTO,0)
+
IFNULL(MOFA_OTD,0)
+
IFNULL(Rms_Cod_Booking ,0)
+
IFNULL(AllInOne ,0)
+ 
IFNULL(DocumnetCare ,0)
+ 
IFNULL(MTD ,0)
+ 
IFNULL(VAS ,0)
+ 
IFNULL(IntlDox ,0)
+ 
IFNULL(IntlEconomy  ,0)
+ 
IFNULL(IntlParcel ,0)
+ 
IFNULL(ONUpto1kg ,0)
+ 
IFNULL(ONAbove1kg ,0)
+ 
IFNULL(ONUpto1kgRetailCOD ,0)
+ 
IFNULL(ONAbove1kgRetailCOD ,0)
+
IFNULL(EconomyRetail  ,0)
+ 
IFNULL(YB1KGRetail  ,0)
+ 
IFNULL(YB2KGRetail  ,0)
+ 
IFNULL(YB5KGRetail  ,0)
+ 
IFNULL(YB10KGRetail ,0)
+ 
IFNULL(YB15KGRetail  ,0)
+ 
IFNULL(YB25KGRetail ,0)
+ 
IFNULL(MyCollect  ,0)
+ 
IFNULL(Attestation ,0)
+
IFNULL(CEB_UpTo_2Kg ,0)
+ 
IFNULL(CEB_Above_2Kg ,0)
+ 
IFNULL(Cor_Economy_Booking,0) 
+ 
IFNULL(Cor_Ole_Booking,0)
+
IFNULL(CEB_Upto_2KG_Exis,0) 
+ 
IFNULL(CEB_Upto_2KG_New ,0)
+ 
IFNULL(CEB_Above_2Kg_Exis ,0)
+ 
IFNULL(CEB_Above_2Kg_New ,0)
+ 
IFNULL(ECON_Credit_Booking_Exis ,0)
+ 
IFNULL(ECON_Credit_Booking_New,0)
+ 
IFNULL(OLE_CORP_Booking_Exis ,0)
+ 
IFNULL(OLE_CORP_Booking_New,0) 
+ 
IFNULL(Project_Local_Exis,0) 
+ 
IFNULL(Project_Local_New ,0)
+ 
IFNULL(Project_Domestic_Exis ,0)
+ 
IFNULL(Project_Domestic_New,0)
+ 
IFNULL(CASH_EXP_BKG_UpTo_2Kg ,0)
+ 
IFNULL(CASH_EXP_BKG_Above_2Kg ,0)
+ 
IFNULL(CASH_Leop_BOX_Above_2Kg  ,0)
+ 
IFNULL(CASH_Economy_Booking ,0)
+ 
IFNULL(CASH_OLE_Booking,0)
+
IFNULL(Insurance_Com,0)
)) +(SELECT IFNULL(SUM(Amount),0) FROM hr_empcommadjdtl WHERE YEAR = " + ddlYear.SelectedValue + " AND MONTH = " + ddlMonth.SelectedValue + " AND Emp_no = '" + emp_no + "'),0) - IFNULL(SUM(Retail_Deduction),0) AS Commission FROM hr_commissionprocess WHERE YEAR=" + ddlYear.SelectedValue + " AND MONTH=" + ddlMonth.SelectedValue + " AND emp_no= '" + emp_no + "' ";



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
    private DataTable GetTotalFuelPricess(MySqlConnection con)
    {


        string sqlQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',Date(ToDate)) AS ToDate,Price FROM hr_fuelprices  
        WHERE  fromdate BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{to.ToString("yyyy-MM-dd")}' AND IFNULL(todate,'2099-08-28') AND `TYPE`='002' ORDER BY CODE;";

        var fulesPricesDate = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);

        return fulesPricesDate;
    }

    int[] present;
    int[] _DaysInMonth;


    //private bool ProcessFuel(MySqlConnection con, string emp_no)
    //{
    //    totalfuelamount = 0;
    //    decimal fperday = 0;
    //    decimal famount = 0;
    //    //       decimal fuelperday = 0;
    //    decimal fuelamount = 0;
    //    decimal extra_fuel_amt = 0;
    //    int presentMonthWise = 0;
    //    famount = 0;
    //    int absents = 0;
    //    int sundays = 0;
    //    int holidays = 0;
    //    int leaves = 0;
    //    int ruleAbsents = 0;
    //    int adjustmnetabsent = 0;
    //    int year = int.Parse(ddlYear.SelectedValue);
    //    int month = int.Parse(ddlMonth.SelectedValue);
    //    int totalDaysInCurrentMonth = DateTime.DaysInMonth(year, month);
    //    int totalDaysInMonth = 0;
    //    int previousmonth = 0;
    //    int daysInPrevMonth = 0;
    //    int presentdaycount = 0;







    //    qry = "SELECT Fcode, Emp_No, Fuel_Pday, Fuel_mode, FromDate FROM hr_employeefueldetails WHERE @salarydate BETWEEN fromdate AND IFNULL(todate, '2099-08-28') AND emp_no=@emp_no ORDER BY CODE DESC LIMIT 1";
    //    List<MySqlParameter> _params = new List<MySqlParameter>()
    //{
    //    new MySqlParameter("@emp_no", emp_no),
    //    new MySqlParameter("@salarydate", salarydate.ToString("yyyy/MM/dd")),
    //};

    //    dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

    //    if (dt != null && dt.Rows.Count > 0)
    //    {
    //        string fuelMode = string.Empty;
    //        foreach (DataRow dr in dt.Rows)
    //        {
    //            fperday = Convert.ToDecimal(dr["Fuel_Pday"]);
    //            fuelMode = dr["Fuel_mode"].ToString();

    //            #region Fuel Days Calculation for Current Month Recruits
    //            var fromDate = Convert.ToDateTime(dr["FromDate"]);
    //            year = int.Parse(ddlYear.SelectedValue);
    //            month = int.Parse(ddlMonth.SelectedValue);

    //            if (2022 == 2022 && 5 == 5)
    //            {
    //                string qry = "SELECT Absents, Sundays, Holidays, Late, Leaves, ruleAbsents, Notout, Early, adjustmentLate, adjustmentAbsent, adjustmentRAbsent " +
    //                             "FROM hr_employeeattendanceprocess " +
    //                             "WHERE YEAR = @year AND MONTH = @month AND emp_no = @emp_no";

    //                var attDays = DAL.ExecuteDataTable(con, CommandType.Text, qry,
    //                    new MySqlParameter("@year", ddlYear.SelectedValue),
    //                    new MySqlParameter("@month", ddlMonth.SelectedValue),
    //                    new MySqlParameter("@emp_no", emp_no));

    //                if (attDays != null && attDays.Rows.Count > 0)
    //                {
    //                    foreach (DataRow _day in attDays.Rows)
    //                    {
    //                        absents = Convert.ToInt32(_day["Absents"]);
    //                        sundays = Convert.ToInt32(_day["Sundays"]);
    //                        holidays = Convert.ToInt32(_day["Holidays"]);
    //                        leaves = Convert.ToInt32(_day["Leaves"]);
    //                        ruleAbsents = Convert.ToInt32(_day["ruleAbsents"]);
    //                        adjustmnetabsent = Convert.ToInt32(_day["adjustmentAbsent"]);

    //                        previousmonth = month - 1;

    //                        if (previousmonth == 0)
    //                        {
    //                            previousmonth = 12;
    //                            year--;
    //                        }
    //                        daysInPrevMonth = DateTime.DaysInMonth(year, previousmonth);

    //                        var countdays = daysInPrevMonth - 25;
    //                        totalDaysInMonth = countdays + 25;
    //                        presentdaycount = totalDaysInMonth - (absents + holidays + leaves + sundays + ruleAbsents) + adjustmnetabsent;

    //                        if (presentdaycount < 0)
    //                        {
    //                            presentdaycount = 0;
    //                        }



    //                    }
    //                    presentMonthWise = presentdaycount;
    //                }




    //                if (fuelMode == "PD")
    //                {
    //                    previousmonth = month - 1;

    //                    if (previousmonth == 0)
    //                    {
    //                        previousmonth = 12;
    //                        year--;
    //                    }
    //                    daysInPrevMonth = DateTime.DaysInMonth(year, previousmonth);

    //                    for (int day = 26; day <= daysInPrevMonth; day++)
    //                    {
    //                        var __day = new DateTime(year, previousmonth, day);

    //                        var fuelQuery = $@"SELECT DATE(`FromDate`) AS FromDate, 
    //                              IF(`ToDate` IS NULL, '{to.ToString("yyyy-MM-dd")}', DATE(ToDate)) AS ToDate, 
    //                              Price 
    //                       FROM hr_fuelprices  
    //                       WHERE fromdate <= '{__day.ToString("yyyy-MM-dd")}' 
    //                         AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' 
    //                         OR ToDate IS NULL AND `TYPE`='002' 
    //                       ORDER BY CODE LIMIT 1;";

    //                        var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);
    //                        famount = Convert.ToDecimal(dtt.Rows[0][2].ToString());
    //                        fuelamount += fperday * famount;

    //                    }

    //                    totalDaysInCurrentMonth = DateTime.DaysInMonth(year, month);
    //                    for (int day = 1; day <= 25; day++)
    //                    {
    //                        var __day = new DateTime(year, month, day);

    //                        var fuelQuery = $@"SELECT DATE(`FromDate`) AS FromDate, 
    //                              IF(`ToDate` IS NULL, '{to.ToString("yyyy-MM-dd")}', DATE(ToDate)) AS ToDate, 
    //                              Price 
    //                       FROM hr_fuelprices  
    //                       WHERE fromdate <= '{__day.ToString("yyyy-MM-dd")}' 
    //                         AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' 
    //                         OR ToDate IS NULL AND `TYPE`='002' 
    //                       ORDER BY CODE LIMIT 1;";

    //                        var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);
    //                        famount = Convert.ToDecimal(dtt.Rows[0][2].ToString());
    //                        fuelamount += fperday * famount;
    //                    }
    //                    //only caluculate fuelday for pd employee 
    //                    fueldays = presentMonthWise;
    //                    totalfuelamount += (fuelamount / totalDaysInMonth) * presentMonthWise;
    //                    totalfuelamount = Math.Round(totalfuelamount, 2);


    //                }


    //                else if (fuelMode == "FL")
    //                {
    //                    previousmonth = month - 1;

    //                    if (previousmonth == 0)
    //                    {
    //                        previousmonth = 12;
    //                        year--;
    //                    }
    //                    daysInPrevMonth = DateTime.DaysInMonth(year, previousmonth);
    //                    for (int day = 26; day <= daysInPrevMonth; day++)
    //                    {
    //                        var __day = new DateTime(year, previousmonth, day);

    //                        var fuelQuery = $@"SELECT DATE(`FromDate`) AS FromDate, 
    //                              IF(`ToDate` IS NULL, '{to.ToString("yyyy-MM-dd")}', DATE(ToDate)) AS ToDate, 
    //                              Price 
    //                       FROM hr_fuelprices  
    //                       WHERE fromdate <= '{__day.ToString("yyyy-MM-dd")}' 
    //                         AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' 
    //                         OR ToDate IS NULL AND `TYPE`='002' 
    //                       ORDER BY CODE LIMIT 1;";

    //                        var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);
    //                        famount = Convert.ToDecimal(dtt.Rows[0][2].ToString());
    //                        fuelamount += fperday * famount;


    //                    }

    //                    totalDaysInCurrentMonth = DateTime.DaysInMonth(year, month);
    //                    for (int day = 1; day <= 25; day++)
    //                    {
    //                        var __day = new DateTime(year, month, day);

    //                        var fuelQuery = $@"SELECT DATE(`FromDate`) AS FromDate, 
    //                              IF(`ToDate` IS NULL, '{to.ToString("yyyy-MM-dd")}', DATE(ToDate)) AS ToDate, 
    //                              Price 
    //                       FROM hr_fuelprices  
    //                       WHERE fromdate <= '{__day.ToString("yyyy-MM-dd")}' 
    //                         AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' 
    //                         OR ToDate IS NULL AND `TYPE`='002' 
    //                       ORDER BY CODE LIMIT 1;";

    //                        var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);
    //                        famount = Convert.ToDecimal(dtt.Rows[0][2].ToString());
    //                        fuelamount += fperday * famount;
    //                    }
    //                    var presentFl = totalDaysInMonth - absents + adjustmnetabsent + leaves;

    //                    fueldays = presentFl;
    //                    totalfuelamount += (fuelamount / totalDaysInMonth) * fueldays;
    //                    totalfuelamount = Math.Round(totalfuelamount, 2);
    //                }
    //                else if (fuelMode == "FA")
    //                {



    //                    var prsentcountFA = totalDaysInMonth - absents + adjustmnetabsent + leaves;
    //                    //only calculate fuel day to FA
    //                    fueldays = prsentcountFA;

    //                    totalfuelamount = (fperday / totalDaysInMonth) * fueldays;
    //                    totalfuelamount = Math.Round(totalfuelamount, 2);



    //                }
    //            }
    //            #endregion

    //            // Handle extra fuel logic
    //            //if (extra_fuel > 0)
    //            //{
    //            //    extra_fuel_amt = extra_fuel * fperday;
    //            //    totalfuelamount += extra_fuel_amt;
    //            //}

    //            if (extra_days > 0)
    //            {
    //                //if (fuelMode == "FA")
    //                //{
    //                //    extra_fuel_amt = (extra_days * (fperday / totalDaysInMonth));
    //                //    totalfuelamount += extra_fuel_amt;
    //                //    totalfuelamount = Math.Round(totalfuelamount, 2);
    //                //}
    //                if (fuelMode == "PD")
    //                {
    //                    extra_fuel_amt = (extra_days * fperday) * famount;
    //                    totalfuelamount += extra_fuel_amt;
    //                    totalfuelamount = Math.Round(totalfuelamount, 2);
    //                }
    //                //else if (fuelMode == "FL")
    //                //{
    //                //    extra_fuel_amt = (extra_days * fperday) * famount;
    //                //    totalfuelamount += extra_fuel_amt;

    //                //}
    //            }
    //            //else if (extra_fuel > 0)
    //            //{
    //            //    extra_fuel_amt = extra_fuel * famount;
    //            //}
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //    }
    //    return true;
    //}
    private bool ProcessFuel(MySqlConnection con, string emp_no)
    {
        decimal fperday = 0;
        decimal famount = 0;
        decimal famount_total = 0;
        fuelperday = 0;
        fuelamount = 0;
        extra_fuel_amt = 0;
        var tempMonth = 0;
        var temyear = 0;
        famount = FuelAvrgPric;
        famount_total = FuelAvrgPric1;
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
                    //famount = 0;
                    fperday = Convert.ToDecimal(dr["Fuel_Pday"]);
                    fuelMode = dr["Fuel_mode"].ToString();
                    /*  DataRow[] _dr = fuel_prices.Select("type='" + dr["Fcode"] + "'");
                      if (_dr != null)
                      {
                          if (_dr.Count() > 0)
                          {
                            //  famount = Convert.ToDecimal(_dr[0]["Price"]);
                          }
                          else
                          {
                             // famount = 0;
                          }
                      }
                      else
                      {
                         // famount = 0;
                      } */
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
                                    temyear = year - 1; ;
                                }
                                else
                                {
                                    tempMonth = month - 1;
                                    temyear = year;
                                }

                            }
                            else
                            {
                                tempMonth = month;

                                temyear = year;
                            }


                            var __day = new DateTime(temyear, tempMonth, present[monthDay]);

                            if (__day.DayOfWeek != DayOfWeek.Sunday && presentDays.Contains(__day.Day))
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
                        // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                        var daysInMonth = 28;
                        fperday = (fperday / daysInMonth);

                        for (int i = 0; i < _DaysInMonth.Count(); i++)
                        {
                            if (_DaysInMonth[i] == 26 || _DaysInMonth[i] == 27 || _DaysInMonth[i] == 28 || _DaysInMonth[i] == 29 || _DaysInMonth[i] == 30 || _DaysInMonth[i] == 31)
                            {
                                if (month - 1 == 0)
                                {
                                    tempMonth = 12;
                                    temyear = year - 1; ;
                                }
                                else
                                {
                                    tempMonth = month - 1;
                                    temyear = year;
                                }
                            }
                            else
                            {
                                tempMonth = month;
                                temyear = year;
                            }

                            var __day = new DateTime(temyear, tempMonth, _DaysInMonth[i]);

                            fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
                                                 WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE LIMIT 1;";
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
                            fueldays = fueldays > 30 ? 31 : fueldays;
                            totalfueldays = fueldays;
                        }
                        //var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                        // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
                        var daysInMonth = 28;
                        //fuelamount = (fperday / daysInMonth) * totalfueldays;
                        fuelamount = (fperday / daysInMonth) * daysInMonth;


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

                    extra_fuel_amt = extra_fuel * famount_total;
                }
                if (extra_days > 0)
                {
                    if (fuelMode == "FA")
                    {
                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
                        //  extra_fuel = (extra_days * (fperday / 30));
                        extra_fuel_amt += (extra_days * (fperday / 28));
                    }
                    else if (fuelMode == "PD")
                    {
                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
                        //  extra_fuel = extra_fuel + (extra_days * fperday);
                        extra_fuel_amt += (extra_days * fperday) * famount_total;
                    }
                    else if (fuelMode == "FL")
                    {
                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
                        extra_fuel_amt += (extra_days * fperday * famount_total);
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
                extra_fuel_amt = extra_fuel * famount_total;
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
        //qry = $@"SELECT IFNULL(Amount,0) Amount ,f.`Extra_TypeID`,ex.`GLID`,ex.`IsTaxable`
        //FROM hr_employee_extras_fixed f
        //LEFT JOIN `hr_extratype` ex ON ex.`ETId` = f.`Extra_TypeID`
        //WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC ";

        qry = $@"SELECT 
    SUM(IFNULL(f.Amount, 0)) AS Amount, 
    f.`Extra_TypeID`, 
    ex.`GLID`, 
    ex.`IsTaxable`
FROM 
    hr_employee_extras_fixed f
LEFT JOIN 
    `hr_extratype` ex ON ex.`ETId` = f.`Extra_TypeID`
WHERE 
    f.emp_no = @emp_no 
    AND @salarydate BETWEEN f.fromdate AND IFNULL(f.todate, '2099-08-28')
    and f.Extra_TypeID <> 33
GROUP BY 
    f.`Extra_TypeID`, 
    ex.`GLID`, 
    ex.`IsTaxable`;
 ";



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

                for (int i = 0; i < dt.Rows.Count; i++)
                {


                    decimal efAmount = Convert.ToDecimal(dt.Rows[i]["Amount"]);
                    if (efAmount > 0)
                    {
                        if (Convert.ToBoolean(dt.Rows[i]["IsTaxable"]))
                        {
                            extra_amountTaxable += efAmount;
                        }
                        else
                        {
                            extra_amount += efAmount;

                            // extra_amount += extra_amount;
                        }
                        DataRow row = Ds.Tables[1].NewRow();
                        row["SalaryYear"] = ddlYear.SelectedValue;
                        row["SalaryMonth"] = ddlMonth.SelectedValue;
                        row["Emp_No"] = emp_no;
                        row["Description"] = "Extra: " + ((LCS.EExtraType)Convert.ToInt32(dt.Rows[i]["Extra_TypeID"])).ToString();
                        row["Amount"] = efAmount;
                        row["type"] = "E";
                        row["glcode"] = Convert.ToInt32(dt.Rows[i]["GLID"]);
                        row["Deduction_Type"] = Convert.ToInt32(dt.Rows[i]["Extra_TypeID"]); // Deduction_Type only column name value is extratype (Deduction_Type = extratype)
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
                        var perday = Convert.ToDecimal(dt.Rows[i]["Amount"]) / 30;
                        // deduction += noofabsents * perday;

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
 WHERE ex.emp_no=@emp_no AND `YEAR`=@year AND `MONTH`=@month  AND `Status`=2 GROUP BY ex.emp_no,`YEAR`,`MONTH`,ex.extra_type";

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
                    int noofabsents;
                    if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays >= 28)
                    {
                        noofabsents = 30;
                    }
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
                    row["Description"] = "Partime Absent(s) Deduction: ";
                    row["Amount"] = noofabsents * perday;
                    row["type"] = "D";
                    row["Deduction_Type"] = "PA";
                    row["glcode"] = 152;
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
                        if (((absents + Rule_absents) > 30 ? 30 : (absents + Rule_absents)) > 0)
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
                                rrow["Description"] = "Allowance Absent(s) Deduction: ";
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
        // qry = "SELECT b.fullname, Emp_No, b.type, b.Pct_Amount, b.Fix_Amount,b.exclude_absent,b.Code,b.glcode FROM hr_employeead_details a INNER JOIN hr_allow_ded_details b ON a.ad_code = b.code WHERE emp_no=@emp_no AND @salarydate BETWEEN EffectiveFrom AND IFNULL(EffectiveTo,'2099-08-28') ORDER BY b.code";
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
                                        if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 29)
                                        { dedcount = 30 * percount; }
                                        else
                                        {
                                            dedcount = (absents + Rule_absents) * percount;
                                        }
                                    }
                                }
                                else
                                {
                                    if (absents + Rule_absents + Holidays + Sundays >= 30 || absents + Rule_absents + Holidays + Sundays > 29)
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
                                rrow["Description"] = "Allowance Absent(s) Deduction: ";
                                rrow["Amount"] = dedcount;
                                rrow["type"] = "D";
                                rrow["Deduction_Type"] = "AD";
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
                    row["type"] = dr["Type"].ToString() == "A" ? "A" : "D";
                    row["Description"] = (dr["Type"].ToString() == "A" ? "Allowance: " : "Deduction: ") + dr["FullName"].ToString();
                    row["Amount"] = allowance_deduction_amount;
                    row["Deduction_Type"] = "AD";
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

        qry = @" SELECT LD_No, Emp_No, loancode, l.fullname, DisbursedDate, DisbursedAmount, DeductionInstallments, DeductionStartDate,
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
                        if (Convert.ToInt32(dr["DeductionInstallments"]) > 0)
                        {
                            Installment_amt = Convert.ToDecimal(dr["DisbursedAmount"]) / Convert.ToDecimal(dr["DeductionInstallments"]);
                        }
                        else
                        {
                            Installment_amt = Convert.ToDecimal(dr["DisbursedAmount"]);
                        }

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
                        qry = "SELECT * FROM hr_employeeloandeduction WHERE LD_No=@loandedno  AND Comments = @Comments ";
                        List<MySqlParameter> _params1 = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@loandedno",dr["LD_No"]),
                            new MySqlParameter("@Comments","From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue),

                        };
                        DataTable dtIsDeducted = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params1.ToArray());//check here
                        if (dtIsDeducted.Rows.Count > 0)
                        {
                            continue;
                        }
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
        //qry = "SELECT hpf.amount,hpf.Remarks,hpf.Type  FROM hr_penalty_fine hpf WHERE DATE(hpf.FineDate) BETWEEN @from AND @to AND hpf.code = @emp_no";
        qry = $@"SELECT
    CASE
        WHEN ROW_NUMBER() OVER (PARTITION BY hpf.Remarks ORDER BY hpf.FineDate) > 1
        THEN CONCAT(hpf.Remarks, ' (', ROW_NUMBER() OVER (PARTITION BY hpf.Remarks ORDER BY hpf.FineDate), ')')
        ELSE hpf.Remarks
    END AS Remarks,
    hpf.amount,
    hpf.Type
FROM hr_penalty_fine hpf
WHERE DATE(hpf.FineDate) BETWEEN @from AND @to
    AND hpf.code =@emp_no;";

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
                    row["Amount"] = Convert.ToDecimal(dr["amount"]);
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
        decimal others_extras = OtherFixedExtras(emp_no);
        decimal Deduc = Ded(emp_no);
        decimal NewBasicForDayHour = NewBasicSalary(emp_no);
        // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
        grosspay = 0;
        var daysInMonth = 28;
        total_deductions = 0;
        decimal perday = 0;
        decimal perhour = 0;
        cashamount = 0;
        tax = 0;

        perday = (NewBasicForDayHour + cashamount) / daysInMonth;
        perhour = perday / Convert.ToDecimal(shifthours.TotalHours == 0 || shifthours.TotalHours > 8 || (shifthours.TotalHours > 4 && shifthours.TotalHours < 8) ? 8 : shifthours.TotalHours);

        //Getting Extra Days salaries City wise
        if (fixed_extra_days)
        {
            extra_days += fixed_extra_days_value;
        }

        // Calculate Extras
        if (perday <= 500)
        {
            perday = 500;
        }
        extra_days_amt = perday * extra_days;
        extra_hours_amt = perhour * extra_hours;

        // ** change by Faheem on 1-3-2016
        // currentsalary = (30 - (absents + Rule_absents)) * perday;
        currentsalary = basicsalary + cashamount;
        decimal totalFixedGross = TotalFixedGross(emp_no);


        // absentamount = ((absents + Rule_absents ) > 28 ? 30 : (absents + Rule_absents )) * perday;
        absentamount = ((absents + Rule_absents) * (totalFixedGross + others_extras) / daysInMonth);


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
        if (workeddays == daysInMonth)
        {

            deduction += allownce_deduction;
        }
        else
        {
            //absentamount += allownce_deduction;
            deduction += Deduc;
        }
        // deduction += allownce_deduction; // revert above code /
        //**** Calculate Total Deductions ****/
        total_deductions += absentamount;
        total_deductions += deduction;
        total_deductions += loan;
        total_deductions += Advance_salary;
        //  total_deductions += fuelCardUsage;
        // total_deductions += CODKPIDeduction;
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

                //DateTime fiscalSDate = LCS.StartDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
                //DateTime fiscalESDate = LCS.EndDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));

                //// Calculate the end date for the first six-month period
                ////DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(4).AddDays(-1);
                ////DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(4).AddDays(-1);
                //DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(5);

                //// Get the months for the first six-month period
                //Array noOfMonths = LCS.GetMonths(fiscalSDate, fiscalSixMonthEndDate);



                string fDate = noOfMonths.Length > 0 ? noOfMonths.GetValue(0).ToString() : fiscalSDate.ToString("yyyy-MM-dd");
                string tDate = noOfMonths.Length > 0 ? noOfMonths.GetValue(noOfMonths.Length - 1).ToString() : fiscalESDate.ToString("yyyy-MM-dd");
                // Array forwardNoOfMonths = LCS.GetMonths(Convert.ToDateTime(ddlMonth.SelectedValue.ToString() + "/01/" + ddlYear.SelectedValue.ToString()), fiscalESDate);
                Array forwardNoOfMonths = LCS.GetMonths(Convert.ToDateTime(ddlMonth.SelectedValue.ToString() + "/09/" + ddlYear.SelectedValue.ToString()), fiscalESDate);
                decimal previousExtra_Amount_Taxable = 0;
                decimal previoustax = 0;
                decimal previousSalary = 0;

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

                decimal SumTotalYearlySalary = 0;
                if (StateHelper.user_role == "023")
                {
                    SumTotalYearlySalary = previousSalary + remainingMonthSalary + previousExtra_Amount_Taxable + extra_amountTaxable; //+ amount_cash;
                }
                else
                {
                    SumTotalYearlySalary = previousSalary + remainingMonthSalary + previousExtra_Amount_Taxable + extra_amountTaxable;
                }





                decimal yearlysalary = SumTotalYearlySalary;  //(grosspay- amount_cash) * 12;
                                                              // var slab1 = tax_slabs.AsEnumerable().Where(a => Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(Convert.ToInt32(yearlysalary))).SingleOrDefault();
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

                if (emptype.EmpType == "005")
                { tax = emptype.IsFiler ? ((grosspay - amount_cash) * 11) / 100 : ((grosspay - amount_cash) * 22) / 100; }
                //  tax = 4496;
                if (StateHelper.user_role == "023")
                {

                    total_deductions += PenaltyDeduction;
                    total_deductions += tax;
                    //   grosspay += extra_amountTaxable;
                    Amount_bank = grosspay - amount_cash;
                    Amount_bank -= total_deductions;
                    // amount_cash = 0;


                }
                else
                {

                    total_deductions += tax;
                    //  grosspay +=extra_amountTaxable;
                    Amount_bank = grosspay - amount_cash - tax;
                    //total_deductions = total_deductions - tax;
                    // previoius added line
                    //   Amount_bank -= total_deductions;

                    // new added line
                    amount_cash -= total_deductions;
                    decimal tempDecution = PenaltyDeduction;
                    tempDecution += fuelCardUsage;
                    tempDecution += CODKPIDeduction;


                    if (amount_cash <= 0)
                    {
                        tempDecution = amount_cash - (PenaltyDeduction + fuelCardUsage + CODKPIDeduction);
                        amount_cash = amount_cash - (PenaltyDeduction + fuelCardUsage + CODKPIDeduction);
                        amount_cash = amount_cash <= 0 ? 0 : amount_cash;
                        if (tempDecution <= 0 && amount_cash == 0)
                        {
                            Amount_bank = Amount_bank + tempDecution;

                        }
                    }
                    total_deductions += PenaltyDeduction;
                    total_deductions += fuelCardUsage;
                    total_deductions += CODKPIDeduction;

                    //  }
                }
            }
        }
        else
        {
            cashamount = 0;
            grosspay += extra_amountTaxable;

            if (emptype.EmpType == "005")
            { tax = emptype.IsFiler ? ((grosspay - amount_cash) * 11) / 100 : ((grosspay - amount_cash) * 22) / 100; }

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
AND ( f.FromDate BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' AND  MONTH(f.ToDate) = @month AND YEAR(f.ToDate)  = @year)
UNION
SELECT f.`Emp_No`,f.`FuelCardNo`,f.`FromDate`,f.`ToDate` FROM `hr_fuelcarddetail` f 
WHERE f.emp_no=@emp_no
AND ( f.FromDate BETWEEN '{from.ToString("yyyy-MM-dd")}' AND '{tmpenddt.ToString("yyyy-MM-dd")}' OR  f.ToDate IS NULL) ";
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
    protected void dropDownCity_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (dropDownCity.SelectedValue == "00")
        {
            //  rowDept.Visible = false;
        }
        else
        {
            BindDepartmentCombo(dropDownCity.SelectedValue);
        }
    }

    private void BindDepartmentCombo(string cityId)
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_department where city_id = '" + cityId + "' order by FullName asc");
            if (dt != null && dt.Rows.Count > 0)
            {
                //DataRow dr = dt.NewRow();
                //dr["FullName"] = "Please Select Department";
                //dr["CODE"] = "00";
                //dt.Rows.InsertAt(dr, 0);
                //ddlDepartment.DataTextField = "FullName";
                //ddlDepartment.DataValueField = "CODE";
                //ddlDepartment.DataSource = dt;
                //ddlDepartment.DataBind();

                //rowDept.Visible = true;
            }
            else
            {
                //rowDept.Visible = false;
            }
        }
    }
    public DataTable IsSalaryAlreadyProcessed(string empCode)
    {
        DataTable isExist = null;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select * from hr_salaryprocessed_hdr where SalaryMonth ='" + ddlMonth.SelectedValue + "' and SalaryYear = '" + ddlYear.SelectedValue + "' and Emp_No = '" + empCode + "' ";
            isExist = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, query);
        }

        return isExist;
    }
    public DataTable IsAlreadyPrinted(string empCode)
    {
        DataTable isExist = null;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select * from hr_salaryvouchers_status where month ='" + ddlMonth.SelectedValue + "' and year = '" + ddlYear.SelectedValue + "' and emp_no = '" + empCode + "' ";
            isExist = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, query);
        }

        return isExist;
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
    public int getUserIdApproval(int station)
    {
        int userid = 0;
        using (var _connection = DAL.GetConnection())
        {
            string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
            string query = @"select user_id from " + GLCatlog + "temp_user_approval where gl_cityId =" + station;
            userid = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return userid;

    }
    public int getOldNetSalary(string Emp_No)
    {
        int sal = 0;
        using (var _connection = DAL.GetConnection())
        {
            string query = @"select NetPay from  hr_Logsalaryprocessed_hdr where Emp_No='" + Emp_No + "' and SalaryMonth=" + int.Parse(ddlMonth.SelectedValue) + "  and SalaryYear= " + int.Parse(ddlYear.SelectedValue) + " order by processcount desc limit 1;";
            sal = Convert.ToInt32(DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, query));
        }

        return sal;

    }

    //IsAreadyInApproval
    public bool IsAreadyInApproval(MySqlConnection con, string empCode)
    {
        string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
        DataTable isExist = null;
        bool isapproved = false;
        string query = @"select * from " + GLCatlog + "finance_salaryProcessApproval where month =" + ddlMonth.SelectedValue + " and year = " + ddlYear.SelectedValue + " and Emp_no = '" + empCode + "' and status is null";
        isExist = DAL.ExecuteDataTable(con, CommandType.Text, query);
        if (isExist.Rows.Count > 0)
            isapproved = true;
        else
            isapproved = false;

        return isapproved;
    }

    public int CreateApproval(MySqlConnection con, string empCode)
    {
        int oldsal = getOldNetSalary(Emp_code);
        string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
        string insert = @"INSERT INTO " + GLCatlog + "finance_salaryProcessApproval(Emp_no,month,year,Old_NetSalary,New_NetSalary,Hr_DeptId) values ('" + Emp_code + "'," + int.Parse(ddlMonth.SelectedValue) + "," + int.Parse(ddlYear.SelectedValue) + "," + oldsal + "," + Math.Round(grosspay - total_deductions) + "," + Department + ")";
        int rowsaffected = DAL.ExecuteNonQuery(con, CommandType.Text, insert);
        bool ifExist = IsApprovalExist(con);
        if (!ifExist)
            insert = @"INSERT INTO " + GLCatlog + "finance_approval(subModuleId,Description,count,user_id,created_date,Controller,Action,Area) values (26,'Salary Approval for the month of " + ddlMonth.SelectedValue + " " + ddlYear.SelectedValue + "',1," + user_id + ",now(),'SalaryApproval','Index','Finance')";
        else
            insert = @"update " + GLCatlog + "finance_approval set count=count+1 ,modify_date=now() where subModuleId=26 and user_id=" + user_id;

        rowsaffected += DAL.ExecuteNonQuery(con, CommandType.Text, insert);
        return rowsaffected;
    }
    private int MaintainLog(MySqlConnection con, string Emp_code)
    {
        int result = 0;
        try
        {
            string query = @" insert into hr_Logsalaryprocessed_hdr SELECT SalaryYear, SalaryMonth, Emp_No, Dept, SalaryProcessedDate, BasicSalary, WorkedDays, currentsalary, AbsentDays, RAbsentDays, Absent_amt, OT_Amount, PT_Amount, extra_hours, extra_hours_amt, extra_days, extra_days_amt, extra_fuel, extra_fuel_amt, Extra_amount, Fuel_pday, Fuel_days, Fuel_Amount, CommAmount, Allowances, deductions, Loan, loan_balance, Advance, Tax, GrossPay, Total_Deduction, NetPay, CashPayment, amount_bank, amount_cash, Payment_Mode, Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date, (select sum(processcount) + 1  from (select count(*) as processcount from hr_Logsalaryprocessed_hdr where SalaryYear = @year1 and SalaryMonth= @month1 and Emp_No = @emp_no union select 0 as processcount) as xb) as processcount, IsPrint, IsPaid, createdStation,CreatedLocation FROM hr_salaryprocessed_hdr where SalaryYear = @year1 and SalaryMonth= @month1 and Emp_No = @emp_no;";
            List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@month1",ddlMonth.SelectedValue),
                            new MySqlParameter("@year1",ddlYear.SelectedValue),
                            new MySqlParameter("@emp_no", Emp_code),
                        };
            string queryDtl = @"insert into hr_Logsalaryprocessed_dtl SELECT * from hr_salaryprocessed_dtl where SalaryMonth =@month1 and SalaryYear = @year1 and Emp_no = @emp_no";
            int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query, _params.ToArray());
            noOfRowsInserted += DAL.ExecuteNonQuery(con, CommandType.Text, queryDtl, _params.ToArray());
            result = noOfRowsInserted;

        }
        catch (Exception ex)
        {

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

        // con.Close();
        return result;
    }

    private int UpdateDifference(MySqlConnection con, string Emp_code)
    {
        int result = 0;
        try
        {
            string query = @"update Diff_hr_salaryprocessed_hdr diff join hr_salaryprocessed_hdr hdr 
                    on hdr.Emp_No = diff.Emp_No and hdr.SalaryMonth=diff.SalaryMonth and diff.SalaryYear = hdr.SalaryYear join hr_Logsalaryprocessed_hdr log 
                    on hdr.Emp_No = log.Emp_No and log.SalaryMonth = hdr.SalaryMonth and hdr.SalaryYear = log.SalaryYear
                    set diff.BasicSalary = diff.BasicSalary+hdr.BasicSalary-log.BasicSalary,diff.WorkedDays=diff.WorkedDays+hdr.WorkedDays-log.WorkedDays,
                    diff.currentsalary=diff.currentsalary+log.currentsalary-hdr.currentsalary,diff.AbsentDays=diff.AbsentDays+hdr.AbsentDays-log.AbsentDays, 
                    diff.RAbsentDays=diff.RAbsentDays+hdr.RAbsentDays-log.RAbsentDays,diff.Absent_amt=diff.Absent_amt+hdr.Absent_amt-log.Absent_amt
                    ,diff.OT_Amount=diff.OT_Amount+hdr.OT_Amount-log.OT_Amount,diff.PT_Amount=diff.PT_Amount+hdr.PT_Amount-log.PT_Amount, 
                    diff.extra_hours=diff.extra_hours+hdr.extra_hours-log.extra_hours,diff.extra_hours_amt=diff.extra_hours_amt+hdr.extra_hours_amt-log.extra_hours_amt
                    ,diff.extra_days=diff.extra_days+hdr.extra_days-log.extra_days, 
                    diff.extra_days_amt=diff.extra_days_amt+hdr.extra_days_amt-log.extra_days_amt,diff.extra_fuel=diff.extra_fuel+hdr.extra_fuel-log.extra_fuel, 
                    diff.extra_fuel_amt=diff.extra_fuel_amt+log.extra_fuel_amt-hdr.extra_fuel_amt,diff.Extra_amount=diff.Extra_amount+hdr.Extra_amount-log.Extra_amount
                    ,diff.Fuel_pday=diff.Fuel_pday+hdr.Fuel_pday-log.Fuel_pday,
                    diff.Fuel_days=diff.Fuel_days+hdr.Fuel_days-log.Fuel_days,diff.Fuel_Amount=diff.Fuel_Amount+hdr.Fuel_Amount-log.Fuel_Amount
                    ,diff.CommAmount=diff.CommAmount+hdr.CommAmount-log.CommAmount, diff.Allowances=diff.Allowances+hdr.Allowances-log.Allowances,
                    diff.deductions=diff.deductions+hdr.deductions-log.deductions, diff.Loan=diff.Loan+hdr.Loan-log.Loan,
                    diff.loan_balance=diff.loan_balance+hdr.loan_balance-log.loan_balance, diff.Advance=diff.Advance+hdr.Advance-log.Advance, 
                    diff.Tax=diff.Tax+hdr.Tax-log.Tax, diff.GrossPay=diff.GrossPay+hdr.GrossPay-log.GrossPay, 
                    diff.Total_Deduction=diff.Total_Deduction+hdr.Total_Deduction-log.Total_Deduction,diff.NetPay=diff.NetPay+hdr.NetPay-log.NetPay, 
                    diff.CashPayment=diff.CashPayment+hdr.CashPayment-log.CashPayment, diff.amount_bank=diff.amount_bank+hdr.amount_bank-log.amount_bank,
                    diff.amount_cash=diff.amount_cash+hdr.amount_cash-log.amount_cash, diff.Comments='Difference Added',diff.UpdatedBy=@updatedby,diff.Updated_Date = now()
                    where diff.SalaryYear = @year1 and diff.SalaryMonth= @month1 and diff.Emp_No = @emp_no;";
            List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@month1",ddlMonth.SelectedValue),
                            new MySqlParameter("@year1",ddlYear.SelectedValue),
                            new MySqlParameter("@emp_no", Emp_code),
                            new MySqlParameter("@updatedby",StateHelper.userid ),
                        };
            string queryDtl = @"update Diff_hr_salaryprocessed_dtl diff join hr_salaryprocessed_dtl dtl 
                on dtl.Emp_No = diff.Emp_No and dtl.SalaryMonth=diff.SalaryMonth and diff.SalaryYear = dtl.SalaryYear 
                left join hr_Logsalaryprocessed_dtl log on dtl.Emp_No = log.Emp_No and log.SalaryMonth = dtl.SalaryMonth and dtl.SalaryYear = log.SalaryYear 
                and dtl.glcode = log.glcode and log.Description = dtl.Description
                set diff.Amount =diff.Amount+dtl.Amount-log.Amount, diff.Allow_Code = dtl.Allow_Code, diff.Description = dtl.Description, diff.Deduction_Type=dtl.Deduction_Type 
                where diff.SalaryMonth=@month1  and diff.SalaryYear=@year1  and diff.emp_no=@emp_no;";
            int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, query, _params.ToArray());
            noOfRowsInserted += DAL.ExecuteNonQuery(con, CommandType.Text, queryDtl, _params.ToArray());
            result = noOfRowsInserted;

        }
        catch (Exception ex)
        {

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

        // con.Close();
        return result;
    }

    private int DeleteDifference(MySqlConnection con, string Emp_code)
    {
        int result = 0;
        try
        {
            string query = @"delete from Diff_hr_salaryprocessed_dtl where emp_no=@emp_no  AND SalaryYear=@year AND SalaryMonth=@month";
            result += DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));

            query = @"delete from Diff_hr_salaryprocessed_hdr where emp_no=@emp_no  AND SalaryYear=@year AND SalaryMonth=@month";
            result += DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@emp_no", Emp_code));

        }
        catch (Exception ex)
        {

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

        // con.Close();
        return result;
    }

    private bool IsApprovalExist(MySqlConnection con)
    {
        string GLCatlog = ConfigurationManager.AppSettings["GLCatlog"].ToString();
        DataTable isExist = null;
        bool isapproved = false;
        string query = @"select * from " + GLCatlog + "finance_approval where subModuleId=26  and user_id =" + user_id;
        isExist = DAL.ExecuteDataTable(con, CommandType.Text, query);
        if (isExist.Rows.Count > 0)
            isapproved = true;
        else
            isapproved = false;

        return isapproved;
    }



    //---///


    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();


    }
    protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
        //        if (ddlDepartment.SelectedValue == "0")
        //        {
        //            rowEmp.Visible = false;
        //        }
        //        else
        //        {
        //            chkHeaderAll.Checked = false;
        //            cblemps.Items.Clear();

        //            string _query = $@"select empDetail.EMP_NO,concat(empDetail.NAME,'-',empDetail.EMP_NO) from hr_employeepersonaldetail empDetail
        //                             inner join hr_employeedepartmentdetails empDept on empDept.Emp_No = empDetail.emp_no
        //INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = empDept.DeptCode
        //                             where  sd.`ParentID`  = { ddlDepartment.SelectedValue  } and empDetail.left_date is null and empDept.ToDate is null AND empDetail.`IsExecutive` = 0
        //AND empDetail.`P_CITY_CODE` = '{dropDownCity.SelectedValue}'
        //                             order by empDetail.EMP_NO";
        //            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, _query);
        //            if (dt != null && dt.Rows.Count > 0)
        //            {
        //                foreach (DataRow dr in dt.Rows)
        //                {
        //                    cblemps.Items.Add(new ListItem(dr[1].ToString(), dr[0].ToString()));

        //                }
        //                cblemps.DataBind();
        //                rowEmp.Visible = true;
        //            }
        //            else
        //            {
        //                rowEmp.Visible = false;
        //            }
        //}


    }
    protected void ddlSubDepartments_SelectedIndexChanged(object sender, EventArgs e)
    {
        string _query = string.Empty;
        //        if (ddlSubDepartments.SelectedValue == "0")
        //        {
        //            _query = $@"select empDetail.EMP_NO,concat(empDetail.NAME,'-',empDetail.EMP_NO) from hr_employeepersonaldetail empDetail
        //                             inner join hr_employeedepartmentdetails empDept on empDept.Emp_No = empDetail.emp_no
        //INNER JOIN `hr_subdepartment` sd ON sd.`SDID` = empDept.DeptCode
        //                             where  sd.`SDID`  = { ddlSubDepartments.SelectedValue  } and empDetail.left_date is null and empDept.ToDate is null AND empDetail.`IsExecutive` = ";
        //_query += StateHelper.user_role == "023" ? "1" : "0";
        //_query += $" AND empDetail.`P_CITY_CODE` = '{dropDownCity.SelectedValue}'  order by empDetail.EMP_NO ;";




        //        }
        //        else
        //        {
        _query = $@"select empDetail.EMP_NO,concat(empDetail.NAME,'-',empDetail.EMP_NO) from hr_employeepersonaldetail empDetail
                             inner join hr_employeedepartmentdetails empDept on empDept.Emp_No = empDetail.emp_no
                             where  empDept.DeptCode = { ddlSubDepartments.SelectedValue  } and empDetail.left_date is null and empDept.ToDate is null  AND empDetail.`IsExecutive` = ";
        _query += StateHelper.user_role == "023" ? "1" : "0";
        _query += $" AND empDetail.`P_CITY_CODE` = '{dropDownCity.SelectedValue}' order by empDetail.EMP_NO";

        //  }
        chkHeaderAll.Checked = false;
        cblemps.Items.Clear();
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


    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                //ddlBU.DataTextField = "Name";
                //ddlBU.DataValueField = "BUID";
                //ddlBU.DataSource = bussinessUnit;
                //ddlBU.DataBind();
            }
        }
    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            //var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true);


            //ddlDepartment.DataTextField = "PDName";
            //ddlDepartment.DataValueField = "PDID";
            //ddlDepartment.DataSource = ParentDeptList;
            //ddlDepartment.DataBind();


        }
    }
    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            //var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddlDepartment.SelectedValue.Trim()), true);
            //SubDeptList.Rows[0]["FullName"] = "All";

            //ddlSubDepartments.DataTextField = "FullName";
            //ddlSubDepartments.DataValueField = "SDID";
            //ddlSubDepartments.DataSource = SubDeptList;
            //ddlSubDepartments.DataBind();


        }
    }

    private void GetData()
    {
        LCS.BindYearDropDown(ddlYear);
        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
        BindBussinessUnitCombo();
        getZone();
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


    protected void getZone()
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

    protected void getCity()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
                        INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where `RZoneCode`  =  {0} AND ul.`userid` = '{1}' ;", ddlZone.SelectedValue, StateHelper.userid));
            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            dropDownCity.DataTextField = "FullName";
            dropDownCity.DataValueField = "Code";
            dropDownCity.DataSource = dt;
            dropDownCity.DataBind();
        }
    }

    protected void dropDownCity_SelectedIndexChanged1(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(dropDownCity.SelectedValue) || dropDownCity.SelectedValue == "0")
        {
            //rowDept.Visible = false;
            //rowcommission.Visible = false;
        }
        else
        {
            int isExecutive = StateHelper.user_role == "023" ? 1 : 0;
            chkHeaderAll.Checked = false;
            //  cbldepartments.Items.Clear();
            DataTable dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, $@"SELECT  sd.`SDID`, sd.`FullName` AS  FullName ,COUNT(dd.`Emp_No`)
FROM hr_subdepartment sd
INNER JOIN `hr_employeedepartmentdetails` dd ON dd.`DeptCode` = sd.`SDID`  AND dd.`ToDate` IS NULL
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = dd.`Emp_No`
WHERE p.`LEFT_DATE` IS NULL AND p.`IsExecutive`={isExecutive} AND  p.`P_CITY_CODE` = '" + dropDownCity.SelectedValue + "' GROUP BY sd.`SDID` ORDER BY sd.`FullName` ASC ;");

            DataRow row = dt.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            dt.Rows.InsertAt(row, 0);
            //  SubDeptList.Rows[0]["FullName"] = "All";

            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = dt;
            ddlSubDepartments.DataBind();


        }
    }

    protected void ddlZone_SelectedIndexChanged(object sender, EventArgs e)
    {
        getCity();
    }

    public decimal CurrentBasicSalary(int empno)
    {
        // Validate the employee number length
        string empnoFormatted = empno.ToString("00000000000000");
        if (empnoFormatted.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal basicSalary = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
            SELECT BasicSalary 
            FROM hr_employeepersonaldetail 
            WHERE emp_no = @EmpNo";

            // Define the parameter and its value
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empnoFormatted }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null && result != DBNull.Value)
            {
                basicSalary = Convert.ToDecimal(result);
            }
        }

        return basicSalary;
    }
    //public decimal CurrentBasicSalary(int empno)
    //{
    //    GLService service = new GLService();
    //    var serviceResult = service.EmployeeBasicAndNetSalary(empno.ToString("00000000000000"), Convert.ToInt32(empno).ToString("00000000000000"), DateTime.Now.ToString());

    //    if (serviceResult != "0")
    //    {
    //        var splitedValue = serviceResult.Split('~');
    //        decimal NewbSal = Convert.ToDecimal(splitedValue[0]);
    //        return NewbSal;
    //    }

    //    // Return 0 if serviceResult is "0" or if any issues occur
    //    return 0m;
    //}

    public decimal SalaryAdjustmentExtraFixed(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal station = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with a parameter placeholder
            string query = @"
            SELECT SalaryAdjustmentExtraFixed 
            FROM hr_employeepersonaldetail 
            WHERE emp_no = @EmpNo";

            // Define the parameter and its value
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null && result != DBNull.Value)
            {
                station = Convert.ToDecimal(result);
            }
        }

        return station;
    }

    //public decimal SalaryAdjustmentExtraFixed(string empno)
    //{
    //    // Validate the employee number length
    //    if (empno.Length != 14)
    //        throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

    //    decimal station = 0m;

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        // Define the query with a parameter placeholder
    //        string query = @"
    //        SELECT COALESCE(SUM(a.Amount), 0) 
    //        FROM hr_employee_extras_fixed a
    //        WHERE a.Emp_no = @EmpNo
    //          AND a.Extra_TypeID = 33 
    //          AND a.ToDate IS NULL";

    //        // Define the parameter and its value
    //        var parameters = new[]
    //        {
    //        new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
    //    };

    //        // Execute the query and convert the result to decimal
    //        var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
    //        if (result != null)
    //        {
    //            station = Convert.ToDecimal(result);
    //        }
    //    }

    //    return station;
    //}
    public decimal TotalFixedGross(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal totalFixedGross = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
            SELECT TotalFixedGross 
            FROM hr_employeepersonaldetail 
            WHERE emp_no = @EmpNo";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null && result != DBNull.Value)
            {
                totalFixedGross = Convert.ToDecimal(result);
            }

            return totalFixedGross;
        }
    }
    //public decimal TotalFixedGross(string empno)
    //{
    //    // Validate the employee number length
    //    if (empno.Length != 14)
    //        throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

    //    decimal totalFixedGross = 0m;

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        // Define the query with parameter placeholders
    //        string query = @"
    //        SELECT 
    //            (
    //                COALESCE(
    //                    (SELECT SUM(a.Amount) 
    //                     FROM hr_employee_extras_fixed a 
    //                     WHERE a.Emp_no = hr.Emp_No AND a.Extra_TypeID = 33 AND a.ToDate IS NULL
    //                    ), 0
    //                ) 
    //                + 
    //                COALESCE(
    //                    (SELECT FixGrossSalary(hr.Emp_No)
    //                    ), 0
    //                )
    //            ) AS TotalAmount
    //        FROM 
    //            hr_employeepersonaldetail hr
    //        WHERE 
    //            hr.Emp_No = @EmpNo;";

    //        // Define parameters
    //        var parameters = new[]
    //        {
    //        new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
    //    };

    //        // Execute the query and convert the result to decimal
    //        var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
    //        if (result != null)
    //        {
    //            totalFixedGross = Convert.ToDecimal(result);
    //        }

    //        return totalFixedGross;
    //    }
    //}
    public decimal NewBasicSalary(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        // Call the methods to get the current basic salary and the salary adjustments
        decimal basicSalary = CurrentBasicSalary(Convert.ToInt32(empno));
        decimal adjustment = SalaryAdjustmentExtraFixed(empno);

        decimal totalSalary;
        decimal totalFixedGross = TotalFixedGross(empno);

        // Calculate total salary based on total fixed gross
        if (totalFixedGross >= 40000)
        {
            //totalSalary = basicSalary + (adjustment * 65 / 100);
            totalSalary = totalFixedGross * 65 / 100;
        }
        else
        {
            //totalSalary = basicSalary + (adjustment * 80 / 100);
            totalSalary = basicSalary;
        }

        // Return the combined total
        return totalSalary;
    }
    public decimal OtherFixedExtras(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal otherExtraFixed = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
            SELECT OtherExtraFixed 
            FROM hr_employeepersonaldetail 
            WHERE emp_no = @EmpNo";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null && result != DBNull.Value)
            {
                otherExtraFixed = Convert.ToDecimal(result);
            }

            return otherExtraFixed;
        }
    }

    //public decimal OtherFixedExtras(string empno)
    //{
    //    // Validate the employee number length
    //    if (empno.Length != 14)
    //        throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

    //    decimal OtherExtraFixed = 0m;

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        // Define the query with parameter placeholders
    //        string query = @"Select GetOtherFixedExtras(@EmpNo)";


    //        // Define parameters
    //        var parameters = new[]
    //        {
    //        new MySqlParameter("@EmpNo", MySqlDbType.VarChar) { Value = empno }
    //    };

    //        // Execute the query and convert the result to decimal
    //        var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
    //        if (result != null)
    //        {
    //            OtherExtraFixed = Convert.ToDecimal(result);
    //        }

    //        return OtherExtraFixed;
    //    }
    //}


    public decimal FixGrossSalary(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal FixedGross = 0m;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
            SELECT FixGrossSalary 
            FROM hr_employeepersonaldetail 
            WHERE emp_no = @EmployeeNo";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@EmployeeNo", MySqlDbType.VarChar) { Value = empno }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null && result != DBNull.Value)
            {
                FixedGross = Convert.ToDecimal(result);
            }

            return FixedGross;
        }
    }

    //public decimal FixGrossSalary(string empno)
    //{
    //    // Validate the employee number length
    //    if (empno.Length != 14)
    //        throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

    //    decimal FixedGross = 0m;

    //    using (var _connection = DAL.GetConnection())
    //    {
    //        // Define the query with parameter placeholders
    //        string query = @"
    //    SELECT GetCurrentSalary(@EmployeeNo, NOW()) 
    //    + IFNULL(
    //        (SELECT SUM(Fix_Amount) 
    //         FROM hr_allow_ded_details ad
    //         INNER JOIN hr_employeead_details ead 
    //         ON ead.AD_Code = ad.Code
    //         WHERE ead.Emp_no = @EmployeeNo 
    //           AND ead.EffectiveTo IS NULL  
    //           AND ad.Type = 'A'  
    //           AND ead.AD_Code NOT IN ('000061','007234','008083','008143','009177','009178','009421','011934','013147','013148','013149','013150','013151')
    //        ), 0.00) 
    //    + IFNULL(
    //        (SELECT Amount 
    //         FROM hr_employee_parttime 
    //         WHERE Emp_no = @EmployeeNo 
    //           AND TODate IS NULL 
    //         LIMIT 1
    //        ), 0.00) 
    //    AS FGrossSalary";

    //        // Define parameters
    //        var parameters = new[]
    //        {
    //        new MySqlParameter("@EmployeeNo", MySqlDbType.VarChar) { Value = empno }
    //    };

    //        // Execute the query and convert the result to decimal
    //        var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
    //        if (result != null)
    //        {
    //            FixedGross = Convert.ToDecimal(result);
    //        }

    //        return FixedGross;
    //    }
    //}

    public decimal Ded(string empno)
    {
        // Validate the employee number length
        if (empno.Length != 14)
            throw new ArgumentException("The employee number must be exactly 14 characters long.", nameof(empno));

        decimal Ded = 0m;

        // Calculate salarydate based on dropdown values
        DateTime salarydate = new DateTime(
            int.Parse(ddlYear.SelectedValue),                      // Year from dropdown
            int.Parse(ddlMonth.SelectedValue),                     // Month from dropdown
            DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue))  // Last day of the month
        );

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string qry = @"SELECT  b.Fix_Amount 
                       FROM hr_employeead_details a 
                       INNER JOIN hr_allow_ded_details b ON a.ad_code = b.code 
                       WHERE emp_no = @emp_no AND TYPE='D' AND DATE(a.EffectiveFrom) <= @salarydate AND a.EffectiveTo IS NULL 
                       ORDER BY b.code;";

            // Create the parameter list
            List<MySqlParameter> _params = new List<MySqlParameter>()
        {
            new MySqlParameter("@emp_no", MySqlDbType.VarChar) { Value = empno },
            new MySqlParameter("@salarydate", MySqlDbType.Date) { Value = salarydate }
        };

            // Execute the query and convert the result to decimal
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, qry, _params.ToArray());

            if (result != null && result != DBNull.Value)
            {
                Ded = Convert.ToDecimal(result);
            }

            return Ded;
        }
    }




}
//public class TaxSlabList
//{
//    public int sno { get; set; }
//    public decimal LimitFrom { get; set; }
//    public decimal LimitTo { get; set; }
//    public decimal Pct_Amount { get; set; }
//    public decimal Fix_Amount { get; set; }
//}

public class SalaryProcessHeaderEmpWise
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
    public decimal Extra_Amount_Taxable { get; set; }
    public decimal Fuel_pday { get; set; }
    public int Fuel_days { get; set; }
    public decimal Fuel_Amount { get; set; }
    public decimal Fuel_Card_Usage { get; set; }
    public decimal FuelCard_Qty_Usage { get; set; }
    public decimal CommAmount { get; set; }
    public decimal CODKPIBonus { get; set; }
    public decimal CODKPIDeduction { get; set; }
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


    public decimal SalaryAdjustmentExtraFixed { get; set; }
    public decimal TotalFixedGross { get; set; }
    public decimal NewBasic { get; set; }
    public decimal FixGross { get; set; }



}

public class SalaryProcessDetailEmpWise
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
public class PenaltyFineListEmpWise
{
    public string FineDate { get; set; }
    public string city_id { get; set; }
    public string Emp_No { get; set; }
    public decimal Amount { get; set; }

}