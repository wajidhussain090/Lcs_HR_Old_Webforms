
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
    decimal FuelAvrgPric1 = 0;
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
    int Cod_Bonus = 0;
    int Cod_Deduction = 0;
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
    decimal totalfuelamount = 0;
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
                        var excludedEmpNos = new List<string>
                    {
                       "00000000013203", "00000000013548", "00000000032787","00000000032864","00000000013203","00000000013548",
    "00000000032837", "00000000032838", "00000000032857",
    "00000000032861", "00000000032864", "00000000032865"
                    };

                        // Filter tax details to exclude employees in the excludedEmpNos list
                        var taxDetails = _dataTable.AsEnumerable()
                            .Where(dr => !excludedEmpNos.Contains(dr.Field<string>("Emp_No"))) // Exclude employees here
                            .Select(dr => new
                            {
                                Emp_No = dr.Field<string>("Emp_No"),
                                SalaryYear = dr.Field<int>("SalaryYear"),
                                SalaryMonth = dr.Field<int>("SalaryMonth"),
                                Payment_Mode = dr.Field<string>("Payment_Mode")
                            })
                            .Distinct()
                            .ToList();

                        if (taxDetails.Any())
                        {
                            if (taxDetails.Any(td => td.Payment_Mode != "Cash"))
                            {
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

                                // Insert data into TempTax table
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

                                var updateTaxCalculationQuery = @"
                            UPDATE TempTax
                            SET AnnualTax = CASE
                                WHEN Annualsalary <= 600000 THEN 0
                                WHEN Annualsalary <= 1200000 THEN (0.01 * (Annualsalary - 600000))
                                WHEN Annualsalary <= 2200000 THEN (6000 + 0.11 * (Annualsalary - 1200000))
                                WHEN Annualsalary <= 3200000 THEN (116000 + 0.23 * (Annualsalary - 2200000))
                                WHEN Annualsalary <= 4100000 THEN (346000 + 0.30 * (Annualsalary - 3200000))
                                ELSE (616000 + 0.35 * (Annualsalary - 4100000))
                            END,
                            MonthlyTax = AnnualTax / 12;";
                                await con.ExecuteAsync(updateTaxCalculationQuery, transaction: trans);

                                foreach (var taxDetail in taxDetails)
                                {
                                    var updateSalaryHdrQuery = @"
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
                                // Perform all the updates for 'Cash' payment mode in a single query execution where possible
                                var updateQueriesForCashPayment = @"
    -- Set tax to 0 for cash payments
    UPDATE hr_salaryprocessed_hdr 
    SET tax = 0
    WHERE salaryyear = @SalaryYear 
      AND salarymonth = @SalaryMonth 
      AND payment_mode = 'Cash';

    -- Update total deductions
    UPDATE hr_salaryprocessed_hdr 
    SET Total_deduction = deductions + Loan + Advance + Tax + Absent_amt + Fuel_Card_Usage
    WHERE salaryyear = @SalaryYear 
      AND salarymonth = @SalaryMonth 
      AND payment_mode = 'Cash';

    -- Update net pay based on deductions
    UPDATE hr_salaryprocessed_hdr
    SET netpay = Grosspay - Total_deduction
    WHERE salaryyear = @SalaryYear
      AND salarymonth = @SalaryMonth 
      AND payment_mode = 'Cash';

    -- Set amount_cash to net pay and amount_bank to 0 for cash payments
    UPDATE hr_salaryprocessed_hdr 
    SET amount_cash = Netpay,
        amount_bank = 0
    WHERE salaryyear = @SalaryYear
      AND salarymonth = @SalaryMonth
      AND payment_mode = 'Cash';";

                                // Execute all queries in a single command
                                await con.ExecuteAsync(updateQueriesForCashPayment, new
                                {
                                    SalaryYear = 2026,
                                    SalaryMonth = 02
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




    //    private async Task<int> Tax_correct(DataSet ds, MySqlConnection con)
    //    {
    //        int result = 0;

    //        using (var trans = await con.BeginTransactionAsync())
    //        {
    //            try
    //            {
    //                foreach (DataTable _dataTable in ds.Tables)
    //                {
    //                    if (_dataTable.TableName == "hr_salaryprocessed_hdr" && _dataTable.Rows.Count > 0)
    //                    {

    //                        var taxDetails = _dataTable.AsEnumerable().Select(dr => new
    //                        {
    //                            Emp_No = dr.Field<string>("Emp_No"),
    //                            SalaryYear = dr.Field<int>("SalaryYear"),
    //                            SalaryMonth = dr.Field<int>("SalaryMonth"),
    //                            Payment_Mode = dr.Field<string>("Payment_Mode")
    //                        }).Distinct().ToList();
    //                        var excludedEmpNos = new List<string>
    //{
    //"00000000013203", "00000000013548", "00000000032787","00000000032864","00000000013203","00000000013548",
    //    "00000000032837", "00000000032838", "00000000032857",
    //    "00000000032861", "00000000032864", "00000000032865"
    //};

    //                        if (taxDetails.Any(td => !excludedEmpNos.Contains(td.Emp_No)))
    //                        {
    //                            if (taxDetails.Any(td => td.Payment_Mode != "Cash"))
    //                            {
    //                                // Create the temporary table in a single step
    //                                var createTempTableQuery = @"
    //                            DROP TEMPORARY TABLE IF EXISTS TempTax;
    //                            CREATE TEMPORARY TABLE TempTax (
    //                                emp_no VARCHAR(50),
    //                                Monthlysalary DECIMAL(10, 2),
    //                                Annualsalary DECIMAL(10, 2),
    //                                AnnualTax DECIMAL(10, 2),
    //                                MonthlyTax DECIMAL(10, 2)
    //                            );";
    //                                await con.ExecuteAsync(createTempTableQuery, transaction: trans);

    //                                // Bulk insert into the temporary table
    //                                foreach (var taxDetail in taxDetails)
    //                                {
    //                                    var insertIntoTempTableQuery = @"
    //                                INSERT INTO TempTax (emp_no, Monthlysalary, Annualsalary)
    //                                SELECT 
    //                                    hdr.emp_no, 
    //                                    hdr.FixGross - IFNULL(dtl.amount, 0) AS Monthlysalary, 
    //                                    (hdr.FixGross - IFNULL(dtl.amount, 0)) * 12 AS Annualsalary
    //                                FROM 
    //                                    hr_salaryprocessed_hdr hdr
    //                                LEFT JOIN 
    //                                    hr_salaryprocessed_dtl dtl ON hdr.emp_no = dtl.emp_no 
    //                                    AND dtl.salarymonth = @SalaryMonth 
    //                                    AND dtl.salaryyear = @SalaryYear 
    //                                    AND dtl.glcode = 167
    //                                WHERE 
    //                                    hdr.emp_no = @Emp_No 
    //                                    AND hdr.salarymonth = @SalaryMonth 
    //                                    AND hdr.salaryyear = @SalaryYear 
    //                                    AND hdr.payment_mode = @Payment_Mode";

    //                                    await con.ExecuteAsync(insertIntoTempTableQuery, new
    //                                    {
    //                                        SalaryMonth = taxDetail.SalaryMonth,
    //                                        SalaryYear = taxDetail.SalaryYear,
    //                                        Emp_No = taxDetail.Emp_No,
    //                                        Payment_Mode = taxDetail.Payment_Mode
    //                                    }, transaction: trans);
    //                                }

    //                                // Update the TempTax table with tax calculations
    //                                var updateTaxCalculationQuery = @"
    //                            UPDATE TempTax
    //                            SET AnnualTax = CASE
    //                                WHEN Annualsalary <= 600000 THEN 0
    //                                WHEN Annualsalary <= 1200000 THEN (0.05 * (Annualsalary - 600000))
    //                                WHEN Annualsalary <= 2200000 THEN (30000 + 0.15 * (Annualsalary - 1200000))
    //                                WHEN Annualsalary <= 3200000 THEN (180000 + 0.25 * (Annualsalary - 2200000))
    //                                WHEN Annualsalary <= 4100000 THEN (430000 + 0.30 * (Annualsalary - 3200000))
    //                                ELSE (700000 + 0.35 * (Annualsalary - 4100000))
    //                            END,
    //                            MonthlyTax = AnnualTax / 12;";
    //                                await con.ExecuteAsync(updateTaxCalculationQuery, transaction: trans);

    //                                // Bulk update the hr_salaryprocessed_hdr table with MonthlyTax and other fields
    //                                //foreach (var taxDetail in taxDetails)
    //                                //{
    //                                //    var updateSalaryHdrQuery = @"
    //                                //UPDATE hr_salaryprocessed_hdr hdr
    //                                //JOIN TempTax tt ON hdr.emp_no = tt.emp_no
    //                                //SET 
    //                                //    hdr.tax = tt.MonthlyTax,
    //                                //    hdr.NetPay = hdr.Grosspay - hdr.Total_deduction - tt.MonthlyTax,
    //                                //    hdr.amount_bank = hdr.fixgross - tt.MonthlyTax,
    //                                //    hdr.amount_cash = hdr.NetPay - hdr.amount_bank,
    //                                //    hdr.Total_deduction = hdr.Total_deduction + tt.MonthlyTax
    //                                //WHERE hdr.emp_no = @Emp_No
    //                                //AND hdr.salaryyear = @SalaryYear
    //                                //AND hdr.salarymonth = @SalaryMonth";

    //                                //    result = await con.ExecuteAsync(updateSalaryHdrQuery, new
    //                                //    {
    //                                //        Emp_No = taxDetail.Emp_No,
    //                                //        SalaryYear = taxDetail.SalaryYear,
    //                                //        SalaryMonth = taxDetail.SalaryMonth
    //                                //    }, transaction: trans);

    //                                foreach (var taxDetail in taxDetails)
    //                                {
    //                                    var updateSalaryHdrQuery = @"
    //                                               UPDATE hr_salaryprocessed_hdr hdr
    //        JOIN TempTax tt ON hdr.emp_no = tt.emp_no
    //        SET 
    //            hdr.Total_deduction = hdr.Total_deduction - hdr.tax ,
    //            hdr.tax = tt.MonthlyTax,
    //            hdr.NetPay = hdr.Grosspay - hdr.Total_deduction - tt.MonthlyTax,
    //            hdr.amount_bank = hdr.fixgross - tt.MonthlyTax,
    //            hdr.amount_cash = hdr.NetPay - hdr.amount_bank,
    //            hdr.Total_deduction = hdr.Total_deduction + tt.MonthlyTax,

    //            -- Adjust hdr.amount_bank if hdr.amount_cash is negative
    //            hdr.amount_bank = CASE 
    //                WHEN (hdr.NetPay - hdr.amount_bank) < 0 
    //                THEN GREATEST(hdr.amount_bank + (hdr.NetPay - hdr.amount_bank), 0) 
    //                ELSE hdr.amount_bank 
    //            END,
    //            -- Recalculate hdr.amount_cash after adjusting hdr.amount_bank
    //            hdr.amount_cash = CASE 
    //                WHEN (hdr.NetPay - hdr.amount_bank) < 0 
    //                THEN 0 
    //                ELSE GREATEST(hdr.amount_cash, 0)
    //            END,
    //            -- Ensure NetPay, amount_bank, and amount_cash are non-negative
    //            hdr.NetPay = GREATEST(hdr.NetPay, 0),
    //            hdr.amount_bank = GREATEST(hdr.amount_bank, 0),
    //            hdr.amount_cash = GREATEST(hdr.amount_cash, 0)
    //        WHERE hdr.emp_no = @Emp_No
    //        AND hdr.salaryyear = @SalaryYear
    //        AND hdr.salarymonth = @SalaryMonth;

    //                ";

    //                                    result = await con.ExecuteAsync(updateSalaryHdrQuery, new
    //                                    {
    //                                        Emp_No = taxDetail.Emp_No,
    //                                        SalaryYear = taxDetail.SalaryYear,
    //                                        SalaryMonth = taxDetail.SalaryMonth
    //                                    }, transaction: trans);

    //                                }



    //                                trans.Commit();
    //                            }

    //                            if (taxDetails.Any(td => td.Payment_Mode == "Cash"))
    //                            {
    //                                // Update tax to 0 for Cash payment mode
    //                                var updateTaxForCashQuery = @"
    //        UPDATE hr_salaryprocessed_hdr 
    //        SET tax = 0 
    //        WHERE salaryyear = @SalaryYear 
    //          AND salarymonth = @SalaryMonth 
    //          AND payment_mode = 'Cash';";
    //                                await con.ExecuteAsync(updateTaxForCashQuery, new
    //                                {
    //                                    SalaryYear = 2024,
    //                                    SalaryMonth = 8
    //                                }, transaction: trans);

    //                                // Update Total_deduction for Cash payment mode
    //                                var updateTotalDeductionForCashQuery = @"
    //        UPDATE hr_salaryprocessed_hdr 
    //        SET Total_deduction = deductions + Loan + Advance + Tax + Absent_amt + Fuel_Card_Usage
    //        WHERE salaryyear = @SalaryYear 
    //          AND salarymonth = @SalaryMonth 
    //          AND payment_mode = 'Cash';";
    //                                await con.ExecuteAsync(updateTotalDeductionForCashQuery, new
    //                                {
    //                                    SalaryYear = 2024,
    //                                    SalaryMonth = 8
    //                                }, transaction: trans);

    //                                // Update NetPay for Cash payment mode
    //                                var updateNetPayForCashQuery = @"
    //        UPDATE hr_salaryprocessed_hdr
    //        SET netpay = Grosspay - Total_deduction
    //        WHERE salaryyear = @SalaryYear
    //          AND salarymonth = @SalaryMonth 
    //          AND payment_mode = 'Cash';";
    //                                await con.ExecuteAsync(updateNetPayForCashQuery, new
    //                                {
    //                                    SalaryYear = 2024,
    //                                    SalaryMonth = 8
    //                                }, transaction: trans);

    //                                // Update amount_cash for Cash payment mode
    //                                var updateAmountCashForCashQuery = @"
    //        UPDATE hr_salaryprocessed_hdr 
    //        SET amount_cash = Netpay
    //        WHERE salaryyear = @SalaryYear
    //          AND salarymonth = @SalaryMonth
    //          AND payment_mode = 'Cash';";
    //                                await con.ExecuteAsync(updateAmountCashForCashQuery, new
    //                                {
    //                                    SalaryYear = 2024,
    //                                    SalaryMonth = 8
    //                                }, transaction: trans);

    //                                // Set amount_bank to 0 for Cash payment mode
    //                                var updateAmountBankForCashQuery = @"
    //        UPDATE hr_salaryprocessed_hdr 
    //        SET amount_bank = 0 
    //        WHERE salaryyear = @SalaryYear 
    //          AND salarymonth = @SalaryMonth 
    //          AND payment_mode = 'Cash';";
    //                                await con.ExecuteAsync(updateAmountBankForCashQuery, new
    //                                {
    //                                    SalaryYear = 2024,
    //                                    SalaryMonth = 8
    //                                }, transaction: trans);
    //                            }


    //                        }
    //                    }
    //                }
    //            }
    //            catch (MySqlException ex)
    //            {
    //                trans.Rollback();
    //                throw;
    //            }
    //            catch (Exception ex)
    //            {
    //                trans.Rollback();
    //                throw;
    //            }
    //        }
    //        return result;
    //    }


    //    private async Task<int> MasterDetailEntry(DataSet ds, MySqlConnection con)
    //    {

    //        // List<string> csvFiles = new List<string>();
    //        int result = 0;
    //        var trans = con.BeginTransactionAsync().Result;

    //        try
    //        {

    //            foreach (DataTable _dataTable in ds.Tables)
    //            {


    //                if (_dataTable.TableName == "hr_salaryprocessed_hdr" && _dataTable.Rows.Count > 0)
    //                {

    //                    List<SalaryProcessHeader> objSalaryHeader = new List<SalaryProcessHeader>();
    //                    objSalaryHeader = (from DataRow dr in _dataTable.Rows
    //                                       select new SalaryProcessHeader()
    //                                       {

    //                                           SalaryYear = Convert.ToInt32(dr["SalaryYear"]),
    //                                           SalaryMonth = Convert.ToInt32(dr["SalaryMonth"]),
    //                                           Emp_No = dr["Emp_No"].ToString(),
    //                                           Dept = dr["Dept"].ToString(),
    //                                           BasicSalary = Convert.ToDecimal(dr["BasicSalary"]),
    //                                           WorkedDays = Convert.ToInt32(dr["WorkedDays"]),
    //                                           currentsalary = Convert.ToDecimal(dr["currentsalary"]),
    //                                           AbsentDays = Convert.ToInt32(dr["AbsentDays"]),
    //                                           RAbsentDays = Convert.ToInt32(dr["RAbsentDays"]),
    //                                           Absent_amt = Convert.ToDecimal(dr["Absent_amt"]),
    //                                           OT_Amount = Convert.ToDecimal(dr["OT_Amount"]),
    //                                           PT_Amount = Convert.ToDecimal(dr["PT_Amount"]),
    //                                           extra_hours = Convert.ToDecimal(dr["extra_hours"]),
    //                                           extra_hours_amt = Convert.ToDecimal(dr["extra_hours_amt"]),
    //                                           extra_days = Convert.ToDecimal(dr["extra_days"]),
    //                                           extra_days_amt = Convert.ToDecimal(dr["extra_days_amt"]),
    //                                           extra_fuel = Convert.ToDecimal(dr["extra_fuel"]),
    //                                           extra_fuel_amt = Convert.ToDecimal(dr["extra_fuel_amt"]),
    //                                           Extra_amount = Convert.ToDecimal(dr["Extra_amount"]),
    //                                           Extra_Amount_Taxable = Convert.ToDecimal(dr["Extra_Amount_Taxable"]),
    //                                           Fuel_pday = Convert.ToDecimal(dr["Fuel_pday"]),
    //                                           Fuel_days = Convert.ToInt32(dr["Fuel_days"]),
    //                                           Fuel_Amount = Convert.ToDecimal(dr["Fuel_Amount"]),
    //                                           Fuel_Card_Usage = Convert.ToDecimal(dr["Fuel_Card_Usage"]),
    //                                           FuelCard_Qty_Usage = Convert.ToDecimal(dr["FuelCard_Qty_Usage"]),
    //                                           CommAmount = Convert.ToDecimal(dr["CommAmount"]),
    //                                           CODKPIBonus = Convert.ToDecimal(dr["CODKPIBonus"]),
    //                                           CODKPIDeduction = Convert.ToDecimal(dr["CODKPIDeduction"]),
    //                                           Allowances = Convert.ToDecimal(dr["Allowances"]),
    //                                           deductions = Convert.ToDecimal(dr["deductions"]),
    //                                           Loan = Convert.ToDecimal(dr["Loan"]),
    //                                           loan_balance = Convert.ToDecimal(dr["loan_balance"]),
    //                                           Advance = Convert.ToDecimal(dr["Advance"]),
    //                                           Tax = Convert.ToDecimal(dr["Tax"]),
    //                                           GrossPay = Convert.ToDecimal(dr["GrossPay"]),
    //                                           Total_Deduction = Convert.ToDecimal(dr["Total_Deduction"]),
    //                                           NetPay = Convert.ToDecimal(dr["NetPay"]),
    //                                           CashPayment = Convert.ToDecimal(dr["CashPayment"]),
    //                                           amount_bank = Convert.ToDecimal(dr["amount_bank"]),
    //                                           amount_cash = Convert.ToDecimal(dr["amount_cash"]),
    //                                           Payment_Mode = dr["Payment_Mode"].ToString(),
    //                                           Comments = dr["Comments"].ToString(),
    //                                           createdStation = Convert.ToInt32(dr["createdStation"]),
    //                                           CreatedLocation = Convert.ToInt32(dr["CreatedLocation"]),
    //                                           Type = dr["Type"].ToString(),
    //                                           SalaryAdjustmentExtraFixed = SalaryAdjustmentExtraFixed(dr["Emp_No"].ToString()),
    //                                           TotalFixedGross = TotalFixedGross(dr["Emp_No"].ToString()),
    //                                           NewBasic = NewBasicSalary(dr["Emp_No"].ToString()),
    //                                           FixGross = FixGrossSalary(dr["Emp_No"].ToString())


    //                                       }).ToList();


    //                    string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    //                    string logFilePath = Path.Combine(desktopPath, "duplicate_entries_log.txt");

    //                    // Check if the log file exists, if not, create it
    //                    if (!File.Exists(logFilePath))
    //                    {
    //                        File.Create(logFilePath).Dispose();
    //                    }

    //                    // Modify the query to check for duplicates and log them
    //                    string query = @"
    //    INSERT INTO `lcs_hr`.`hr_salaryprocessed_hdr` (SalaryYear, SalaryMonth, Emp_No, Dept, SalaryProcessedDate, BasicSalary, WorkedDays, 
    //    currentsalary, AbsentDays, RAbsentDays, Absent_amt, OT_Amount, PT_Amount, extra_hours, extra_hours_amt, extra_days, 
    //    extra_days_amt, extra_fuel, extra_fuel_amt, Extra_amount,Extra_Amount_Taxable, Fuel_pday, Fuel_days, Fuel_Amount,Fuel_Card_Usage,FuelCard_Qty_Usage, CommAmount
    //    ,CODKPIBonus,CODKPIDeduction, Allowances, deductions, Loan, loan_balance, Advance, Tax, GrossPay, Total_Deduction, NetPay, CashPayment, amount_bank, amount_cash, 
    //    Payment_Mode, Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date,  createdStation, CreatedLocation,Type,SalaryAdExtraFixed,TotalFixGross,NewBasic,FixGross)
    //    SELECT 
    //        @year, @month, @emp_No, @dept, @salaryPDate, @basicSalary, @workedDays, 
    //        @Currentsalary, @absentDays, @rAbsentDays, @absent_amt, @oT_Amount, @pT_Amount, @extra_hours, @extra_hours_amt, @extra_days, 
    //        @extra_days_amt, @extra_fuel, @extra_fuel_amt, @extra_amount, @extra_Amount_Taxable, @fuel_pday, @fuel_days, @fuel_Amount, @fuelCardUsage, @fuelCard_QtyUsage, @commAmount
    //        ,@codBonus, @codDeduct, @allowances, @deductions, @loan, @loan_balance, @advance, @tax, 
    //        @grossPay, @total_Deduction, @netPay, @cashPayment, @amount_bank, @amount_cash, @Payment_Mode, @comments, 
    //        @createdBy, @createdDate, @updatedBy, @updatedDate, @createdStation, @createdLocation, @type,@SalaryAdExtraFixed,@TotalFixGross,@NewBasic,@FixGross
    //    FROM dual
    //    WHERE NOT EXISTS (
    //        SELECT 1
    //        FROM `lcs_hr`.`hr_salaryprocessed_hdr`
    //        WHERE SalaryYear = @year
    //            AND SalaryMonth = @month
    //            AND Emp_No = @emp_No
    //    )";

    //                    // Execute the query
    //                    result = await con.ExecuteAsync(query, objSalaryHeader.Select(x => new
    //                    {
    //                        @year = x.SalaryYear,
    //                        @month = x.SalaryMonth,
    //                        @emp_No = x.Emp_No,
    //                        @dept = x.Dept,
    //                        @salaryPDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                        @basicSalary = x.BasicSalary,
    //                        @workedDays = x.WorkedDays,
    //                        @Currentsalary = x.currentsalary,
    //                        @absentDays = x.AbsentDays,
    //                        @rAbsentDays = x.RAbsentDays,
    //                        @absent_amt = x.Absent_amt,
    //                        @oT_Amount = x.OT_Amount,
    //                        @pT_Amount = x.PT_Amount,
    //                        @extra_hours = x.extra_hours,
    //                        @extra_hours_amt = x.extra_hours_amt,
    //                        @extra_days = x.extra_days,
    //                        @extra_days_amt = x.extra_days_amt,
    //                        @extra_fuel = x.extra_fuel,
    //                        @extra_fuel_amt = x.extra_fuel_amt,
    //                        @extra_amount = x.Extra_amount,
    //                        @extra_Amount_Taxable = x.Extra_Amount_Taxable,
    //                        @fuel_pday = x.Fuel_pday,
    //                        @fuel_days = x.Fuel_days,
    //                        @fuel_Amount = x.Fuel_Amount,
    //                        @fuelCardUsage = x.Fuel_Card_Usage,
    //                        @fuelCard_QtyUsage = x.FuelCard_Qty_Usage,
    //                        @commAmount = x.CommAmount,
    //                        @codBonus = x.CODKPIBonus,
    //                        @codDeduct = x.CODKPIDeduction,
    //                        @allowances = x.Allowances,
    //                        @deductions = x.deductions,
    //                        @loan = x.Loan,
    //                        @loan_balance = x.loan_balance,
    //                        @advance = x.Advance,
    //                        @tax = x.Tax,
    //                        @grossPay = x.GrossPay,
    //                        @total_Deduction = x.Total_Deduction,
    //                        @netPay = x.NetPay,
    //                        @cashPayment = x.CashPayment,
    //                        @amount_bank = x.amount_bank,
    //                        @amount_cash = x.amount_cash,
    //                        @Payment_Mode = x.Payment_Mode,
    //                        @comments = x.Comments,
    //                        @createdBy = StateHelper.userid,
    //                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                        @updatedBy = StateHelper.userid,
    //                        @updatedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
    //                        @createdStation = x.createdStation,
    //                        @createdLocation = x.CreatedLocation,
    //                        @type = x.Type,
    //                        @SalaryAdExtraFixed = x.SalaryAdjustmentExtraFixed,
    //                        @TotalFixGross = x.TotalFixedGross,
    //                        NewBasic = x.NewBasic,
    //                        @FixGross = x.FixGross

    //                    }), transaction: trans, commandTimeout: int.MaxValue);

    //                    // Check if there were any duplicates and log them
    //                    var duplicates = objSalaryHeader.GroupBy(x => new { x.SalaryYear, x.SalaryMonth, x.Emp_No })
    //                                                    .Where(g => g.Count() > 1)
    //                                                    .Select(g => g.Key);
    //                    if (duplicates.Any())
    //                    {
    //                        // Write duplicates to the log file
    //                        using (StreamWriter writer = File.AppendText(logFilePath))
    //                        {
    //                            writer.WriteLine("Duplicate entries:");
    //                            foreach (var dup in duplicates)
    //                            {
    //                                writer.WriteLine($"SalaryYear: {dup.SalaryYear}, SalaryMonth: {dup.SalaryMonth}, Emp_No: {dup.Emp_No}");
    //                            }
    //                            writer.WriteLine();
    //                        }
    //                    }



    //                }

    //                if (_dataTable.TableName == "hr_salaryprocessed_dtl" && _dataTable.Rows.Count > 0)
    //                {
    //                    List<SalaryProcessDetail> objSalaryDetail = new List<SalaryProcessDetail>();
    //                    objSalaryDetail = (from DataRow dr in _dataTable.Rows
    //                                       select new SalaryProcessDetail()
    //                                       {

    //                                           SalaryYear = Convert.ToInt32(dr["SalaryYear"]),
    //                                           SalaryMonth = Convert.ToInt32(dr["SalaryMonth"]),
    //                                           Emp_No = dr["Emp_No"].ToString(),
    //                                           Description = dr["Description"].ToString(),
    //                                           Amount = Convert.ToDecimal(dr["Amount"]),
    //                                           Deduction_Type = dr["Deduction_Type"].ToString(),
    //                                           type = dr["type"].ToString(),
    //                                           Allow_Code = dr["Allow_Code"].ToString(),
    //                                           glcode = dr["glcode"].ToString(),

    //                                       }).ToList();
    //                    // var trans = await con.BeginTransactionAsync();


    //                    string query1 = string.Empty;


    //                    query1 = string.Format(@"
    //  REPLACE INTO `lcs_hr`.`hr_salaryprocessed_dtl` (SalaryYear, SalaryMonth, emp_no, Description, Amount, Deduction_Type, type, Allow_Code, glcode)
    //   VALUES(@year, @month,@emp_No,@desc,@amt,@dType,@type,@allownceCode,@glcode)"
    //        );
    //                    await con.ExecuteAsync(query1, objSalaryDetail.Select(x => new
    //                    {
    //                        @year = x.SalaryYear,
    //                        @month = x.SalaryMonth,
    //                        @emp_No = x.Emp_No,
    //                        @desc = x.Description,
    //                        @amt = x.Amount,
    //                        @dType = x.Deduction_Type,
    //                        @type = x.type,
    //                        @allownceCode = x.Allow_Code,
    //                        @glcode = x.glcode,

    //                    }), transaction: trans, commandTimeout: int.MaxValue);


    //                }

    //                if (_dataTable.TableName == "hr_penalty_fine" && _dataTable.Rows.Count > 0)
    //                {
    //                    List<PenaltyFineList> objFineForwardDetail = new List<PenaltyFineList>();
    //                    objFineForwardDetail = (from DataRow dr in _dataTable.Rows
    //                                            select new PenaltyFineList()
    //                                            {

    //                                                FineDate = Convert.ToDateTime(dr["FineDate"]).ToString("yyyy-MM-dd"),
    //                                                Emp_No = dr["Code"].ToString(),
    //                                                city_id = dr["city_id"].ToString(),
    //                                                Amount = Convert.ToDecimal(dr["amount"]),


    //                                            }).ToList();
    //                    // var trans = await con.BeginTransactionAsync();


    //                    string query1 = string.Empty;

    //                    query1 = string.Format(@"DELETE FROM `hr_penalty_fine`  WHERE CODE =  @emp_No AND Remarks = 'Carry Forward'  AND DATE(`FineDate`) = @fineDate; 
    //SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(ID)+ 1),6) AS Code FROM `hr_penalty_fine`);
    //INSERT INTO hr_penalty_fine VALUES (@CID, @emp_No,@city,'E', 1,@fineDate ,'Carry Forward', @createdBy,@createdDate,NUll,NUll,@amt);");
    //                    await con.ExecuteAsync(query1, objFineForwardDetail.Select(x => new
    //                    {

    //                        @emp_No = x.Emp_No,
    //                        @city = x.city_id,
    //                        @amt = x.Amount,
    //                        @fineDate = x.FineDate,
    //                        @createdBy = StateHelper.userid,
    //                        @createdDate = DateTime.Now.ToString("yyyy-MM-dd hh:mm:s"),


    //                    }), transaction: trans, commandTimeout: int.MaxValue);


    //                }
    //            }

    //            trans.Commit();
    //            //con.CloseAsync().Wait();
    //        }
    //        catch (MySqlException ex)
    //        {
    //            trans.Rollback();
    //            con.CloseAsync().Wait();
    //            throw ex;
    //        }
    //        catch (Exception ex)
    //        {
    //            trans.Rollback();
    //            con.CloseAsync().Wait();
    //            throw ex;
    //        }

    //        return result;

    //    }

    private async Task<int> MasterDetailEntry(DataSet ds, MySqlConnection con)
    {
        int result = 0;
        using (var trans = await con.BeginTransactionAsync())
        {
            try
            {
                foreach (DataTable _dataTable in ds.Tables)
                {
                    // Process hr_salaryprocessed_hdr
                    if (_dataTable.TableName == "hr_salaryprocessed_hdr" && _dataTable.Rows.Count > 0)
                    {
                        var objSalaryHeader = _dataTable.AsEnumerable().Select(dr => new SalaryProcessHeader
                        {
                            SalaryYear = dr.Field<int>("SalaryYear"),
                            SalaryMonth = dr.Field<int>("SalaryMonth"),
                            Emp_No = dr.Field<string>("Emp_No"),
                            Dept = dr.Field<string>("Dept"),
                            BasicSalary = dr.Field<decimal>("BasicSalary"),
                            WorkedDays = dr.Field<int>("WorkedDays"),
                            currentsalary = dr.Field<decimal>("currentsalary"),
                            AbsentDays = dr.Field<int>("AbsentDays"),
                            RAbsentDays = dr.Field<int>("RAbsentDays"),
                            Absent_amt = dr.Field<decimal>("Absent_amt"),
                            OT_Amount = dr.Field<decimal>("OT_Amount"),
                            PT_Amount = dr.Field<decimal>("PT_Amount"),
                            extra_hours = dr.Field<decimal>("extra_hours"),
                            extra_hours_amt = dr.Field<decimal>("extra_hours_amt"),
                            extra_days = dr.Field<decimal>("extra_days"),
                            extra_days_amt = dr.Field<decimal>("extra_days_amt"),
                            extra_fuel = dr.Field<decimal>("extra_fuel"),
                            extra_fuel_amt = dr.Field<decimal>("extra_fuel_amt"),
                            Extra_amount = dr.Field<decimal>("Extra_amount"),
                            Extra_Amount_Taxable = dr.Field<decimal>("Extra_Amount_Taxable"),
                            Fuel_pday = dr.Field<decimal>("Fuel_pday"),
                            Fuel_days = dr.Field<int>("Fuel_days"),
                            Fuel_Amount = dr.Field<decimal>("Fuel_Amount"),
                            Fuel_Card_Usage = dr.Field<decimal>("Fuel_Card_Usage"),
                            FuelCard_Qty_Usage = dr.Field<decimal>("FuelCard_Qty_Usage"),
                            CommAmount = dr.Field<decimal>("CommAmount"),
                            CODKPIBonus = dr.Field<decimal>("CODKPIBonus"),
                            CODKPIDeduction = dr.Field<decimal>("CODKPIDeduction"),
                            Allowances = dr.Field<decimal>("Allowances"),
                            deductions = dr.Field<decimal>("deductions"),
                            Loan = dr.Field<decimal>("Loan"),
                            loan_balance = dr.Field<decimal>("loan_balance"),
                            Advance = dr.Field<decimal>("Advance"),
                            Tax = dr.Field<decimal>("Tax"),
                            GrossPay = dr.Field<decimal>("GrossPay"),
                            Total_Deduction = dr.Field<decimal>("Total_Deduction"),
                            NetPay = dr.Field<decimal>("NetPay"),
                            CashPayment = dr.Field<decimal>("CashPayment"),
                            amount_bank = dr.Field<decimal>("amount_bank"),
                            amount_cash = dr.Field<decimal>("amount_cash"),
                            Payment_Mode = dr.Field<string>("Payment_Mode"),
                            Comments = dr.Field<string>("Comments"),
                            createdStation = dr.Field<int>("createdStation"),
                            CreatedLocation = dr.Field<int>("CreatedLocation"),
                            Type = dr.Field<string>("Type"),
                            SalaryAdjustmentExtraFixed = SalaryAdjustmentExtraFixed(dr.Field<string>("Emp_No")),
                            TotalFixedGross = TotalFixedGross(dr.Field<string>("Emp_No")),
                            NewBasic = NewBasicSalary(dr.Field<string>("Emp_No")),
                            FixGross = FixGrossSalary(dr.Field<string>("Emp_No"))
                        }).ToList();

                        string insertHeaderQuery = @"
                    INSERT INTO `lcs_hr`.`hr_salaryprocessed_hdr` (SalaryYear, SalaryMonth, Emp_No, Dept, SalaryProcessedDate, BasicSalary, WorkedDays, 
                    currentsalary, AbsentDays, RAbsentDays, Absent_amt, OT_Amount, PT_Amount, extra_hours, extra_hours_amt, extra_days, 
                    extra_days_amt, extra_fuel, extra_fuel_amt, Extra_amount, Extra_Amount_Taxable, Fuel_pday, Fuel_days, Fuel_Amount, Fuel_Card_Usage, FuelCard_Qty_Usage, CommAmount,
                    CODKPIBonus, CODKPIDeduction, Allowances, deductions, Loan, loan_balance, Advance, Tax, GrossPay, Total_Deduction, NetPay, CashPayment, amount_bank, amount_cash, 
                    Payment_Mode, Comments, CreatedBy, Created_Date, UpdatedBy, Updated_Date, createdStation, CreatedLocation, Type, SalaryAdExtraFixed, TotalFixGross, NewBasic, FixGross)
                    SELECT 
                        @year, @month, @emp_No, @dept, NOW(), @basicSalary, @workedDays, 
                        @Currentsalary, @absentDays, @rAbsentDays, @absent_amt, @oT_Amount, @pT_Amount, @extra_hours, @extra_hours_amt, @extra_days, 
                        @extra_days_amt, @extra_fuel, @extra_fuel_amt, @extra_amount, @extra_Amount_Taxable, @fuel_pday, @fuel_days, @fuel_Amount, @fuelCardUsage, @fuelCard_QtyUsage, @commAmount,
                        @codBonus, @codDeduct, @allowances, @deductions, @loan, @loan_balance, @advance, @tax, 
                        @grossPay, @total_Deduction, @netPay, @cashPayment, @amount_bank, @amount_cash, 
                        @Payment_Mode, @comments, @createdBy, NOW(), @updatedBy, NOW(), @createdStation, @createdLocation, @type, @SalaryAdExtraFixed, @TotalFixGross, @NewBasic, @FixGross
                    FROM dual
                    WHERE NOT EXISTS (
                        SELECT 1
                        FROM `lcs_hr`.`hr_salaryprocessed_hdr`
                        WHERE SalaryYear = @year
                        AND SalaryMonth = @month
                        AND Emp_No = @emp_No
                    )";

                        result += await con.ExecuteAsync(insertHeaderQuery, objSalaryHeader.Select(x => new
                        {
                            @year = x.SalaryYear,
                            @month = x.SalaryMonth,
                            @emp_No = x.Emp_No,
                            @dept = x.Dept,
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
                            //@tax = x.Tax,
                            //@grossPay = x.GrossPay,
                            //@total_Deduction = x.Total_Deduction,
                            //@netPay = x.NetPay,
                            //@cashPayment = x.CashPayment,
                            //@amount_bank = x.amount_bank,
                            //@amount_cash = x.amount_cash,
                            //@Payment_Mode = x.Payment_Mode,
                            //@comments = x.Comments,
                            //@createdBy = StateHelper.userid,
                            //@updatedBy = StateHelper.userid,
                            //@createdStation = x.createdStation,
                            //@createdLocation = x.CreatedLocation,
                            //@type = x.Type,
                            //@SalaryAdExtraFixed = x.SalaryAdjustmentExtraFixed,
                            //@TotalFixGross = x.TotalFixedGross,
                            //@NewBasic = x.NewBasic,
                            //@FixGross = x.FixGross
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


                        }), transaction: trans, commandTimeout: 300);

                        // Handle duplicates if necessary
                    }

                    // Process hr_salaryprocessed_dtl
                    if (_dataTable.TableName == "hr_salaryprocessed_dtl" && _dataTable.Rows.Count > 0)
                    {
                        List<SalaryProcessDetail> objSalaryDetail = (from DataRow dr in _dataTable.Rows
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

                        string insertDetailQuery = @"
                    REPLACE INTO lcs_hr.hr_salaryprocessed_dtl (SalaryYear, SalaryMonth, emp_no, Description, Amount, Deduction_Type, type, Allow_Code, glcode)
                    VALUES(@year, @month, @emp_No, @desc, @amt, @dType, @type, @allownceCode, @glcode)";

                        await con.ExecuteAsync(insertDetailQuery, objSalaryDetail.Select(x => new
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
                        }), transaction: trans, commandTimeout: 300);
                    }

                    // Process hr_penalty_fine
                    if (_dataTable.TableName == "hr_penalty_fine" && _dataTable.Rows.Count > 0)
                    {
                        List<PenaltyFineList> objFineForwardDetail = (from DataRow dr in _dataTable.Rows
                                                                      select new PenaltyFineList()
                                                                      {
                                                                          FineDate = Convert.ToDateTime(dr["FineDate"]).ToString("yyyy-MM-dd"),
                                                                          Emp_No = dr["Code"].ToString(),
                                                                          city_id = dr["city_id"].ToString(),
                                                                          Amount = Convert.ToDecimal(dr["amount"]),
                                                                      }).ToList();

                        string penaltyFineQuery = @"
                    DELETE FROM hr_penalty_fine WHERE CODE = @emp_No AND Remarks = 'Carry Forward' AND DATE(FineDate) = @fineDate; 
                    SET @CID = (SELECT RIGHT(CONCAT('000000', MAX(ID) + 1), 6) AS Code FROM hr_penalty_fine);
                    INSERT INTO hr_penalty_fine VALUES (@CID, @emp_No, @city, 'E', 1, @fineDate, 'Carry Forward', @createdBy, @createdDate, NULL, NULL, @amt);";

                        await con.ExecuteAsync(penaltyFineQuery, objFineForwardDetail.Select(x => new
                        {
                            @emp_No = x.Emp_No,
                            @city = x.city_id,
                            @amt = x.Amount,
                            @fineDate = x.FineDate,
                            @createdBy = StateHelper.userid,
                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        }), transaction: trans, commandTimeout: 300);
                    }

                    // Add more if conditions for other tables as necessary
                }
                 trans.Commit();
            }
            catch (Exception ex)
            {
                 trans.Rollback();
                // Consider logging the exception
                throw new Exception("An error occurred while processing the entries.", ex);
            }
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
    public static decimal GetFuelAvrfPrice1(MySqlConnection con, DateTime fromDate, DateTime toDate, int year, int month)
    {
        decimal totalPrice = 0;
        int[] daysInMonth = LCS.GetListOfDayss(toDate, fromDate);

        // Adjust month and year for days >= 26
        var adjustedMonth = month;
        var adjustedYear = year;

        if (daysInMonth.Any(d => d >= 26))
        {
            adjustedMonth = month - 1;
            if (adjustedMonth == 0)
            {
                adjustedMonth = 12;
                adjustedYear = year - 1;
            }
        }

        // Prepare a list of dates to check
        var datesToCheck = daysInMonth
            .Select(day => new DateTime(adjustedYear, adjustedMonth, day))
            .Select(date => date.ToString("yyyy-MM-dd"))
            .ToList();

        // Combine all dates into a single query using IN clause
        string dateConditions = string.Join(", ", datesToCheck.Select(d => $"'{d}'"));
        string fuelQuery = $@"
        SELECT DATE(`FromDate`) AS FromDate, 
               IF(`ToDate` IS NULL, '{toDate:yyyy-MM-dd}', DATE(`ToDate`)) AS ToDate,
               Price 
        FROM hr_fuelprices  
        WHERE (`FromDate` <= '{toDate:yyyy-MM-dd}' AND (`ToDate` >= '{fromDate:yyyy-MM-dd}' OR `ToDate` IS NULL))
          AND `TYPE` = '002'
        AND DATE(`FromDate`) IN ({dateConditions})
        ORDER BY CODE;";

        // Execute query with a timeout set to int.MaxValue
        using (var cmd = new MySqlCommand(fuelQuery, con))
        {
            cmd.CommandTimeout = int.MaxValue;
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    // Calculate total price
                    foreach (DataRow row in dt.Rows)
                    {
                        totalPrice += Convert.ToDecimal(row["Price"]);
                    }
                }
            }
        }

        // Calculate the average price
        decimal averagePrice = Math.Round(totalPrice, 2);
        return averagePrice;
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
                FuelAvrgPric1 = LCS.GetFuelAvrfPrice1(con, from, to, int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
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
                                // var emptype = LCS.GetEmployeeType(emp_no, con);
                                result += Tax_correct(Ds,con).Result;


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
                row["Deductions"] = deduction + PenaltyDeduction;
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






        //  int noofdays;//= DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
        // int[] tempnoofdays = LCS.GetListOfDayss(to, from);
        // noofdays = tempnoofdays.Count();
       int noofdays = 31;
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
        Cod_Bonus = 0;
        Cod_Deduction = 0;
            ;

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
IFNULL(Cod_Bonus,0)
-
IFNULL(Cod_Deduction,0)
+

IFNULL(Insurance_Com,0)
            + IFNULL(Credit_Debit_Card,0)
            + IFNULL(ECommerce_Zero_COD,0)
            + IFNULL(Passport,0)
            + IFNULL(CNIC_Card,0)
            + IFNULL(Return_E_Com,0)
            + IFNULL(Pickup_Leopard,0)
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

    //    private bool ProcessCommission(MySqlConnection con, string emp_no)
    //    {
    //        dom_cash = 0;
    //        dom_credit = 0;
    //        local_cash = 0;
    //        local_credit = 0;
    //        dld = 0;
    //        pmcl = 0;
    //        INTL = 0;
    //        porter = 0;
    //        cod = 0;
    //        commamount = 0;
    //        CODKPIBonus = 0;
    //        CODKPIDeduction = 0;

    //        List<MySqlParameter> _params = new List<MySqlParameter>()
    //                        {
    //                            new MySqlParameter("@year",ddlYear.SelectedValue),
    //                            new MySqlParameter("@month",ddlMonth.SelectedValue),
    //                            new MySqlParameter("@emp_no",emp_no),
    //                        };

    //        qry = "SELECT CommType, SUM(Amount) Amount  FROM hr_employeecommissiondetails WHERE Emp_No=@emp_no AND year=@year AND MONTH=@month GROUP BY CommType";
    //        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow crow in dt.Rows)
    //                {
    //                    commamount += Convert.ToDecimal(crow["Amount"]);

    //                    DataRow row = Ds.Tables[1].NewRow();
    //                    row["SalaryYear"] = ddlYear.SelectedValue;
    //                    row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                    row["Emp_No"] = emp_no;
    //                    row["type"] = "A";
    //                    row["Deduction_Type"] = @"\N";
    //                    row["Description"] = crow["CommType"].ToString() == "D" ? "Stickers-Domestic" : "Stickers-Local";
    //                    row["glcode"] = 172;
    //                    row["Amount"] = Convert.ToDecimal(crow["Amount"]);
    //                    Ds.Tables[1].Rows.Add(row);
    //                }
    //            }
    //        }

    //        List<string> routeIDs = con.QueryAsync<string>($@"SELECT r.RouteCode FROM hr_employeeroutecode r WHERE r.Emp_No = @emp AND r.citycode = @citycode AND r.ToDate IS NULL And r.Codetype not in (3) ; ", new { @citycode = dropDownCity.SelectedValue.ToString(), @emp = emp_no }, commandTimeout: int.MaxValue).Result.ToList();
    //        if (routeIDs != null && routeIDs.Count > 0)
    //        {
    //            var ObjCodKpi = con.Query<CODKPIModel>(@"SELECT cd.Cour_id, cd.CODBonus AS CODBonus,cd.CODDeduction AS CODDeduction FROM hr_codcommission cd 
    //WHERE cd.month= @month  AND cd.year= @year AND cd.City = @citycode AND cd.Cour_id IN @COUR ;", new { @COUR = routeIDs, @citycode = dropDownCity.SelectedValue.ToString(), @year = ddlYear.SelectedValue, @month = ddlMonth.SelectedValue }, commandTimeout: int.MaxValue).ToList();

    //            foreach (var item in ObjCodKpi)
    //            {
    //                if (item.CODBonus > 0 || item.CODDeduction > 0)
    //                {
    //                    DataRow row = Ds.Tables[1].NewRow();
    //                    row["SalaryYear"] = ddlYear.SelectedValue;
    //                    row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                    row["Emp_No"] = emp_no;
    //                    row["type"] = item.CODBonus > 0 ? "A" : "D";
    //                    row["Deduction_Type"] = item.CODBonus > 0 ? 23 : 8;
    //                    row["Description"] = item.CODBonus > 0 ? "COD KPI Incentive" : "COD KPI Deduction";
    //                    row["glcode"] = item.CODBonus > 0 ? 499 : 149;
    //                    row["Amount"] = item.CODBonus > 0 ? item.CODBonus : item.CODDeduction;
    //                    CODKPIBonus += item.CODBonus;
    //                    CODKPIDeduction += item.CODDeduction;
    //                    Ds.Tables[1].Rows.Add(row);

    //                }
    //            }

    //        }

    //        qry = $@"SELECT 
    //IFNULL(SUM((
    //IFNULL(DOM_CREDIT,0)
    //+
    //IFNULL(LOCAL_CREDIT,0)
    //+
    //IFNULL(LOCAL_DLD,0)
    //+
    //IFNULL(DomesticDelivery,0)
    //+
    //IFNULL(INTL_CREDIT,0)
    //+
    //IFNULL(COD,0)
    //+
    //IFNULL(OVERNIGHT,0)
    //+
    //IFNULL(YB1KG,0)
    //+
    //IFNULL(YB2KG,0)
    //+
    //IFNULL(YB5KG,0)
    //+
    //IFNULL(YB10KG,0)
    //+
    //IFNULL(YB15KG,0)
    //+
    //IFNULL(YB25KG,0)
    //+
    //IFNULL(FLAYER,0)
    //+
    //IFNULL(DETAIN,0)
    //+
    //IFNULL(OVERLAND,0)
    //+
    //IFNULL(PREPAID,0)
    //+
    //IFNULL(LOVELINE,0)
    //+
    //IFNULL(INTL_CASH,0)
    //+
    //IFNULL(OLE_Credit_Booking,0)
    //+
    //IFNULL(OLE_Dispatch_Proper,0)
    //+
    //IFNULL(OLE_Transit_Dispatch,0)
    //+
    //IFNULL(OLE_Delivery_OPS,0)
    //+
    //IFNULL(OLE_Delivery,0)
    //+
    //IFNULL(MOFA_OTO,0)
    //+
    //IFNULL(MOFA_OTD,0)
    //+
    //IFNULL(Rms_Cod_Booking ,0)
    //+
    //IFNULL(AllInOne ,0)
    //+ 
    //IFNULL(DocumnetCare ,0)
    //+ 
    //IFNULL(MTD ,0)
    //+ 
    //IFNULL(VAS ,0)
    //+ 
    //IFNULL(IntlDox ,0)
    //+ 
    //IFNULL(IntlEconomy  ,0)
    //+ 
    //IFNULL(IntlParcel ,0)
    //+ 
    //IFNULL(ONUpto1kg ,0)
    //+ 
    //IFNULL(ONAbove1kg ,0)
    //+ 
    //IFNULL(ONUpto1kgRetailCOD ,0)
    //+ 
    //IFNULL(ONAbove1kgRetailCOD ,0)
    //+
    //IFNULL(EconomyRetail  ,0)
    //+ 
    //IFNULL(YB1KGRetail  ,0)
    //+ 
    //IFNULL(YB2KGRetail  ,0)
    //+ 
    //IFNULL(YB5KGRetail  ,0)
    //+ 
    //IFNULL(YB10KGRetail ,0)
    //+ 
    //IFNULL(YB15KGRetail  ,0)
    //+ 
    //IFNULL(YB25KGRetail ,0)
    //+ 
    //IFNULL(MyCollect  ,0)
    //+ 
    //IFNULL(Attestation ,0)
    //+
    //IFNULL(CEB_UpTo_2Kg ,0)
    //+ 
    //IFNULL(CEB_Above_2Kg ,0)
    //+ 
    //IFNULL(Cor_Economy_Booking,0) 
    //+ 
    //IFNULL(Cor_Ole_Booking,0)
    //+
    //IFNULL(CEB_Upto_2KG_Exis,0) 
    //+ 
    //IFNULL(CEB_Upto_2KG_New ,0)
    //+ 
    //IFNULL(CEB_Above_2Kg_Exis ,0)
    //+ 
    //IFNULL(CEB_Above_2Kg_New ,0)
    //+ 
    //IFNULL(ECON_Credit_Booking_Exis ,0)
    //+ 
    //IFNULL(ECON_Credit_Booking_New,0)
    //+ 
    //IFNULL(OLE_CORP_Booking_Exis ,0)
    //+ 
    //IFNULL(OLE_CORP_Booking_New,0) 
    //+ 
    //IFNULL(Project_Local_Exis,0) 
    //+ 
    //IFNULL(Project_Local_New ,0)
    //+ 
    //IFNULL(Project_Domestic_Exis ,0)
    //+ 
    //IFNULL(Project_Domestic_New,0)
    //+ 
    //IFNULL(CASH_EXP_BKG_UpTo_2Kg ,0)
    //+ 
    //IFNULL(CASH_EXP_BKG_Above_2Kg ,0)
    //+ 
    //IFNULL(CASH_Leop_BOX_Above_2Kg  ,0)
    //+ 
    //IFNULL(CASH_Economy_Booking ,0)
    //+ 
    //IFNULL(CASH_OLE_Booking,0)
    //+
    //IFNULL(Insurance_Com,0)
    //)) +(SELECT IFNULL(SUM(Amount),0) FROM hr_empcommadjdtl WHERE YEAR = " + ddlYear.SelectedValue + " AND MONTH = " + ddlMonth.SelectedValue + " AND Emp_no = '" + emp_no + "'),0) - IFNULL(SUM(Retail_Deduction),0) AS Commission FROM hr_commissionprocess WHERE YEAR=" + ddlYear.SelectedValue + " AND MONTH=" + ddlMonth.SelectedValue + " AND emp_no= '" + emp_no + "' ";



    //        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                var curportal = 0;
    //                var city = "0";
    //                //dom_cash = Convert.ToInt32(dt.Rows[0]["DOM_CASH"]);
    //                //dom_credit = Convert.ToInt32(dt.Rows[0]["DOM_CREDIT"]);
    //                //local_cash = Convert.ToInt32(dt.Rows[0]["LOCAL_CASH"]);
    //                //local_credit = Convert.ToInt32(dt.Rows[0]["LOCAL_CREDIT"]);
    //                //dld = Convert.ToInt32(dt.Rows[0]["LOCAL_DLD"]);
    //                //pmcl = Convert.ToInt32(dt.Rows[0]["PMCL"]);
    //                //INTL = Convert.ToInt32(dt.Rows[0]["INTL"]);
    //                //cod = Convert.ToInt32(dt.Rows[0]["COD"]);
    //                foreach (DataRow dr in dt.Rows)
    //                {
    //                    //Porter
    //                    /*curportal = Convert.ToInt32(dr["PORTER"]);
    //                    city = dr["citycode"].ToString();
    //                    if (city == "001")
    //                    {
    //                        if (curportal >= 0 && curportal < 5000)
    //                        {
    //                            porter += 5000;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        porter += curportal;
    //                    }*/

    //                    commamount += Convert.ToDecimal(dr["Commission"]);
    //                }
    //                //commamount += porter;

    //                //  commamount = Math.Round()

    //                DataRow row = Ds.Tables[1].NewRow();

    //                row["SalaryYear"] = ddlYear.SelectedValue;
    //                row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                row["Emp_No"] = emp_no;
    //                row["type"] = "A";
    //                row["Deduction_Type"] = @"\N";
    //                row["Description"] = "Commission";
    //                row["glcode"] = 172;
    //                row["Amount"] = commamount; // change here
    //                Ds.Tables[1].Rows.Add(row);


    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        else
    //        {
    //            return false;
    //        }
    //        return true;

    //    }


    //    private bool ProcessCommission(MySqlConnection con, string emp_no)
    //    {
    //        dom_cash = 0;
    //        dom_credit = 0;
    //        local_cash = 0;
    //        local_credit = 0;
    //        dld = 0;
    //        pmcl = 0;
    //        INTL = 0;
    //        porter = 0;
    //        cod = 0;
    //        commamount = 0;
    //        CODKPIBonus = 0;
    //        CODKPIDeduction = 0;

    //        List<MySqlParameter> _params = new List<MySqlParameter>()
    //                        {
    //                            new MySqlParameter("@year",ddlYear.SelectedValue),
    //                            new MySqlParameter("@month",ddlMonth.SelectedValue),
    //                            new MySqlParameter("@emp_no",emp_no),
    //                        };

    //        qry = "SELECT CommType, SUM(Amount) Amount  FROM hr_employeecommissiondetails WHERE Emp_No=@emp_no AND year=@year AND MONTH=@month GROUP BY CommType";
    //        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                foreach (DataRow crow in dt.Rows)
    //                {
    //                    commamount += Convert.ToDecimal(crow["Amount"]);

    //                    DataRow row = Ds.Tables[1].NewRow();
    //                    row["SalaryYear"] = ddlYear.SelectedValue;
    //                    row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                    row["Emp_No"] = emp_no;
    //                    row["type"] = "A";
    //                    row["Deduction_Type"] = @"\N";
    //                    row["Description"] = crow["CommType"].ToString() == "D" ? "Stickers-Domestic" : "Stickers-Local";
    //                    row["glcode"] = 172;
    //                    row["Amount"] = Convert.ToDecimal(crow["Amount"]);
    //                    Ds.Tables[1].Rows.Add(row);
    //                }
    //            }
    //        }

    //        List<string> routeIDs = con.QueryAsync<string>($@"SELECT r.RouteCode FROM hr_employeeroutecode r WHERE r.Emp_No = @emp AND r.citycode = @citycode AND r.ToDate IS NULL  And r.Codetype not in (3) ; ", new { @citycode = dropDownCity.SelectedValue.ToString(), @emp = emp_no }, commandTimeout: int.MaxValue).Result.ToList();
    //        if (routeIDs != null && routeIDs.Count > 0)
    //        {
    //           var  ObjCodKpi = con.Query<CODKPIModel>(@"SELECT cd.Cour_id, cd.CODBonus AS CODBonus,cd.CODDeduction AS CODDeduction FROM hr_codcommission cd 
    //WHERE cd.month= @month  AND cd.year= @year AND cd.City = @citycode AND cd.Cour_id IN @COUR ;", new { @COUR = routeIDs, @citycode = dropDownCity.SelectedValue.ToString(), @year = ddlYear.SelectedValue, @month = ddlMonth.SelectedValue }, commandTimeout: int.MaxValue).ToList();

    //            foreach (var item in ObjCodKpi)
    //            {
    //                if (item.CODBonus > 0 || item.CODDeduction > 0)
    //                {
    //                    DataRow row = Ds.Tables[1].NewRow();
    //                    row["SalaryYear"] = ddlYear.SelectedValue;
    //                    row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                    row["Emp_No"] = emp_no;
    //                    row["type"] = item.CODBonus > 0 ? "A" : "D";
    //                    row["Deduction_Type"] = item.CODBonus > 0 ? 23 : 8;
    //                    row["Description"] = item.CODBonus > 0 ? "COD KPI Incentive" : "COD KPI Deduction";
    //                    row["glcode"] = item.CODBonus > 0 ? 499 : 149;
    //                    row["Amount"] = item.CODBonus > 0 ? item.CODBonus : item.CODDeduction;

    //                    CODKPIBonus += item.CODBonus;
    //                    CODKPIDeduction += item.CODDeduction;
    //                    Ds.Tables[1].Rows.Add(row);

    //                }
    //            }
    //        }



    //        qry = $@"SELECT IFNULL(SUM((DOM_CREDIT+LOCAL_CREDIT+LOCAL_DLD+DomesticDelivery+INTL_CREDIT+COD+OVERNIGHT+YB1KG+YB2KG+YB5KG+YB10KG+YB15KG+YB25KG+FLAYER+DETAIN+OVERLAND+PREPAID+LOVELINE+INTL_CASH+OLE_Credit_Booking+OLE_Dispatch_Proper+OLE_Transit_Dispatch+OLE_Delivery_OPS+OLE_Delivery+MOFA_OTO+MOFA_OTD+Rms_Cod_Booking +
    //                AllInOne + DocumnetCare + MTD + VAS + IntlDox + IntlEconomy  + IntlParcel + ONUpto1kg + ONAbove1kg + ONUpto1kgRetailCOD + ONAbove1kgRetailCOD +
    //                EconomyRetail  + YB1KGRetail  + YB2KGRetail  + YB5KGRetail  + YB10KGRetail + YB15KGRetail  + YB25KGRetail + MyCollect  + Attestation +

    //             `CEB_UpTo_2Kg` + `CEB_Above_2Kg` + `Cor_Economy_Booking` + `Cor_Ole_Booking`
    //                +`CEB_Upto_2KG_Exis` + `CEB_Upto_2KG_New` + `CEB_Above_2Kg_Exis` + `CEB_Above_2Kg_New` + `ECON_Credit_Booking_Exis` + `ECON_Credit_Booking_New`
    //                 + `OLE_CORP_Booking_Exis` + `OLE_CORP_Booking_New` + `Project_Local_Exis` + `Project_Local_New` + `Project_Domestic_Exis` + `Project_Domestic_New`
    //            + `CASH_EXP_BKG_UpTo_2Kg` + `CASH_EXP_BKG_Above_2Kg` + `CASH_Leop_BOX_Above_2Kg`  + `CASH_Economy_Booking` + `CASH_OLE_Booking`+`Insurance_Com`
    //              ))+(SELECT IFNULL(SUM(Amount),0) FROM `hr_empcommadjdtl` WHERE YEAR = " + ddlYear.SelectedValue + " AND MONTH = " + ddlMonth.SelectedValue + " AND Emp_no = '" + emp_no + "'),0) - IFNULL(SUM(Retail_Deduction),0) As  Commission FROM hr_commissionprocess WHERE YEAR=" + ddlYear.SelectedValue + " AND MONTH=" + ddlMonth.SelectedValue + " AND emp_no= '" + emp_no + "' ";

    //        // qry = "SELECT IFNULL(SUM((DOM_CREDIT+LOCAL_CREDIT+LOCAL_DLD+DomesticDelivery+INTL_CREDIT+COD+OVERNIGHT+YB1KG+YB2KG+YB5KG+YB10KG+YB15KG+YB25KG+FLAYER+DETAIN+OVERLAND+PREPAID+LOVELINE+INTL_CASH+OLE_Credit_Booking+OLE_Dispatch_Proper+OLE_Transit_Dispatch+OLE_Delivery_OPS+OLE_Delivery+MOFA_OTO+MOFA_OTD+Rms_Cod_Booking))+(SELECT IFNULL(SUM(Amount),0) FROM `hr_empcommadjdtl` WHERE YEAR = " + ddlYear.SelectedValue + " AND MONTH = " + ddlMonth.SelectedValue + " AND Emp_no = '" + emp_no + "'),0) Commission FROM hr_commissionprocess WHERE YEAR=" + ddlYear.SelectedValue + " AND MONTH=" + ddlMonth.SelectedValue + " AND emp_no= '" + emp_no + "' ";

    //        //        qry = @"SELECT IFNULL(SUM(DOM_CASH),0) DOM_CASH,
    //        //                  IFNULL(SUM(DOM_CREDIT),0) DOM_CREDIT,
    //        //                  IFNULL(SUM(LOCAL_CASH),0) LOCAL_CASH,
    //        //                  IFNULL(SUM(LOCAL_CREDIT),0) LOCAL_CREDIT,
    //        //                  IFNULL(SUM(LOCAL_DLD),0)LOCAL_DLD,
    //        //                  IFNULL(SUM(PMCL),0)PMCL,
    //        //                  IFNULL(SUM(INTL),0)INTL,
    //        //                  IFNULL(SUM(PORTER),0)PORTER,
    //        //                  IFNULL(SUM(COD),0)COD FROM hr_commissionprocess WHERE YEAR=@year AND MONTH=@month AND emp_no=@emp_no ";

    //        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                var curportal = 0;
    //                var city = "0";
    //                //dom_cash = Convert.ToInt32(dt.Rows[0]["DOM_CASH"]);
    //                //dom_credit = Convert.ToInt32(dt.Rows[0]["DOM_CREDIT"]);
    //                //local_cash = Convert.ToInt32(dt.Rows[0]["LOCAL_CASH"]);
    //                //local_credit = Convert.ToInt32(dt.Rows[0]["LOCAL_CREDIT"]);
    //                //dld = Convert.ToInt32(dt.Rows[0]["LOCAL_DLD"]);
    //                //pmcl = Convert.ToInt32(dt.Rows[0]["PMCL"]);
    //                //INTL = Convert.ToInt32(dt.Rows[0]["INTL"]);
    //                //cod = Convert.ToInt32(dt.Rows[0]["COD"]);
    //                foreach (DataRow dr in dt.Rows)
    //                {
    //                    //Porter
    //                    /*curportal = Convert.ToInt32(dr["PORTER"]);
    //                    city = dr["citycode"].ToString();
    //                    if (city == "001")
    //                    {
    //                        if (curportal >= 0 && curportal < 5000)
    //                        {
    //                            porter += 5000;
    //                        }
    //                    }
    //                    else
    //                    {
    //                        porter += curportal;
    //                    }*/

    //                    commamount += Convert.ToDecimal(dr["Commission"]);
    //                }
    //                //commamount += porter;

    //                //  commamount = Math.Round()

    //                DataRow row = Ds.Tables[1].NewRow();

    //                row["SalaryYear"] = ddlYear.SelectedValue;
    //                row["SalaryMonth"] = ddlMonth.SelectedValue;
    //                row["Emp_No"] = emp_no;
    //                row["type"] = "A";
    //                row["Deduction_Type"] = @"\N";
    //                row["Description"] = "Commission";
    //                row["glcode"] = 172;
    //                row["Amount"] = commamount; // change here
    //                Ds.Tables[1].Rows.Add(row);


    //                //if (dom_cash > 0 || dom_credit > 0 || local_cash > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL > 0 || porter > 0 || cod > 0)
    //                //{
    //                //    commamount += dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"]);
    //                //    commamount += dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"]);
    //                //    commamount += local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"]);
    //                //    commamount += local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"]);
    //                //    commamount += dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"]);
    //                //    commamount += pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"]);
    //                //    commamount += INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"]);
    //                //    commamount += porter;
    //                //    commamount += cod;

    //                //    for (int i = 0; i < 9; i++)
    //                //    {

    //                //        DataRow row = Ds.Tables[1].NewRow();

    //                //        row["Year"] = ddlYear.SelectedValue;
    //                //        row["Month"] = ddlMonth.SelectedValue;
    //                //        row["Emp_No"] = emp_no;
    //                //        row["type"] = "A";
    //                //        row["Deduction_Type"] = @"\N";

    //                //        if (i == 0 && (dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"])) > 0)
    //                //        {
    //                //            row["Description"] = "Domestic Cash";
    //                //            row["Amount"] = dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 1 && (dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"])) > 0)
    //                //        {
    //                //            row["Description"] = "Domestic Credit";
    //                //            row["Amount"] = dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 2 && (local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"])) > 0)
    //                //        {
    //                //            row["Description"] = "Local Cash";
    //                //            row["Amount"] = local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 3 && (local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"])) > 0)
    //                //        {
    //                //            row["Description"] = "Local Credit";
    //                //            row["Amount"] = local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 4 && (dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"])) > 0)
    //                //        {
    //                //            row["Description"] = "DLD";
    //                //            row["Amount"] = dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 5 && (pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"])) > 0)
    //                //        {
    //                //            row["Description"] = "PMCL";
    //                //            row["Amount"] = pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 6 && (INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"])) > 0)
    //                //        {
    //                //            row["Description"] = "INTL";
    //                //            row["Amount"] = INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"]);
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 7 && porter > 0)
    //                //        {
    //                //            row["Description"] = "Porter";
    //                //            row["Amount"] = porter;
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }
    //                //        else if (i == 8 && cod > 0)
    //                //        {
    //                //            row["Description"] = "COD";
    //                //            row["Amount"] = cod;
    //                //            Ds.Tables[1].Rows.Add(row);
    //                //        }


    //                //    }
    //                //}
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        else
    //        {
    //            return false;
    //        }
    //        return true;

    //    }
    int[] present;
    int[] _DaysInMonth;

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
                        var daysInMonth = 31;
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
                        var daysInMonth = 31;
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
                        extra_fuel_amt += (extra_days * (fperday / 31));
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

    //private bool ProcessFuel(MySqlConnection con, string emp_no)
    //{
    //    decimal fperday = 0;
    //    decimal famount = 0;
    //    fuelperday = 0;
    //    fuelamount = 0;
    //    extra_fuel_amt = 0;
    //    var tempMonth = 0;
    //    var tempyear = 0;
    //    famount = FuelAvrgPric;
    //    var fuelQuery = "";
    //    qry = "SELECT Fcode, Emp_No, Fuel_Pday, Fuel_mode,FromDate FROM hr_employeefueldetails  WHERE @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND emp_no=@emp_no ORDER BY CODE DESC LIMIT 1 ";
    //    List<MySqlParameter> _params = new List<MySqlParameter>()
    //                        {
    //                            new MySqlParameter("@emp_no",emp_no),
    //                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
    //                        };
    //    dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //    if (dt != null)
    //    {
    //        if (dt.Rows.Count > 0)
    //        {
    //            string fuelMode = string.Empty;
    //            foreach (DataRow dr in dt.Rows)
    //            {
    //                // famount = 0;
    //                fperday = Convert.ToDecimal(dr["Fuel_Pday"]);
    //                fuelMode = dr["Fuel_mode"].ToString();
    //                /*
    //                   DataRow[] _dr = fuel_prices.Select("type='" + dr["Fcode"] + "'");
    //                   if (_dr != null)
    //                   {
    //                       if (_dr.Count() > 0)
    //                       {
    //                          // famount = Convert.ToDecimal(_dr[0]["Price"]);
    //                       }
    //                       else
    //                       {
    //                          // famount = 0;
    //                       }
    //                   }
    //                   else
    //                   {
    //                    //   famount = 0;
    //                   }
    //                 */
    //                // Code By Murtaza
    //                #region Fuel Days Calulation for current month Recruits
    //                var fromDate = Convert.ToDateTime(dr["FromDate"]);
    //                int year = int.Parse(ddlYear.SelectedValue);
    //                int month = int.Parse(ddlMonth.SelectedValue);
    //                if (2022 == 2022 && 5 == 5)
    //                {
    //                    int fDayCounter = 0;
    //                    List<int> presentDays = new List<int>();
    //                    qry = @"SELECT DISTINCT att.Day FROM hr_employeeattendance att
    //WHERE DATE(att.`CHECKTIME`) BETWEEN @from AND @to AND att.emp_no = @emp_no AND att.Status='N'
    //UNION 
    //SELECT DISTINCT DAY(adju.adjustmentDate) DAY FROM hr_employeeattandenceadjust adju
    //WHERE DATE(adju.adjustmentDate) BETWEEN @from AND @to AND adju.emp_no = @emp_no;";
    //                    var attDays = DAL.ExecuteDataTable(con, CommandType.Text, qry,
    //                        new MySqlParameter("@from", from.ToString("yyyy-MM-dd")),
    //                        new MySqlParameter("@to", to.ToString("yyyy-MM-dd")),
    //                        new MySqlParameter("@emp_no", emp_no));
    //                    if (attDays != null)
    //                    {
    //                        if (attDays.Rows.Count > 0)
    //                        {
    //                            foreach (DataRow _day in attDays.Rows)
    //                            {
    //                                presentDays.Add(int.Parse(_day["Day"].ToString()));
    //                            }
    //                        }
    //                        present = presentDays.ToArray();
    //                    }
    //                    for (int monthDay = 0; monthDay < presentDays.Count(); monthDay++)
    //                    {
    //                        if (present[monthDay] == 26 || present[monthDay] == 27 || present[monthDay] == 28 || present[monthDay] == 29 || present[monthDay] == 30 || present[monthDay] == 31)
    //                        {
    //                            if (month - 1 == 0)
    //                            {
    //                                tempMonth = 12;
    //                                tempyear = year - 1; ;
    //                            }
    //                            else
    //                            {
    //                                tempMonth = month - 1;
    //                                tempyear = year;
    //                            }
    //                        }
    //                        else
    //                        {
    //                            tempMonth = month;
    //                            tempyear = year;
    //                        }


    //                        var __day = new DateTime(tempyear, tempMonth, present[monthDay]);

    //                        if (__day.DayOfWeek != DayOfWeek.Sunday && !_HolidaysCityWise.Contains(present[monthDay]) && presentDays.Contains(present[monthDay]))
    //                        {
    //                            if (dr["Fuel_mode"].ToString() == "PD")
    //                            {
    //                                fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
    //                                             WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE limit 1;";
    //                                var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);


    //                                fuelamount += fperday * Convert.ToDecimal(dtt.Rows[0][2].ToString());


    //                            }

    //                            fDayCounter++;
    //                        }
    //                    }
    //                    totalfueldays = fDayCounter;
    //                    fueldays = fDayCounter;
    //                    #endregion
    //                }

    //                if (dr["Fuel_mode"].ToString() == "PD")
    //                {
    //                    fuelperday += fperday;
    //                    // fuelamount += (fueldays * fperday) * famount;
    //                }
    //                else if (dr["Fuel_mode"].ToString() == "FL")
    //                {

    //                    if (appointment_date.Month == month && appointment_date.Year == year)
    //                    {
    //                        _DaysInMonth = LCS.GetListOfDayss(to, appointment_date);
    //                    }
    //                    else
    //                    {
    //                        _DaysInMonth = LCS.GetListOfDayss(to, from);
    //                    }

    //                    // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
    //                    var daysInMonth = 28;

    //                    fperday = (fperday / 28);
    //                    // fperday = (fperday / daysInMonth);

    //                    for (int i = 0; i < _DaysInMonth.Count(); i++)
    //                    {
    //                        if (_DaysInMonth[i] == 26 || _DaysInMonth[i] == 27 || _DaysInMonth[i] == 28 || _DaysInMonth[i] == 29 || _DaysInMonth[i] == 30 || _DaysInMonth[i] == 31)
    //                        {
    //                            if (month - 1 == 0)
    //                            {
    //                                tempMonth = 12;
    //                                tempyear = year - 1;
    //                            }
    //                            else
    //                            {
    //                                tempMonth = month - 1;
    //                                tempyear = year;
    //                            }
    //                        }
    //                        else
    //                        {
    //                            tempMonth = month;
    //                            tempyear = year;
    //                        }

    //                        var __day = new DateTime(tempyear, tempMonth, _DaysInMonth[i]);

    //                        fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
    //                                             WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE limit 1 ;";
    //                        var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);

    //                        fuelamount += fperday * Convert.ToDecimal(dtt.Rows[0][2].ToString());
    //                    }


    //                    //if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
    //                    //{
    //                    //    fueldays = 0;
    //                    //}
    //                    //else
    //                    //{
    //                    //    fueldays = fueldays + Sundays + Holidays;
    //                    //    fueldays = fueldays > 30 ? 30 : fueldays;
    //                    //    totalfueldays = fueldays;
    //                    //    fperday = (fperday / 30) * famount;
    //                    //} 

    //                    //fuelamount += (fueldays * fperday);
    //                }
    //                else if (dr["Fuel_mode"].ToString() == "FA")
    //                {
    //                    if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
    //                    {
    //                        fueldays = 0;
    //                    }
    //                    else
    //                    {
    //                        fueldays = fueldays + Sundays + Holidays;
    //                        fueldays = fueldays > 30 ? 31 : fueldays;
    //                        totalfueldays = fueldays;
    //                    }

    //                    // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
    //                    var daysInMonth = 28;

    //                    fuelamount = (fperday / daysInMonth) * totalfueldays;


    //                }
    //                else
    //                {
    //                    try
    //                    {
    //                        if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
    //                        {
    //                            fueldays = 0;
    //                        }
    //                        else
    //                        {
    //                            fueldays = fueldays + Sundays + Holidays;
    //                        }
    //                        fuelamount += (fperday / totalfueldays) * fueldays;
    //                        fperday = (fperday / totalfueldays) / famount;
    //                    }
    //                    catch (DivideByZeroException)
    //                    {
    //                        fperday = 0;
    //                    }
    //                    fuelperday += fperday;
    //                    //  fuelamount += (fueldays * fperday) * famount;
    //                }

    //            }
    //            if (extra_fuel > 0)
    //            {

    //                extra_fuel_amt = extra_fuel * famount;
    //            }
    //            if (extra_days > 0)
    //            {
    //                if (fuelMode == "FA")
    //                {
    //                    extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
    //                    //  extra_fuel = (extra_days * (fperday / 30));
    //                    extra_fuel_amt += (extra_days * (fperday / 30));
    //                }
    //                else if (fuelMode == "PD")
    //                {
    //                    extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
    //                    //  extra_fuel = extra_fuel + (extra_days * fperday);
    //                    extra_fuel_amt += (extra_days * fperday) * famount;
    //                }
    //                else if (fuelMode == "FL")
    //                {
    //                    extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
    //                    extra_fuel_amt += (extra_days * fperday);
    //                }
    //            }
    //        }
    //        else if (extra_fuel > 0)
    //        {
    //            /*  DataRow[] _dr = fuel_prices.Select("type='002'");
    //              if (_dr != null)
    //              {
    //                  if (_dr.Count() > 0)
    //                  {
    //                      famount = Convert.ToDecimal(_dr[0]["Price"]);
    //                      famount = Convert.ToDecimal(_dr[0]["Price"]);
    //                  }
    //                  else
    //                  {
    //                      famount = 0;
    //                  }
    //              }
    //              else
    //              {
    //                  famount = 0;
    //              } */
    //            extra_fuel_amt = extra_fuel * famount;
    //        }
    //        else
    //        {
    //            return false;
    //        }
    //    }
    //    else
    //    {
    //        return false;
    //    }
    //    return true;
    //}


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

    //    private bool ProcessFuel(MySqlConnection con, string emp_no)
    //    {
    //        decimal fperday = 0;
    //        decimal famount = 0;
    //        fuelperday = 0;
    //        fuelamount = 0;
    //        extra_fuel_amt = 0;
    //        var tempMonth = 0;
    //        var tempyear = 0;
    //        famount = FuelAvrgPric;
    //        var fuelQuery = "";
    //        qry = "SELECT Fcode, Emp_No, Fuel_Pday, Fuel_mode,FromDate FROM hr_employeefueldetails  WHERE @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') AND emp_no=@emp_no ORDER BY CODE DESC LIMIT 1 ";
    //        List<MySqlParameter> _params = new List<MySqlParameter>()
    //                        {
    //                            new MySqlParameter("@emp_no",emp_no),
    //                            new MySqlParameter("@salarydate",salarydate.ToString("yyyy/MM/dd")),
    //                        };
    //        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
    //        if (dt != null)
    //        {
    //            if (dt.Rows.Count > 0)
    //            {
    //                string fuelMode = string.Empty;
    //                foreach (DataRow dr in dt.Rows)
    //                {
    //                   // famount = 0;
    //                    fperday = Convert.ToDecimal(dr["Fuel_Pday"]);
    //                    fuelMode = dr["Fuel_mode"].ToString();
    //                 /*
    //                    DataRow[] _dr = fuel_prices.Select("type='" + dr["Fcode"] + "'");
    //                    if (_dr != null)
    //                    {
    //                        if (_dr.Count() > 0)
    //                        {
    //                           // famount = Convert.ToDecimal(_dr[0]["Price"]);
    //                        }
    //                        else
    //                        {
    //                           // famount = 0;
    //                        }
    //                    }
    //                    else
    //                    {
    //                     //   famount = 0;
    //                    }
    //                  */
    //                    // Code By Murtaza
    //                    #region Fuel Days Calulation for current month Recruits
    //                    var fromDate = Convert.ToDateTime(dr["FromDate"]);
    //                    int year = int.Parse(ddlYear.SelectedValue);
    //                    int month = int.Parse(ddlMonth.SelectedValue);
    //                    if (2022 == 2022 && 5 == 5)
    //                    {
    //                        int fDayCounter = 0;
    //                        List<int> presentDays = new List<int>();
    //                        qry = @"SELECT DISTINCT att.Day FROM hr_employeeattendance att
    //WHERE DATE(att.`CHECKTIME`) BETWEEN @from AND @to AND att.emp_no = @emp_no AND att.Status='N'
    //UNION 
    //SELECT DISTINCT DAY(adju.adjustmentDate) DAY FROM hr_employeeattandenceadjust adju
    //WHERE DATE(adju.adjustmentDate) BETWEEN @from AND @to AND adju.emp_no = @emp_no;";
    //                        var attDays = DAL.ExecuteDataTable(con, CommandType.Text, qry,
    //                            new MySqlParameter("@from", from.ToString("yyyy-MM-dd")),
    //                            new MySqlParameter("@to", to.ToString("yyyy-MM-dd")),
    //                            new MySqlParameter("@emp_no", emp_no));
    //                        if (attDays != null)
    //                        {
    //                            if (attDays.Rows.Count > 0)
    //                            {
    //                                foreach (DataRow _day in attDays.Rows)
    //                                {
    //                                    presentDays.Add(int.Parse(_day["Day"].ToString()));
    //                                }
    //                            }
    //                            present = presentDays.ToArray();
    //                        }
    //                        for (int monthDay = 0; monthDay < presentDays.Count(); monthDay++)
    //                        {
    //                            if (present[monthDay] == 26 || present[monthDay] == 27 || present[monthDay] == 28 || present[monthDay] == 29 || present[monthDay] == 30 || present[monthDay] == 31)
    //                            {
    //                                if (month - 1 == 0)
    //                                {
    //                                    tempMonth = 12;
    //                                    tempyear = year - 1; ;
    //                                }
    //                                else
    //                                {
    //                                    tempMonth = month - 1;
    //                                    tempyear = year;
    //                                }
    //                            }
    //                            else { 
    //                                tempMonth = month;
    //                                tempyear = year;
    //                            }


    //                            var __day = new DateTime(tempyear, tempMonth, present[monthDay]);

    //                            if (__day.DayOfWeek != DayOfWeek.Sunday && !_HolidaysCityWise.Contains(present[monthDay]) && presentDays.Contains(present[monthDay]))
    //                            {
    //                                if (dr["Fuel_mode"].ToString() == "PD")
    //                                {
    //                                    fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
    //                                             WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE limit 1;";
    //                                    var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);


    //                                    fuelamount += fperday * Convert.ToDecimal(dtt.Rows[0][2].ToString());


    //                                }

    //                                fDayCounter++;
    //                            }
    //                        }
    //                        totalfueldays = fDayCounter;
    //                        fueldays = fDayCounter;
    //                        #endregion
    //                    }

    //                    if (dr["Fuel_mode"].ToString() == "PD")
    //                    {
    //                        fuelperday += fperday;
    //                        // fuelamount += (fueldays * fperday) * famount;
    //                    }
    //                    else if (dr["Fuel_mode"].ToString() == "FL")
    //                    {

    //                        if (appointment_date.Month == month && appointment_date.Year == year)
    //                        {
    //                            _DaysInMonth = LCS.GetListOfDayss(to, appointment_date);
    //                        }
    //                        else
    //                        {
    //                            _DaysInMonth = LCS.GetListOfDayss(to, from);
    //                        }

    //                        var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));


    //                         fperday = (fperday / 30);
    //                        // fperday = (fperday / daysInMonth);

    //                        for (int i = 0; i < _DaysInMonth.Count(); i++)
    //                        {
    //                            if (_DaysInMonth[i] == 26 || _DaysInMonth[i] == 27 || _DaysInMonth[i] == 28 || _DaysInMonth[i] == 29 || _DaysInMonth[i] == 30 || _DaysInMonth[i] == 31)
    //                            {
    //                                if (month - 1 == 0)
    //                                {
    //                                    tempMonth = 12;
    //                                    tempyear = year - 1; 
    //                                }
    //                                else
    //                                {
    //                                    tempMonth = month - 1;
    //                                    tempyear = year;
    //                                }
    //                            }
    //                            else {
    //                                tempMonth = month;
    //                                tempyear = year;
    //                            }

    //                            var __day = new DateTime(tempyear, tempMonth, _DaysInMonth[i]);

    //                            fuelQuery = $@"SELECT DATE(`FromDate`)AS FromDate, IF(`ToDate` IS NULL,'{to.ToString("yyyy-MM-dd")}',DATE(ToDate)) AS ToDate,Price FROM hr_fuelprices  
    //                                             WHERE  fromdate <= '{__day.ToString("yyyy-MM-dd")}' AND Todate >=  '{__day.ToString("yyyy-MM-dd")}' OR ToDate IS NULL AND `TYPE`='002' ORDER BY CODE limit 1 ;";
    //                            var dtt = DAL.ExecuteDataTable(con, CommandType.Text, fuelQuery);

    //                            fuelamount += fperday * Convert.ToDecimal(dtt.Rows[0][2].ToString());
    //                        }


    //                        //if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
    //                        //{
    //                        //    fueldays = 0;
    //                        //}
    //                        //else
    //                        //{
    //                        //    fueldays = fueldays + Sundays + Holidays;
    //                        //    fueldays = fueldays > 30 ? 30 : fueldays;
    //                        //    totalfueldays = fueldays;
    //                        //    fperday = (fperday / 30) * famount;
    //                        //} 

    //                        //fuelamount += (fueldays * fperday);
    //                    }
    //                    else if (dr["Fuel_mode"].ToString() == "FA")
    //                    {
    //                        if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
    //                        {
    //                            fueldays = 0;
    //                        }
    //                        else
    //                        {
    //                            fueldays = fueldays + Sundays + Holidays;
    //                            fueldays = fueldays > 30 ? 31 : fueldays;
    //                            totalfueldays = fueldays;
    //                        }

    //                        // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
    //                        var daysInMonth = 30;

    //                        fuelamount = (fperday / daysInMonth) * totalfueldays;


    //                    }
    //                    else
    //                    {
    //                        try
    //                        {
    //                            if (absents + Holidays + Sundays + Rule_absents >= 30 || absents + Holidays + Sundays + Rule_absents > 28)
    //                            {
    //                                fueldays = 0;
    //                            }
    //                            else
    //                            {
    //                                fueldays = fueldays + Sundays + Holidays;
    //                            }
    //                            fuelamount += (fperday / totalfueldays) * fueldays;
    //                            fperday = (fperday / totalfueldays) / famount;
    //                        }
    //                        catch (DivideByZeroException)
    //                        {
    //                            fperday = 0;
    //                        }
    //                        fuelperday += fperday;
    //                        //  fuelamount += (fueldays * fperday) * famount;
    //                    }

    //                }
    //                if (extra_fuel > 0)
    //                {

    //                    extra_fuel_amt = extra_fuel * famount;
    //                }
    //                if (extra_days > 0)
    //                {
    //                    if (fuelMode == "FA")
    //                    {
    //                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
    //                        //  extra_fuel = (extra_days * (fperday / 30));
    //                        extra_fuel_amt += (extra_days * (fperday / 30));
    //                    }
    //                    else if (fuelMode == "PD")
    //                    {
    //                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
    //                        //  extra_fuel = extra_fuel + (extra_days * fperday);
    //                        extra_fuel_amt += (extra_days * fperday) * famount;
    //                    }
    //                    else if (fuelMode == "FL")
    //                    {
    //                        extra_fuel_amt = extra_fuel_amt > 0 && extra_fuel > 0 ? extra_fuel_amt : 0;
    //                        extra_fuel_amt += (extra_days * fperday);
    //                    }
    //                }
    //            }
    //            else if (extra_fuel > 0)
    //            {
    //              /*  DataRow[] _dr = fuel_prices.Select("type='002'");
    //                if (_dr != null)
    //                {
    //                    if (_dr.Count() > 0)
    //                    {
    //                        famount = Convert.ToDecimal(_dr[0]["Price"]);
    //                        famount = Convert.ToDecimal(_dr[0]["Price"]);
    //                    }
    //                    else
    //                    {
    //                        famount = 0;
    //                    }
    //                }
    //                else
    //                {
    //                    famount = 0;
    //                } */
    //                extra_fuel_amt = extra_fuel * famount;
    //            }
    //            else
    //            {
    //                return false;
    //            }
    //        }
    //        else
    //        {
    //            return false;
    //        }
    //        return true;
    //    }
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
        //WHERE emp_no = @emp_no   AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC LIMIT 1";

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
                        { noofabsents = 31; }
                        else
                        {
                            noofabsents = absents + Rule_absents;
                        }
                        var perday = Convert.ToDecimal(dt.Rows[0]["Amount"]) / 31;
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
                    var perday = Convert.ToDecimal(dt.Rows[0]["Amount"]) / 31;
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
        decimal others_extras = OtherFixedExtras(emp_no);
        decimal Deduc = Ded(emp_no);
        decimal NewBasicForDayHour = NewBasicSalary(emp_no);
        // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
        grosspay = 0;
        var daysInMonth = 31;
        total_deductions = 0;
        decimal perday = 0;
        decimal perhour = 0;
        cashamount = 0;
        tax = 0;

        perday = (NewBasicForDayHour + cashamount) / daysInMonth;
        if (perday <= 500)
        {
            perday = 500;
        }
        perhour = perday / Convert.ToDecimal(shifthours.TotalHours == 0 || shifthours.TotalHours > 8 || (shifthours.TotalHours > 4 && shifthours.TotalHours < 8) ? 8 : shifthours.TotalHours);

        //Getting Extra Days salaries City wise
        if (fixed_extra_days)
        {
            extra_days += fixed_extra_days_value;
        }

        // Calculate Extras
        //if (perday <= 500)
        //{
        //    perday = 500;
        //}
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
                { tax = emptype.IsFiler ? ((grosspay - amount_cash) * 15) / 100 : ((grosspay - amount_cash) * 22) / 100; }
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
            { tax = emptype.IsFiler ? ((grosspay - amount_cash) * 15) / 100 : ((grosspay - amount_cash) * 22) / 100; }

            total_deductions += tax + PenaltyDeduction + fuelCardUsage + CODKPIDeduction;
            amount_cash = grosspay - total_deductions;

        }

        return grosspay;

    }


    //private decimal getgrosspay(MySqlConnection con, string emp_no)
    //{
    //    decimal Dedcut = Ded(emp_no);
    //    decimal fixed_extras = OtherFixedExtras(emp_no);
    //    decimal NewBasicForDayHour = NewBasicSalary(emp_no);
    //    // int payrolcount = Payrolldaycount(ddlYear.SelectedValue, ddlMonth.SelectedValue);
    //    // var daysInMonth = DateTime.DaysInMonth(int.Parse(ddlYear.SelectedValue), int.Parse(ddlMonth.SelectedValue));
    //    var daysInMonth = 31;
    //    grosspay = 0;
    //    total_deductions = 0;
    //    decimal perday = 0;
    //    decimal perhour = 0;
    //    cashamount = 0;
    //    tax = 0;

    //    // perday = (basicsalary + cashamount) / 30;
    //    perday = (NewBasicForDayHour + cashamount) / daysInMonth;

    //    perhour = perday / Convert.ToDecimal(shifthours.TotalHours == 0 || shifthours.TotalHours > 8 || (shifthours.TotalHours > 4 && shifthours.TotalHours < 8) ? 8 : shifthours.TotalHours);

    //    //Getting Extra Days salaries City wise
    //    if (fixed_extra_days)
    //    {
    //        extra_days += fixed_extra_days_value;
    //    }


    //    // Calculate Extras
    //    if (perday <= 500) 
    //    {
    //        perday = 500;
    //    }
    //    extra_days_amt = perday * extra_days;


    //    extra_hours_amt = perhour * extra_hours;

    //    // ** change by Faheem on 1-3-2016
    //    // currentsalary = (30 - (absents + Rule_absents)) * perday;

    //    currentsalary = basicsalary + cashamount;
    //    decimal totalFixedGross = TotalFixedGross(emp_no);
    //    if (workeddays == 0)
    //    {
    //        // absentamount = 30 * perday;
    //        absentamount = daysInMonth * perday;
    //    }
    //    else
    //    {

    //        // absentamount = ((absents + Rule_absents ) > 28 ? 30 : (absents + Rule_absents )) * perday;
    //        absentamount = ((absents + Rule_absents) * (totalFixedGross + fixed_extras) / daysInMonth);
    //    }


    //    //**** Calculate Gross Pay ***//


    //    grosspay += basicsalary;
    //    grosspay += cashamount;
    //    //grosspay += overtime;
    //    grosspay += fuelamount;
    //    grosspay += commamount;
    //    grosspay += extra_days_amt;
    //    grosspay += extra_fuel_amt;
    //    grosspay += extra_hours_amt;
    //    grosspay += extra_amount;
    //    grosspay += allowance;
    //    grosspay += PartTime;
    //    grosspay += CODKPIBonus;
    //    //absentamount += allownce_deduction;
    //    if (workeddays == daysInMonth)
    //    {

    //        deduction += allownce_deduction;
    //    }
    //    else
    //    {
    //        deduction += Dedcut;
    //    }
    //    // deduction += allownce_deduction; // revert above code .
    //    //**** Calculate Total Deductions ****/

    //    total_deductions += absentamount;
    //    total_deductions += deduction;
    //    total_deductions += loan;
    //    total_deductions += Advance_salary;
    // //   total_deductions += CODKPIDeduction;
    //  //  total_deductions += fuelCardUsage;
    //    // total_deductions += tax;

    //    //**** Calculation of Bank and Cash amount.
    //    Amount_bank = 0;
    //    amount_cash = 0;
    //    var monthly_deduction = absentamount + deduction + loan + Advance_salary;
    //    var emptype = LCS.GetEmployeeType(emp_no, con);

    //    if (paymentmode != "C")
    //    {
    //        if (tax_deduct_on > 0)
    //        {
    //            /* cashamount = basicsalary - tax_deduct_on;
    //             basicsalary = tax_deduct_on;
    //             var yearlysalary = tax_deduct_on * 12;
    //             var slab = tax_slabs.AsEnumerable()
    //                         .Where(a => Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(Convert.ToInt32(yearlysalary))).SingleOrDefault();
    //             var Pct_Amount = 0m;
    //             var Fix_Amount = 0m;
    //             var LimitFrom = 0m;
    //             if (slab != null)
    //             {
    //                 Pct_Amount = slab.Field<decimal>("Pct_Amount");
    //                 Fix_Amount = slab.Field<decimal>("Fix_Amount");
    //                 LimitFrom = slab.Field<decimal>("LimitFrom");
    //             }
    //             tax = (yearlysalary - LimitFrom) + 1;
    //             tax = (tax * Pct_Amount) / 100;
    //             tax = tax + Fix_Amount;
    //             tax = tax / 12;
    //             total_deductions += tax;

    //             var totalcash = cashamount + fuelamount + commamount + extra_days_amt + extra_fuel_amt + extra_hours_amt + extra_amount + allowance + PartTime;
    //             Amount_bank = basicsalary - tax;
    //             if (monthly_deduction >= totalcash)
    //             {
    //                 monthly_deduction = monthly_deduction - totalcash;
    //                 amount_cash = 0;
    //                 Amount_bank = Amount_bank - monthly_deduction;
    //             }
    //             else
    //             {

    //                 amount_cash = totalcash - monthly_deduction;
    //                 //Amount_bank = basicsalary;
    //             }*/

    //        }
    //        else
    //        {
    //            cashamount = 0;

    //            amount_cash += fuelamount > 0 ? fuelamount : 0;
    //            amount_cash += commamount;
    //            amount_cash += extra_days_amt;
    //            amount_cash += extra_fuel_amt;
    //            amount_cash += extra_hours_amt;
    //            amount_cash += extra_amount;
    //            amount_cash += CODKPIBonus;

    //            // previous three lines implemented

    //            DateTime fiscalSDate = LCS.StartDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
    //            DateTime fiscalESDate = LCS.EndDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
    //            Array noOfMonths = LCS.GetMonths(fiscalSDate, Convert.ToDateTime(ddlMonth.SelectedValue.ToString() + "/01/" + ddlYear.SelectedValue.ToString()));

    //            // bellow lines implemented on nofmonths  tak

    //            //DateTime fiscalSDate = LCS.StartDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
    //            //DateTime fiscalESDate = LCS.EndDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));

    //            //// Calculate the end date for the first six-month period
    //            //DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(6).AddDays(-1);

    //            //// Get the months for the first six-month period
    //            //Array noOfMonths = LCS.GetMonths(fiscalSDate, fiscalSixMonthEndDate);


    //            //DateTime fiscalSDate = LCS.StartDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));
    //            //DateTime fiscalESDate = LCS.EndDdateFiscalDate(Convert.ToInt32(ddlMonth.SelectedValue), Convert.ToInt32(ddlYear.SelectedValue));

    //            //// Calculate the end date for the first six-month period
    //            ////DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(4).AddDays(-1);
    //            ////DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(4).AddDays(-1);
    //            //DateTime fiscalSixMonthEndDate = fiscalSDate.AddMonths(6);

    //            //// Get the months for the first six-month period
    //            //Array noOfMonths = LCS.GetMonths(fiscalSDate, fiscalSixMonthEndDate);




    //            string fDate = noOfMonths.Length > 0 ? noOfMonths.GetValue(0).ToString() : fiscalSDate.ToString("yyyy-MM-dd");
    //            string tDate = noOfMonths.Length > 0 ? noOfMonths.GetValue(noOfMonths.Length - 1).ToString() : fiscalESDate.ToString("yyyy-MM-dd");
    //            Array forwardNoOfMonths = LCS.GetMonths(Convert.ToDateTime(ddlMonth.SelectedValue.ToString() + "/01/" + ddlYear.SelectedValue.ToString()), fiscalESDate);
    //            decimal previousExtra_Amount_Taxable = 0;
    //            decimal previoustax = 0;
    //            decimal previousSalary = 0;

    //            // CODE CHANGE BY ASIF FOR TAX SLAB
    //            decimal medicalAllownce = con.QueryFirstOrDefault<decimal>($@"SELECT  IFNULL(al.Fix_Amount,0)  
    //            FROM hr_employeead_details ad 
    //            INNER JOIN hr_allow_ded_details al ON al.Code = ad.AD_Code 
    //            WHERE  ad.EffectiveTo IS NULL  AND al.FullName  LIKE '%MEDICAL%' AND al.Type = 'A' AND al.ShortName = 'MD'
    //             AND ad.Emp_No = '{emp_no}'");


    //            if (forwardNoOfMonths.Length < 12)
    //            {
    //                string previousTaxqry = $@"SELECT IFNULL(SUM(tax),0) AS PaidTax
    //             , IFNULL(SUM(`Extra_Amount_Taxable`),0) AS Paid_Extra_Amount
    //            ,IFNULL(SUM(IF(s.`CashPayment`=0, (s.`currentsalary`+s.`PT_Amount`+(s.`Allowances` - {medicalAllownce}  )) , (s.`amount_bank`+s.`Tax`) )),0) AS PaidSalary
    //            FROM `hr_salaryprocessed_hdr` s
    //            WHERE  s.`Payment_Mode` <> 'Cash' AND s.`Emp_No` = '{emp_no}' AND
    //            DATE(CONCAT(s.`SalaryYear`, '-', s.`SalaryMonth`, '-', '01'))
    //            BETWEEN '{fDate}' AND '{tDate}'; ";

    //                DataTable dtPreviousTaxAndSalary = DAL.ExecuteDataTable(con, CommandType.Text, previousTaxqry);
    //                if (dtPreviousTaxAndSalary != null && dtPreviousTaxAndSalary.Rows.Count > 0)
    //                {
    //                    previousExtra_Amount_Taxable = Convert.ToDecimal(dtPreviousTaxAndSalary.Rows[0]["Paid_Extra_Amount"]);
    //                    previoustax = Convert.ToDecimal(dtPreviousTaxAndSalary.Rows[0]["PaidTax"]);
    //                    previousSalary = Convert.ToDecimal(dtPreviousTaxAndSalary.Rows[0]["PaidSalary"]);
    //                }
    //            }


    //            decimal remainingMonthSalary = (grosspay - (amount_cash + medicalAllownce)) * forwardNoOfMonths.Length;
    //            decimal SumTotalYearlySalary = previousSalary + remainingMonthSalary + previousExtra_Amount_Taxable + extra_amountTaxable;

    //            ///

    //            var yearlysalary = SumTotalYearlySalary;  //(grosspay- amount_cash) * 12;
    //                                                      // var slab = tax_slabs.AsEnumerable().Where(a => Range.Decimal(a.Field<decimal>("LimitFrom"), a.Field<decimal>("LimitTo")).Contains(Convert.ToInt32(yearlysalary))).SingleOrDefault();
    //            var slab = taxSlabList.Where(a => yearlysalary > a.LimitFrom && yearlysalary < a.LimitTo).FirstOrDefault();
    //            var Pct_Amount = 0m;
    //            var Fix_Amount = 0m;
    //            var LimitFrom = 0m;
    //            if (slab != null)
    //            {
    //                Pct_Amount = slab.Pct_Amount;
    //                Fix_Amount = slab.Fix_Amount;
    //                LimitFrom = slab.LimitFrom;
    //            }
    //            tax = (yearlysalary - LimitFrom) + 1;
    //            tax = (tax * Pct_Amount) / 100;
    //            tax = tax + Fix_Amount;
    //            tax = tax - previoustax;
    //            tax = tax / forwardNoOfMonths.Length;
    //            tax = tax < 0 ? 0 : tax;

    //            grosspay += extra_amountTaxable;
    //            // code add by uzair for consultant employee tax
    //            if (emptype.EmpType == "005")
    //            {
    //                tax = emptype.IsFiler ? ((grosspay - amount_cash) * 11) / 100 : ((grosspay - amount_cash) * 22) / 100;
    //            }
    //            total_deductions += tax;
    //            Amount_bank = grosspay - amount_cash;
    //            Amount_bank -= total_deductions;
    //            decimal tempDecution = PenaltyDeduction;
    //            tempDecution += fuelCardUsage;
    //            tempDecution += CODKPIDeduction;
    //            if (tempDecution > 0)
    //            {
    //                tempDecution = (PenaltyDeduction + fuelCardUsage + CODKPIDeduction) - amount_cash;
    //                amount_cash = amount_cash - (PenaltyDeduction + fuelCardUsage + CODKPIDeduction);
    //                amount_cash = amount_cash <= 0 ? 0 : amount_cash;
    //                Amount_bank = tempDecution > 0 ? Amount_bank - tempDecution : Amount_bank;
    //            }
    //            total_deductions += PenaltyDeduction;
    //            total_deductions += fuelCardUsage;
    //            total_deductions += CODKPIDeduction;




    //        }

    //    }
    //    else
    //    {
    //        cashamount = 0;
    //        grosspay += extra_amountTaxable;
    //        // code add by uzair for consultant employee tax
    //        if (emptype.EmpType == "005")
    //        {
    //            tax = emptype.IsFiler ? ((grosspay - amount_cash) * 11) / 100 : ((grosspay - amount_cash) * 22) / 100;
    //        }
    //        total_deductions += tax + PenaltyDeduction + fuelCardUsage + CODKPIDeduction;
    //        amount_cash = grosspay - total_deductions;

    //    }

    //    return grosspay;

    //}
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

    public decimal CurrentBasicSalary(long empno)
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
        decimal basicSalary = CurrentBasicSalary(Convert.ToInt64(empno));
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
            totalSalary = basicSalary ;
        }

        // Return the combined total
        return totalSalary;
    }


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
    //           AND ead.AD_Code NOT IN ('000061','007234','008083','008143','009177','009178','009421','011934')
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


    public int Payrolldaycount(string salaryYear, string salaryMonth)
    {
        // Validate the inputs for the year and month
        if (salaryYear.Length != 4 || salaryMonth.Length != 2)
            throw new ArgumentException("Salary year must be 4 digits and salary month must be 2 digits.");

        int monthDays = 0;

        using (var _connection = DAL.GetConnection())
        {
            // Define the query with parameter placeholders
            string query = @"
        SELECT DAY(LAST_DAY(CONCAT(@SalaryYear, '-', @SalaryMonth, '-01'))) AS MonthDays
        LIMIT 1;";

            // Define parameters
            var parameters = new[]
            {
            new MySqlParameter("@SalaryYear", MySqlDbType.VarChar) { Value = salaryYear },
            new MySqlParameter("@SalaryMonth", MySqlDbType.VarChar) { Value = salaryMonth }
        };

            // Execute the query and convert the result to int
            var result = DAL.ExecuteScalar(_connection, CommandType.Text, query, parameters);
            if (result != null)
            {
                monthDays = Convert.ToInt32(result);
            }

            return monthDays;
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

}




