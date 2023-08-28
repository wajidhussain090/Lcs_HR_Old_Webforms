using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.IO;



public partial class Final_Settlement : System.Web.UI.Page
{
    DataSet Ds = new DataSet();
    DateTime salarydate = new DateTime();
    DataTable fuel_prices = new DataTable();
    DataTable dt_allowance_ded = new DataTable();
    DataTable commission_rate = new DataTable();
    DataTable dt = new DataTable();

    string qry = "";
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
    int fixed_extra_days_citywise = 0;



    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");

        title.Text = "Salary Check";


        DataRow dr = LCS.checkrights("004", "002", "005"); page_id = "004002005";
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
                    getdata();
                }
                else
                {

                    if (Request[txtEmployeeCode.UniqueID].Length > 0)
                    {
                        txtEmployeeCode.Text = Request[txtEmployeeCode.UniqueID];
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

    protected void getdata()
    {
        var workingDate = StateHelper.workingdate;
        txtEmployeeDescription.Enabled = true;
        data.Visible = false;



    }

    protected void btnreset_Click(object sender, EventArgs e)
    {

        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
       
        MySqlTransaction _transaction = null;
        try
        {
            int result = 0;
            using (var con = DAL.GetConnection())
            {
                validations(con);
                _loancode = Convert.ToInt32(LCS.GetID("hr_employeeloandeduction", "LDed_No"));

                //*** Getting Fuel Prices ***///
                qry = "SELECT TYPE, Price FROM hr_fuelprices order by code";
                //List<MySqlParameter> _params = new List<MySqlParameter>()
                //        {
                //            new MySqlParameter("@salarydate",salarydate),
                //            new MySqlParameter("@dept", DBNull.Value)
                //        };
                fuel_prices = DAL.ExecuteDataTable(con, CommandType.Text, qry);


                qry = "SELECT FullName, TYPE, Pct_Amount, Fix_Amount,exclude_absent FROM hr_allow_ded_details WHERE EmpWise_Flag = 'All'";
                dt_allowance_ded = DAL.ExecuteDataTable(con, CommandType.Text, qry);

                _transaction = con.BeginTransaction();
                for (int i = 0; i < 2; i++)
                {
                    string currentmonth = "";
                    int workingdays = 0;
                    if (i == 0)
                    {
                        currentmonth = hdnmonth1.Value;
                        workingdays = Convert.ToInt32(txtmonth1.Text);
                    }
                    else
                    {
                        currentmonth = hdnmonth2.Value;
                        workingdays = Convert.ToInt32(txtmonth2.Text);
                    }

                    if (workingdays > 0)
                    {
                        salarydate = new DateTime(int.Parse("2016"), int.Parse(currentmonth), DateTime.DaysInMonth(int.Parse("2016"), int.Parse(currentmonth)));
                        DeleteRecords(con, txtEmployeeCode.Text.Trim());
                        Ds = ProcessRecords(con, txtEmployeeCode.Text.Trim());
                        result += MasterDetailEntry(Ds, con);
                    }
                    else
                    {
                        throw new ArgumentException("No employee to process in ");
                    }


                }
                _transaction.Commit();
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
    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }



    protected void txtEmployeeDescription_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtEmployeeDescription.Text = result[0].Split('~')[1];
                            txtEmployeeCode.Text = result[1];
                            var rdate = DAL.ExecuteScalar(DAL.GetConnection(), CommandType.Text, "SELECT he.TerminationDate  FROM hr_employeeterminationdetails he WHERE he.Emp_No='" + txtEmployeeCode.Text.Trim() + "'").ToString();
                            if (!string.IsNullOrEmpty(rdate))
                            {
                                months.Visible = true;
                                var resigndate = Convert.ToDateTime(rdate);
                                hdnmonth1.Value = resigndate.Month.ToString();
                                hdnmonth2.Value = resigndate.AddMonths(1).Month.ToString();

                                txtresign.Text = resigndate.ToString("dd/MM/yyyy");
                                lblmonth1.InnerText = "Working Days of  " + resigndate.ToMonthName();
                                lblmonth2.InnerText = "Working Days of  " + resigndate.AddMonths(1).ToMonthName();
                            }

                            txtmonth1.Focus();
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
        txtEmployeeCode.Clear();
        txtEmployeeDescription.Clear();
        txtEmployeeDescription.Focus();
    }
    private int MasterDetailEntry(DataSet ds, MySqlConnection con)
    {

        List<string> csvFiles = new List<string>();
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
        return result;

    }
    private void DeleteRecords(MySqlConnection con, string dept)
    {
//        string query = @"DELETE FROM hr_salaryprocessed_dtl WHERE emp_no IN 
//(SELECT he.Emp_No  FROM hr_employeedepartmentdetails he WHERE he.DeptCode=@dept AND he.ToDate IS NULL) AND YEAR=@year AND MONTH=@month";


//        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept));

//        query = " DELETE h FROM  hr_salaryprocessed_hdr h WHERE  emp_no IN (SELECT he.Emp_No  FROM hr_employeedepartmentdetails he WHERE he.DeptCode=@dept AND he.ToDate IS NULL) AND h.year = @year AND h.month = @month";
//        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@month", int.Parse(ddlMonth.SelectedValue)), new MySqlParameter("@year", int.Parse(ddlYear.SelectedValue)), new MySqlParameter("@dept", dept));

//        query = @"DELETE a FROM hr_employeeloandeduction a INNER JOIN hr_employeedepartmentdetails b ON a.emp_no=b.emp_no
//                  WHERE b.deptcode = @dept AND @salarydate BETWEEN b.fromdate AND IFNULL(b.todate,'2099-08-28') AND a.comments=@comments ";

//        DAL.ExecuteNonQuery(con, CommandType.Text, query, new MySqlParameter("@salarydate", salarydate), new MySqlParameter("@comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue), new MySqlParameter("@dept", dept));

    }
    private DataSet ProcessRecords(MySqlConnection con, string emp )
    {

        Ds = LCS.GetDataTableSchema(con, "hr_salaryprocessed_hdr", "hr_salaryprocessed_dtl");

            deduction = 0;
            var emp_no = emp.ToString();

            ProcessSalary(con, emp_no);
            extras(con, emp_no);
            ProcessPartTime(con, emp_no);
            allowance_deduction(con, emp_no);
            ProcessLoan(con, emp_no);
            ProcessAdvanceSalary(con, emp_no);
            Process_penalty_fine(con, emp_no);
            ProcessCommission(con, emp_no);
            ProcessFuel(con, emp_no);
            getgrosspay();

            var CurrentFlag = "Cash";



            DataRow row = Ds.Tables[0].NewRow();

           // row["Year"] = ddlYear.SelectedValue;
          //  row["Month"] = ddlMonth.SelectedValue;
            row["Emp_No"] = emp_no;
         //   row["Dept"] = Department;
            row["SalaryProcessedDate"] = DateTime.Now;
            row["BasicSalary"] = basicsalary;
            row["WorkedDays"] = workeddays;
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
            row["Fuel_pday"] = fuelperday;
            row["Fuel_days"] = fueldays;
            row["Fuel_Amount"] = fuelamount;
            row["CommAmount"] = commamount;
            row["Allowances"] = allowance;
            row["Deductions"] = deduction;
            row["Loan"] = loan;
            row["Loan_balance"] = loan_balance;
            row["Advance"] = Advance_salary;
            row["Tax"] = tax;
            row["GrossPay"] = grosspay;
            row["Total_Deduction"] = total_deductions;
            row["NetPay"] = Math.Round(grosspay - total_deductions);
            row["CashPayment"] = cashamount;
            row["amount_bank"] = Math.Round(Amount_bank);
            row["amount_cash"] = Math.Round(amount_cash);
            row["Payment_mode"] = CurrentFlag;
         //   row["Comments"] = "Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue;
            row["CreatedBy"] = StateHelper.userid;
            row["Created_Date"] = DateTime.Now;
            row["UpdatedBy"] = StateHelper.userid;
            row["Updated_Date"] = DateTime.Now;

            Ds.Tables[0].Rows.Add(row);

            //      }

            // }
            //else
            //{
            //    throw new ArgumentException("Employee No. " + emp_no + "  record not found in PayStructure.");
            //}
        
        return Ds;
    }
    private bool ProcessSalary(MySqlConnection con, string emp_no)
    {
        basicsalary = 0;
        cashamount = 0;

        basicsalary = LCS.GetCurrentSalary(con, emp_no, salarydate, out tax_deduct_on, out paymentmode);
        if (basicsalary > 0)
        {
            cashamount = 0;
            return true;
        }
        return false;
    }
    private bool ProcessCommission(MySqlConnection con, string emp_no)
    {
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
//                    row["Year"] = ddlYear.SelectedValue;
//                    row["Month"] = ddlMonth.SelectedValue;
//                    row["Emp_No"] = emp_no;
//                    row["type"] = "A";
//                    row["Deduction_Type"] = @"\N";
//                    row["Description"] = crow["CommType"].ToString() == "D" ? "Stickers-Domestic" : "Stickers-Local";
//                    row["Amount"] = Convert.ToDecimal(crow["Amount"]);
//                    Ds.Tables[1].Rows.Add(row);
//                }
//            }
//        }


//        qry = @"SELECT IFNULL(SUM(DOM_CASH),0) DOM_CASH,
//                  IFNULL(SUM(DOM_CREDIT),0) DOM_CREDIT,
//                  IFNULL(SUM(LOCAL_CASH),0) LOCAL_CASH,
//                  IFNULL(SUM(LOCAL_CREDIT),0) LOCAL_CREDIT,
//                  IFNULL(SUM(LOCAL_DLD),0)LOCAL_DLD,
//                  IFNULL(SUM(PMCL),0)PMCL,
//                  IFNULL(SUM(INTL),0)INTL,
//                  IFNULL(SUM(PORTER),0)PORTER,
//                  IFNULL(SUM(COD),0)COD FROM hr_commissionprocess WHERE YEAR=@year AND MONTH=@month AND emp_no=@emp_no ";

//        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
//        if (dt != null)
//        {
//            if (dt.Rows.Count > 0)
//            {
//                dom_cash = Convert.ToInt32(dt.Rows[0]["DOM_CASH"]);
//                dom_credit = Convert.ToInt32(dt.Rows[0]["DOM_CREDIT"]);
//                local_cash = Convert.ToInt32(dt.Rows[0]["LOCAL_CASH"]);
//                local_credit = Convert.ToInt32(dt.Rows[0]["LOCAL_CREDIT"]);
//                dld = Convert.ToInt32(dt.Rows[0]["LOCAL_DLD"]);
//                pmcl = Convert.ToInt32(dt.Rows[0]["PMCL"]);
//                INTL = Convert.ToInt32(dt.Rows[0]["INTL"]);
//                porter = Convert.ToInt32(dt.Rows[0]["PORTER"]);
//                cod = Convert.ToInt32(dt.Rows[0]["COD"]);

//                if (porter > 0 && porter < 5000)
//                {
//                    porter = 5000;
//                }

//                if (dom_cash > 0 || dom_credit > 0 || local_cash > 0 || local_credit > 0 || dld > 0 || pmcl > 0 || INTL > 0 || porter > 0 || cod > 0)
//                {
//                    commamount += dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"]);
//                    commamount += dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"]);
//                    commamount += local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"]);
//                    commamount += local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"]);
//                    commamount += dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"]);
//                    commamount += pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"]);
//                    commamount += INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"]);
//                    commamount += porter;
//                    commamount += cod;

//                    for (int i = 0; i < 9; i++)
//                    {

//                        DataRow row = Ds.Tables[1].NewRow();

//                        row["Year"] = ddlYear.SelectedValue;
//                        row["Month"] = ddlMonth.SelectedValue;
//                        row["Emp_No"] = emp_no;
//                        row["type"] = "A";
//                        row["Deduction_Type"] = @"\N";

//                        if (i == 0 && (dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"])) > 0)
//                        {
//                            row["Description"] = "Domestic Cash";
//                            row["Amount"] = dom_cash * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Cash"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 1 && (dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"])) > 0)
//                        {
//                            row["Description"] = "Domestic Credit";
//                            row["Amount"] = dom_credit * Convert.ToDecimal(commission_rate.Rows[0]["DOM_Credit"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 2 && (local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"])) > 0)
//                        {
//                            row["Description"] = "Local Cash";
//                            row["Amount"] = local_cash * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Cash"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 3 && (local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"])) > 0)
//                        {
//                            row["Description"] = "Local Credit";
//                            row["Amount"] = local_credit * Convert.ToDecimal(commission_rate.Rows[0]["LCL_Credit"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 4 && (dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"])) > 0)
//                        {
//                            row["Description"] = "DLD";
//                            row["Amount"] = dld * Convert.ToDecimal(commission_rate.Rows[0]["LCL_DLD"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 5 && (pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"])) > 0)
//                        {
//                            row["Description"] = "PMCL";
//                            row["Amount"] = pmcl * Convert.ToDecimal(commission_rate.Rows[0]["PMCL"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 6 && (INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"])) > 0)
//                        {
//                            row["Description"] = "INTL";
//                            row["Amount"] = INTL * Convert.ToDecimal(commission_rate.Rows[0]["INTL"]);
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 7 && porter > 0)
//                        {
//                            row["Description"] = "Porter";
//                            row["Amount"] = porter;
//                            Ds.Tables[1].Rows.Add(row);
//                        }
//                        else if (i == 8 && cod > 0)
//                        {
//                            row["Description"] = "COD";
//                            row["Amount"] = cod;
//                            Ds.Tables[1].Rows.Add(row);
//                        }


//                    }
//                }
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
       return true;

    }
    private bool ProcessFuel(MySqlConnection con, string emp_no)
    {
        decimal fperday = 0;
        decimal famount = 0;
        fuelperday = 0;
        fuelamount = 0;
        extra_fuel_amt = 0;

        qry = "SELECT Fcode, Emp_No, Fuel_Pday, Fuel_mode FROM hr_employeefueldetails  WHERE FromDate<=@salarydate AND emp_no=@emp_no ORDER BY CODE DESC LIMIT 1 ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate),
                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    famount = 0;
                    fperday = Convert.ToDecimal(dr["Fuel_Pday"]);
                    DataRow[] _dr = fuel_prices.Select("type='" + dr["Fcode"] + "'");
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
                    }

                    if (dr["Fuel_mode"].ToString() == "PD")
                    {
                        fuelperday += fperday;
                        fuelamount += (fueldays * fperday) * famount;
                    }
                    else if (dr["Fuel_mode"].ToString() == "FL")
                    {
                        fperday = fperday / totalfueldays;
                        fuelperday += fperday;
                        fuelamount += (fueldays * fperday) * famount;
                    }
                    else
                    {
                        try
                        {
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
                extra_fuel = extra_fuel + (extra_days * fperday);
                extra_fuel_amt = extra_fuel * famount;
            }
            else if (extra_fuel > 0)
            {
                DataRow[] _dr = fuel_prices.Select("type='002'");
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
                }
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



        #region Fixed Extras
        //** Calculation for Fixed Extras
        //qry = "SELECT IFNULL(SUM(Amount),0) Amount FROM hr_employee_extras_fixed WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC";
        qry = "SELECT IFNULL(SUM(Amount),0) Amount FROM hr_employee_extras_fixed WHERE emp_no = @emp_no AND FromDate <= @salarydate ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate),
                        };

        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                extra_amount += Convert.ToDecimal(dt.Rows[0]["Amount"]);
                if ((absents + Rule_absents) > 0)
                {
                    var noofabsents = absents + Rule_absents;
                    var perday = Convert.ToDecimal(dt.Rows[0]["Amount"]) / 30;
                    deduction += noofabsents * perday;

                    DataRow row = Ds.Tables[1].NewRow();

                 //   row["Year"] = ddlYear.SelectedValue;
                  //  row["Month"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Extras Absent(s) Deduction: ";
                    row["Amount"] = noofabsents * perday;
                    row["type"] = "D";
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
        #region Monthly Extras
        qry = "SELECT emp_no,extra_type, SUM(VALUE) amt FROM hr_employeeextras WHERE emp_no=@emp_no AND YEAR=@year AND MONTH=@month GROUP BY emp_no,YEAR,MONTH,extra_type";

        _params.Add(new MySqlParameter("@emp_no", emp_no));
        _params.Add(new MySqlParameter("@salarydate", salarydate));
       // _params.Add(new MySqlParameter("@year", ddlYear.SelectedValue));
       // _params.Add(new MySqlParameter("@month", ddlMonth.SelectedValue));

        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["extra_type"].ToString() == "H")
                    {
                        extra_hours += Convert.ToDecimal(dr["amt"]);
                    }
                    if (dr["extra_type"].ToString() == "D")
                    {
                        extra_days += Convert.ToDecimal(dr["amt"]);
                    }
                    if (dr["extra_type"].ToString() == "F")
                    {
                        extra_fuel += Convert.ToDecimal(dr["amt"]);
                    }
                    if (dr["extra_type"].ToString() == "A")
                    {
                        extra_amount += Convert.ToDecimal(dr["amt"]);
                    }
                }
                _params.Clear();
        #endregion
                qry = "SELECT Start_Time, End_Time FROM hr_shiftdetails WHERE CODE= (SELECT shiftcode FROM hr_employeeshifttimings WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC)";

                _params.Add(new MySqlParameter("@emp_no", emp_no));
                _params.Add(new MySqlParameter("@salarydate", salarydate));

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
                        throw new ArgumentException("Shift not define for Emp_no " + emp_no);
                    }
                }
                else
                {
                    throw new ArgumentException("Shift not define for Emp_no " + emp_no);
                }
            }
        }
        else
        {
        }
    }
    private void ProcessPartTime(MySqlConnection con, string emp_no)
    {
        PartTime = 0;
        qry = "SELECT Amount FROM hr_employee_parttime WHERE emp_no = @emp_no AND @salarydate BETWEEN fromdate AND IFNULL(todate,'2099-08-28') ORDER BY CODE DESC";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate),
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

                 //   row["Year"] = ddlYear.SelectedValue;
                 //   row["Month"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Partime Absent(s) Deduction: ";
                    row["Amount"] = noofabsents * perday;
                    row["type"] = "D";
                    row["Deduction_Type"] = "PA";
                    Ds.Tables[1].Rows.Add(row);
                }
                else
                {
                    deduction += 0;
                }
            }
        }
    }
    private void allowance_deduction(MySqlConnection con, string emp_no)
    {
        decimal percent_amt = 0;
        decimal allowance_deduction_amount = 0;
        allowance = 0;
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
                        if (dr["exclude_absent"].ToString() == "Y")
                        {
                            if ((absents + Rule_absents) > 0)
                            {
                                decimal dedcount = 0;
                                decimal percount = allowance_deduction_amount / 4;
                                if ((absents + Rule_absents) == 1) dedcount = percount * 1;
                                else if ((absents + Rule_absents) == 2) dedcount = percount * 2;
                                else if ((absents + Rule_absents) == 3) dedcount = percount * 3;
                                else dedcount = allowance_deduction_amount;

                                deduction += dedcount;

                                DataRow rrow = Ds.Tables[1].NewRow();

                            //    rrow["Year"] = ddlYear.SelectedValue;
                             //   rrow["Month"] = ddlMonth.SelectedValue;
                                rrow["Emp_No"] = emp_no;
                                rrow["Description"] = "Allowance Absent(s) Deduction: ";
                                rrow["Amount"] = dedcount;
                                rrow["type"] = "D";
                                rrow["Deduction_Type"] = "AD";
                                Ds.Tables[1].Rows.Add(rrow);
                            }
                            else
                            {
                                deduction += 0;
                            }
                        }

                    }
                    if (dr["Type"].ToString() == "D")
                    {
                        deduction += allowance_deduction_amount;
                    }
                    DataRow row = Ds.Tables[1].NewRow();
                  //  row["Year"] = ddlYear.SelectedValue;
                 //   row["Month"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["type"] = dr["Type"].ToString() == "A" ? "A" : "D";
                    row["Description"] = (dr["Type"].ToString() == "A" ? "Allowance: " : "Deduction: ") + dr["FullName"].ToString();
                    row["Amount"] = allowance_deduction_amount;
                    row["Deduction_Type"] = "AD";
                    Ds.Tables[1].Rows.Add(row);
                }
            }
        }
        allowance_deduction_amount = 0;
        qry = "SELECT b.fullname, Emp_No, b.type, b.Pct_Amount, b.Fix_Amount,b.exclude_absent FROM hr_employeead_details a INNER JOIN hr_allow_ded_details b ON a.ad_code = b.code WHERE emp_no=@emp_no AND @salarydate BETWEEN EffectiveFrom AND IFNULL(EffectiveTo,'2099-08-28') ORDER BY b.code";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate),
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
                        if (dr["exclude_absent"].ToString() == "Y")
                        {
                            if ((absents + Rule_absents) > 0)
                            {
                                decimal dedcount = 0;
                                decimal percount = allowance_deduction_amount / 4;
                                if ((absents + Rule_absents) == 1) dedcount = percount * 1;
                                else if ((absents + Rule_absents) == 2) dedcount = percount * 2;
                                else if ((absents + Rule_absents) == 3) dedcount = percount * 3;
                                else dedcount = allowance_deduction_amount;

                                deduction += dedcount;

                                DataRow rrow = Ds.Tables[1].NewRow();

                             //   rrow["Year"] = ddlYear.SelectedValue;
                             //   rrow["Month"] = ddlMonth.SelectedValue;
                                rrow["Emp_No"] = emp_no;
                                rrow["Description"] = "Allowance Absent(s) Deduction: ";
                                rrow["Amount"] = dedcount;
                                rrow["type"] = "D";
                                rrow["Deduction_Type"] = "AD";
                                Ds.Tables[1].Rows.Add(rrow);
                            }
                            else
                            {
                                deduction += 0;
                            }
                        }

                    }
                    if (dr["Type"].ToString() == "D")
                    {
                        deduction += allowance_deduction_amount;
                    }
                    DataRow row = Ds.Tables[1].NewRow();
                 //   row["Year"] = ddlYear.SelectedValue;
                 //   row["Month"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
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

        qry = "SELECT LD_No, Emp_No, loancode, l.fullname, DisbursedDate, DisbursedAmount, DeductionInstallments, DeductionStartDate, (SELECT IFNULL(SUM(DeductionAmount),0) paid  FROM hr_employeeloandeduction b WHERE b.emp_no=a.Emp_No AND b.ld_no=a.LD_No ) paid FROM hr_employeeloandisbursed a INNER JOIN hr_loantypes l ON a.LoanCode=l.Code where a.emp_no=@emp_no  AND a.DeductionStartDate <= @salarydate ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                            new MySqlParameter("@salarydate",salarydate),
                            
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
                      //  _params.Add(new MySqlParameter("@Comments", "From Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue));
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
                         //   new MySqlParameter("@year",ddlYear.SelectedValue),
                         //   new MySqlParameter("@month",ddlMonth.SelectedValue),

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
        qry = "SELECT hpf.amount,hpf.Remarks,hpf.Type  FROM hr_penalty_fine hpf WHERE MONTH(hpf.FineDate) = @month AND YEAR(hpf.FineDate) = @year and hpf.code = @emp_no";
        List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@emp_no",emp_no),
                         //   new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue)),
                         //   new MySqlParameter("@month",int.Parse(ddlMonth.SelectedValue)),

                        };
        dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());
        if (dt != null)
        {
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    deduction += Convert.ToDecimal(dr["amount"]);
                    DataRow row = Ds.Tables[1].NewRow();

                 //   row["Year"] = ddlYear.SelectedValue;
                //    row["Month"] = ddlMonth.SelectedValue;
                    row["Emp_No"] = emp_no;
                    row["Description"] = "Penalty/Fine: " + dr["Remarks"];
                    row["Amount"] = Convert.ToDecimal(dr["amount"]);
                    row["type"] = "D";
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
    private decimal getgrosspay()
    {
        grosspay = 0;
        total_deductions = 0;
        decimal perday = 0;
        decimal perhour = 0;

        perday = (basicsalary + cashamount) / 30;
        perhour = perday / Convert.ToDecimal(shifthours.TotalHours == 0 ? 8 : shifthours.TotalHours);

        //Getting Extra Days salaries City wise
        if (fixed_extra_days_citywise > 0)
        {
            extra_days += fixed_extra_days_citywise;
        }

        // Calculate Extras
        extra_days_amt = perday * extra_days;
        extra_hours_amt = perhour * extra_hours;

        // ** change by Faheem on 1-3-2016
        // currentsalary = (30 - (absents + Rule_absents)) * perday;
        currentsalary = basicsalary + cashamount;
        absentamount = (absents + Rule_absents) * perday;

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


        //**** Calculate Total Deductions ****/
        total_deductions += absentamount;
        total_deductions += deduction;
        total_deductions += loan;
        total_deductions += Advance_salary;
        total_deductions += tax;

        //**** Calculation of Bank and Cash amount.
        Amount_bank = 0;
        amount_cash = 0;
        var monthly_deduction = absentamount + deduction + loan + Advance_salary;
        decimal deductionfrom = 0m;

        if (paymentmode != "C")
        {
            if (tax_deduct_on > 0)
            {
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
                }

            }
            else
            {
                Amount_bank = grosspay - total_deductions;
            }

        }
        else
        {
            amount_cash = grosspay - total_deductions;

        }






        //if (paymentmode != "C")
        //{
        //    Amount_bank = basicsalary - tax;
        //    if (cashamount == 0)
        //    {
        //        deductionfrom = Amount_bank; 
        //    }
        //    else
        //    {
        //        deductionfrom = cashamount; 
        //    }
        //}
        //else
        //{
        //    deductionfrom = basicsalary;
        //}


        //if (monthly_deduction >=deductionfrom )
        //{
        //    monthly_deduction = monthly_deduction - deductionfrom;
        //    amount_cash = 0;
        //    if (monthly_deduction > 0)
        //    {
        //        Amount_bank = Amount_bank - monthly_deduction; 
        //    }
        //}
        //else
        //{
        //    amount_cash = deductionfrom - monthly_deduction;
        //}



        return grosspay;

    }
    private void fetchsettlement()
    {
        try
        {
            bool employeeSelected = false;
            string criteria = "''";
            StringBuilder sqlQuery = new StringBuilder();
            sqlQuery.Append(@"   
SELECT he.EMP_NO,he.NAME,he.F_NAME,he.EMP_STATUS,he.dual_job_approve,he.generate_salary  FROM hr_employeepersonaldetail he WHERE he.EMP_NO=@emp_no;
SELECT hd.FullName Department,DATE_FORMAT(he.FromDate,'%d/%m/%Y') FromDate,DATE_FORMAT(he.ToDate,'%d/%m/%Y')ToDate  FROM hr_employeedepartmentdetails he INNER JOIN hr_department hd ON he.DeptCode = hd.Code WHERE he.Emp_No=@emp_no;
SELECT hs.Name shift,DATE_FORMAT( he.FromDate,'%d/%m/%Y')FromDate,DATE_FORMAT(he.ToDate,'%d/%m/%Y' )ToDate FROM hr_employeeshifttimings he INNER JOIN hr_shiftdetails hs ON he.ShiftCode = hs.Code WHERE he.Emp_No=@emp_no;
SELECT he.SalaryAmount, DATE_FORMAT( he.EffectiveFrom,'%d/%m/%Y')EffectiveFrom, DATE_FORMAT(he.EffectiveTo,'%d/%m/%Y' )EffectiveTo, he.IncrementAmount, he.Current_Flag, he.AmtCash  FROM hr_employeesalarydetails he WHERE he.Emp_No=@emp_no;
SELECT he.Year, he.Month, he.Absents, he.ruleAbsents, he.adjustmentAbsent, he.adjustmentRAbsent  FROM hr_employeeattendanceprocess he WHERE he.emp_no=@emp_no ORDER BY he.Year desc,he.Month DESC LIMIT 3;
SELECT *,IFNULL(CONVERT(hss.Created_Date,char),'N/A') payslip   FROM hr_salaryprocessed_hdr hsh LEFT JOIN hr_salaryvouchers_status hss ON hsh.SalaryYear = hss.Salaryyear AND hsh.SalaryMonth = hss.Salarymonth AND hsh.Emp_No = hss.emp_no WHERE hsh.Emp_No=@emp_no ORDER BY hsh.SalaryYear Desc,hsh.SalaryMonth DESC LIMIT 3;
");
            List<MySqlParameter> _parameters = new List<MySqlParameter>();

            if (!string.IsNullOrEmpty(txtEmployeeDescription.Text))
            {
                if (LCS.CheckEmployeeExistenceInactive(txtEmployeeDescription.Text.Trim(), txtEmployeeCode.Text.Trim()))
                {
                    employeeSelected = true;
                }
            }

            if (employeeSelected)
            {
                _parameters.Add(new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()));

            }
            DataSet _fetchedData = DAL.ExecuteDataset(DAL.GetConnection(), CommandType.Text, sqlQuery.ToString(), _parameters.ToArray());

            if (_fetchedData != null)
            {
                data.Visible = true;
                dg1.DataSource = _fetchedData.Tables[0];
                dg1.DataBind();
                dg2.DataSource = _fetchedData.Tables[1];
                dg2.DataBind();
                dg3.DataSource = _fetchedData.Tables[2];
                dg3.DataBind();
                dg4.DataSource = _fetchedData.Tables[3];
                dg4.DataBind();
                dg5.DataSource = _fetchedData.Tables[4];
                dg5.DataBind();
                dg6.DataSource = _fetchedData.Tables[5];
                dg6.DataBind();
                //if(_fetchedData.Rows.Count == 0)
                //{
                //    throw new ArgumentException("No records found.");
                //}
            }
            else
            {
                throw new ArgumentException("No records found.");
            }






        }
        catch (ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred ", true);
        }
    }
    protected void validations(MySqlConnection con)
    {
        if (string.IsNullOrEmpty(txtmonth1.Text))
        {
            txtmonth1.Text = "0";
        }
        if (string.IsNullOrEmpty(txtmonth2.Text))
        {
            txtmonth2.Text = "0";
        }

        //DataTable dt = new DataTable();
        //string query = @"SELECT ed.Emp_No, DeptCode FROM hr_employeedepartmentdetails ed INNER JOIN hr_employeepersonaldetail he ON ed.Emp_No = he.EMP_NO " +
        //                " INNER JOIN hr_advance_salary has ON he.EMP_NO = has.emp_no WHERE he.emp_status <> 'I' AND has.Year=" + ddlYear.SelectedValue + " AND has.Month='" + ddlMonth.SelectedValue + "' AND has.status<>'A'" +
        //                " AND deptcode = '" + department + "' AND @salarydate  BETWEEN fromdate AND IFNULL(todate,'2099-08-28')";
        //List<MySqlParameter> para = new List<MySqlParameter>()
        //                {
        //                    new MySqlParameter("@salarydate",salarydate),
        //                };
        //dt = DAL.ExecuteDataTable(con, CommandType.Text, query, para.ToArray());
        //if (dt != null && dt.Rows.Count > 0)
        //{
        //    throw new ArgumentException("Pending advance salaries found.");
        //}
        
    }
}
