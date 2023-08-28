using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Web.UI;
using System.IO;



public partial class salary_vouchers : Page
{
    string _voucherID = "";
    string vouchertype = "";
    string city = "";
    string bankglcode = "";

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salary Vouchers Generation";
        DataRow dr = LCS.checkrights("003", "003", "007");page_id = "003003007";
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
    protected void buttonscheck()
    {
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;

        if (StateHelper.Insert == "1")
        {
            btnsave.Enabled = true;
        }
        if (StateHelper.Update == "1")
        {
            btnupdate.Enabled = true;
        }
        if (StateHelper.Delete == "1")
        {
            btndelete.Enabled = true;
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

        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    if (StateHelper.QueryCondition != null)
                    {
                        LCS.BindYearDropDown(ddlYear);
                        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
                        //Editmode.Value = "1";
                    }
                    else
                    {
                        LCS.BindYearDropDown(ddlYear);
                        LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
                        bindCombo(ddlcity);
                        //   Editmode.Value = "0";
                        reset();
                    }
                }
                buttonscheck();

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

    protected void reset()
    {

    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        StateHelper.QueryCondition = null;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void InsertCompleteData(DataTable dtonline, DataSet mainDataSet)
    {
        decimal bankamount = 0m;
        decimal cashamount = 0m;
        decimal salaryamount = 0m;
        decimal totalsalariesamount = 0m;

        var userIDLocal = StateHelper.userid;
        var workingDataLocal = StateHelper.workingdate.ToShortDateString();

        int rowcount = 1;

        /* Inserting data in head
         *             
         */
        DataRow _mainDataRow = mainDataSet.Tables["gl_voucher"].NewRow();



        _mainDataRow["VOUCHER_NO"] = _voucherID;
        _mainDataRow["VOUCHER_TYPE"] = vouchertype;
        _mainDataRow["VOUCHER_DATE"] = workingDataLocal;
        _mainDataRow["CHEQUE_NO"] = DBNull.Value;
        _mainDataRow["CHEQUE_DATE"] = DBNull.Value;
        _mainDataRow["PARTICULARS"] = "Salaries Voucher of " + ddlMonth.SelectedValue + " " + ddlYear.SelectedValue + ", " + ddlcity.SelectedItem.Text;
        _mainDataRow["CASH"] = "C";
        _mainDataRow["HOLD"] = "N";
        _mainDataRow["LOC_CODE"] = city;
        _mainDataRow["TAX"] = "MSV";
        _mainDataRow["SUPPORT"] = ddlMonth.SelectedValue + ddlYear.SelectedValue;
        _mainDataRow["PREPARE_BY"] = userIDLocal;
        _mainDataRow["PREPARE_DT"] = workingDataLocal;
        _mainDataRow["CHECK_BY"] = userIDLocal;
        _mainDataRow["CHECK_DT"] = workingDataLocal;
        _mainDataRow["VERIFY_BY"] = userIDLocal;
        _mainDataRow["VERIFY_DT"] = workingDataLocal;
        _mainDataRow["APPROVE_BY"] = userIDLocal;
        _mainDataRow["APPROVE_DT"] = workingDataLocal;
        _mainDataRow["createdby"] = userIDLocal;
        _mainDataRow["createddate"] = workingDataLocal;
        _mainDataRow["updatedby"] = userIDLocal;
        _mainDataRow["updateddate"] = workingDataLocal;
        _mainDataRow["posted"] = "P";

        mainDataSet.Tables["gl_voucher"].Rows.Add(_mainDataRow);


        /* 
         * Adding Data in Detail 
         */
        /* hard coding CostCenter :-( */

        foreach (DataRow dr in dtonline.Rows)
        {
            salaryamount = 0m;
            if (dr["recby"] == "C")
            {
                cashamount += Convert.ToDecimal(dr["netpay"]);
                salaryamount += Convert.ToDecimal(dr["netpay"]);
            }
            else
            {
                bankamount += Convert.ToDecimal(dr["netpay"]);
                salaryamount += Convert.ToDecimal(dr["netpay"]);
            }
            cashamount += Convert.ToDecimal(dr["cashpayment"]);
            salaryamount += Convert.ToDecimal(dr["cashpayment"]);
            totalsalariesamount += salaryamount;

            _mainDataRow = mainDataSet.Tables["gl_voucher_det"].NewRow();

            _mainDataRow["VOUCHER_NO"] = _voucherID;
            _mainDataRow["VOUCHER_TYPE"] = vouchertype;
            _mainDataRow["GLNATURE_OF_A_C"] = "";
            _mainDataRow["GLBROAD_CATEGORY"] = "";
            _mainDataRow["GLCONTROL_A_C"] = userIDLocal;
            _mainDataRow["GLSUB_CONTROL_A_C"] = workingDataLocal;
            _mainDataRow["GLSUBSIDARY_A_C"] = userIDLocal;
            _mainDataRow["CCREGION"] = @"\N";
            _mainDataRow["CCSUB_LOCATION"] = @"\N";
            _mainDataRow["CCSUBSIDARY"] = @"\N";
            _mainDataRow["S_NO"] = "";
            _mainDataRow["DEBIT"] = 0m;
            _mainDataRow["CREDIT"] = 0m;
            _mainDataRow["QUANTITY"] = 0;
            _mainDataRow["NARRATION"] = "Salary of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue;
            _mainDataRow["Entry_type"] = "M";


            ChartOfAccount _COA = new ChartOfAccount(dr["emp_glcode"].ToString());

            _mainDataRow["S_NO"] = rowcount.ToString("000");
            _mainDataRow["GLNATURE_OF_A_C"] = _COA.GLNATURE_OF_A_C;
            _mainDataRow["GLBROAD_CATEGORY"] = _COA.GLBROAD_CATEGORY;
            _mainDataRow["GLCONTROL_A_C"] = _COA.GLCONTROL_A_C;
            _mainDataRow["GLSUB_CONTROL_A_C"] = _COA.GLSUB_CONTROL_A_C;
            _mainDataRow["GLSUBSIDARY_A_C"] = _COA.GLSUBSIDARY_A_C;
            _mainDataRow["DEBIT"] = salaryamount;
            //_mainDataRow["CREDIT"] = 0;
            //_mainDataRow["QUANTITY"] = 0;

            mainDataSet.Tables["gl_voucher_det"].Rows.Add(_mainDataRow);
            rowcount++;
        }
        if (cashamount > 0)
        {
            DataRow __mainDataRow = mainDataSet.Tables["gl_voucher_det"].NewRow();

            __mainDataRow["S_NO"] = "";
            __mainDataRow["VOUCHER_NO"] = _voucherID;
            __mainDataRow["VOUCHER_TYPE"] = vouchertype;
            __mainDataRow["GLNATURE_OF_A_C"] = "";
            __mainDataRow["GLBROAD_CATEGORY"] = "";
            __mainDataRow["GLCONTROL_A_C"] = userIDLocal;
            __mainDataRow["GLSUB_CONTROL_A_C"] = workingDataLocal;
            __mainDataRow["GLSUBSIDARY_A_C"] = userIDLocal;

            __mainDataRow["CCREGION"] = @"\N";
            __mainDataRow["CCSUB_LOCATION"] = @"\N";
            __mainDataRow["CCSUBSIDARY"] = @"\N";

            __mainDataRow["DEBIT"] = 0m;
            __mainDataRow["CREDIT"] = 0m;
            __mainDataRow["QUANTITY"] = 0;
            __mainDataRow["NARRATION"] = "Cash Salaries of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue; ;
            __mainDataRow["Entry_type"] = "M";

            ChartOfAccount __COA = new ChartOfAccount("10101000000000");//Cash

            __mainDataRow["S_NO"] = rowcount.ToString("000");
            __mainDataRow["GLNATURE_OF_A_C"] = __COA.GLNATURE_OF_A_C;
            __mainDataRow["GLBROAD_CATEGORY"] = __COA.GLBROAD_CATEGORY;
            __mainDataRow["GLCONTROL_A_C"] = __COA.GLCONTROL_A_C;
            __mainDataRow["GLSUB_CONTROL_A_C"] = __COA.GLSUB_CONTROL_A_C;
            __mainDataRow["GLSUBSIDARY_A_C"] = __COA.GLSUBSIDARY_A_C;
            //__mainDataRow["DEBIT"] = 0;
            __mainDataRow["CREDIT"] = cashamount;
            //__mainDataRow["QUANTITY"] = 0;
            //__mainDataRow["NARRATION"] = "";

            mainDataSet.Tables["gl_voucher_det"].Rows.Add(__mainDataRow);
            rowcount++;
        }
        if (bankamount > 0)
        {
            DataRow __mainDataRow = mainDataSet.Tables["gl_voucher_det"].NewRow();

            __mainDataRow["S_NO"] = "";
            __mainDataRow["VOUCHER_NO"] = _voucherID;
            __mainDataRow["VOUCHER_TYPE"] = vouchertype;
            __mainDataRow["GLNATURE_OF_A_C"] = "";
            __mainDataRow["GLBROAD_CATEGORY"] = "";
            __mainDataRow["GLCONTROL_A_C"] = userIDLocal;
            __mainDataRow["GLSUB_CONTROL_A_C"] = workingDataLocal;
            __mainDataRow["GLSUBSIDARY_A_C"] = userIDLocal;

            __mainDataRow["CCREGION"] = @"\N";
            __mainDataRow["CCSUB_LOCATION"] = @"\N";
            __mainDataRow["CCSUBSIDARY"] = @"\N";

            __mainDataRow["DEBIT"] = 0m;
            __mainDataRow["CREDIT"] = 0m;
            __mainDataRow["QUANTITY"] = 0;
            __mainDataRow["NARRATION"] = "Bank Salaries of " + ddlMonth.SelectedItem.Text + " " + ddlYear.SelectedValue; ;
            __mainDataRow["Entry_type"] = "M";

            // ChartOfAccount __COA = new ChartOfAccount("10102000100000");//ABL Bank
            ChartOfAccount __COA = new ChartOfAccount(bankglcode);

            __mainDataRow["S_NO"] = rowcount.ToString("000");
            __mainDataRow["GLNATURE_OF_A_C"] = __COA.GLNATURE_OF_A_C;
            __mainDataRow["GLBROAD_CATEGORY"] = __COA.GLBROAD_CATEGORY;
            __mainDataRow["GLCONTROL_A_C"] = __COA.GLCONTROL_A_C;
            __mainDataRow["GLSUB_CONTROL_A_C"] = __COA.GLSUB_CONTROL_A_C;
            __mainDataRow["GLSUBSIDARY_A_C"] = __COA.GLSUBSIDARY_A_C;
            //__mainDataRow["DEBIT"] = 0;
            __mainDataRow["CREDIT"] = bankamount;
            //__mainDataRow["QUANTITY"] = 0;
            //__mainDataRow["NARRATION"] = "";

            mainDataSet.Tables["gl_voucher_det"].Rows.Add(__mainDataRow);
            rowcount++;
        }

        //_voucherID = (Convert.ToInt64(_voucherID) + 1).ToString();


    }
    private void copytoledger(DataSet mainDataSet)
    {
        foreach (DataRow dr in mainDataSet.Tables["gl_voucher"].Rows)
        {
            DataRow _mainDataRow = mainDataSet.Tables["gl_ledger"].NewRow();



            _mainDataRow["VOUCHER_NO"] = dr["VOUCHER_NO"];
            _mainDataRow["VOUCHER_TYPE"] = dr["VOUCHER_TYPE"];
            _mainDataRow["LOC_CODE"] = dr["LOC_CODE"];
            _mainDataRow["VOUCHER_DATE"] = dr["VOUCHER_DATE"];
            _mainDataRow["CHEQUE_NO"] = dr["CHEQUE_NO"];
            _mainDataRow["CHEQUE_DATE"] = dr["CHEQUE_DATE"];
            _mainDataRow["PARTICULARS"] = dr["PARTICULARS"];
            _mainDataRow["CASH"] = dr["CASH"];
            _mainDataRow["POSTED_BY"] = dr["PREPARE_BY"];
            _mainDataRow["POSTING_DATE"] = dr["PREPARE_DT"];
            _mainDataRow["TAX"] = dr["TAX"];
            _mainDataRow["SUPPORT"] = dr["SUPPORT"];
            _mainDataRow["PREPARE_BY"] = dr["PREPARE_BY"];
            _mainDataRow["PREPARE_DT"] = dr["PREPARE_DT"];
            _mainDataRow["CHECK_BY"] = dr["CHECK_BY"];
            _mainDataRow["CHECK_DT"] = dr["CHECK_DT"];
            _mainDataRow["VERIFY_BY"] = dr["VERIFY_BY"];
            _mainDataRow["VERIFY_DT"] = dr["VERIFY_DT"];
            _mainDataRow["APPROVE_BY"] = dr["APPROVE_BY"];
            _mainDataRow["APPROVE_DT"] = dr["APPROVE_DT"];
            _mainDataRow["createdby"] = dr["createdby"];
            _mainDataRow["createddate"] = dr["createddate"];
            _mainDataRow["updatedby"] = dr["updatedby"];
            _mainDataRow["updateddate"] = dr["updateddate"];

            mainDataSet.Tables["gl_ledger"].Rows.Add(_mainDataRow);

        }
        foreach (DataRow dr in mainDataSet.Tables["gl_voucher_det"].Rows)
        {
            DataRow _mainDataRow = mainDataSet.Tables["gl_ledger_det"].NewRow();

            /* 
             VOUCHER_NO, VOUCHER_TYPE, GLNATURE_OF_A_C, GLBROAD_CATEGORY, GLCONTROL_A_C, GLSUB_CONTROL_A_C, GLSUBSIDARY_A_C, CCREGION, CCSUB_LOCATION, CCSUBSIDARY, S_NO, DEBIT, CREDIT, QUANTITY, NARRATION, Entry_type* 
             */
            _mainDataRow["VOUCHER_NO"] = dr["VOUCHER_NO"];
            _mainDataRow["VOUCHER_TYPE"] = dr["VOUCHER_TYPE"];
            _mainDataRow["S_NO"] = dr["S_NO"];
            _mainDataRow["CCREGION"] = dr["CCREGION"];
            _mainDataRow["CCSUB_LOCATION"] = dr["CCSUB_LOCATION"];
            _mainDataRow["CCSUBSIDARY"] = dr["CCSUBSIDARY"];
            _mainDataRow["GLNATURE_OF_A_C"] = dr["GLNATURE_OF_A_C"];
            _mainDataRow["GLBROAD_CATEGORY"] = dr["GLBROAD_CATEGORY"];
            _mainDataRow["GLCONTROL_A_C"] = dr["GLCONTROL_A_C"];
            _mainDataRow["GLSUB_CONTROL_A_C"] = dr["GLSUB_CONTROL_A_C"];
            _mainDataRow["GLSUBSIDARY_A_C"] = dr["GLSUBSIDARY_A_C"];
            _mainDataRow["COST_TYPE"] = DBNull.Value;
            _mainDataRow["QUANTITY"] = dr["QUANTITY"];
            _mainDataRow["DEBIT"] = dr["DEBIT"];
            _mainDataRow["CREDIT"] = dr["CREDIT"];
            _mainDataRow["RECONCILED"] = DBNull.Value;
            _mainDataRow["NARRATION"] = dr["NARRATION"];
            _mainDataRow["BANK_CLEAR_DT"] = StateHelper.workingdate.ToShortDateString();

            mainDataSet.Tables["gl_ledger_det"].Rows.Add(_mainDataRow);


        }

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;

        string qry = "";
        string headFile = "";
        string detailFile = "";
        string leg_headFile = "";
        string leg_detailFile = "";
        try
        {
            DataTable dt = new DataTable();

            using (var con = DAL.GetConnection())
            {
                qry = @"SELECT he.EMP_NO,he.NAME FROM hr_employeepersonaldetail he WHERE he.P_CITY_CODE='" + ddlcity.SelectedValue + "' AND (he.emp_glcode IS NULL OR LENGTH(he.emp_glcode)=0)";
                dt = DAL.ExecuteDataTable(con, CommandType.Text, qry);
                if (dt != null && dt.Rows.Count > 0)
                {
                    throw new ArgumentException(dt.Rows[0][0].ToString() + " - " + dt.Rows[0][1].ToString() + "has not GLCode");
                }


                qry = @"SELECT hsh.Emp_No,he.NAME,hsh.NetPay,hsh.CashPayment,IFNULL(he1.Current_Flag,'C') recby,he.emp_glcode FROM hr_salaryprocessed_hdr hsh INNER JOIN hr_employeepersonaldetail he ON hsh.Emp_No = he.EMP_NO
                          INNER JOIN hr_employeesalarydetails he1 ON hsh.EMP_NO = he1.Emp_No  
                         WHERE hsh.Year=@year AND hsh.Month=@month AND he.P_CITY_CODE=@city AND he.emp_glcode IS NOT NULL";
                List<MySqlParameter> _params = new List<MySqlParameter>() { 
                    new MySqlParameter("@month",ddlMonth.SelectedValue),
                    new MySqlParameter("@city",ddlcity.SelectedValue),
                    new MySqlParameter("@year",ddlYear.SelectedValue)};
                dt = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

                if (dt != null)
                {
                    if (dt.Rows.Count <= 0)
                    {
                        throw new ArgumentException("No Data Found");
                    }
                }
                // _params.Clear();
                qry = "SELECT bank_glcode FROM hr_salarybanks WHERE city_id=@city limit 1";
                // _params.Add(new MySqlParameter("@city", ddlcity.SelectedValue));
                DataTable dt2 = DAL.ExecuteDataTable(con, CommandType.Text, qry, _params.ToArray());

                if (dt2 != null)
                {
                    if (dt2.Rows.Count <= 0)
                    {
                        throw new ArgumentException("Bank GL CODE not found for selected City");
                    }
                    else
                    {
                        bankglcode = dt2.Rows[0][0].ToString();
                    }
                }

            }


            // Start Insert Data
            using (var con = new MySqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Financial"].ConnectionString))
            {
                var result = DAL.ExecuteScalar(con, CommandType.Text, "SELECT VoucherID FROM gl_voucher_type where Description like 'pay%'");
                if (result != null)
                {
                    vouchertype = result.ToString();
                }
                else
                {
                    throw new ArgumentException("Voucher type not found");
                }

                result = DAL.ExecuteScalar(con, CommandType.Text, "SELECT gl.LOC_CODE FROM gl_location gl WHERE gl.DESCR LIKE '%" + ddlcity.SelectedItem.Text + "%' LIMIT 1");
                if (result != null)
                {
                    city = result.ToString();
                }
                else
                {
                    throw new ArgumentException("City not found in GL system");
                }
                var year = StateHelper.workingdate.Year;
                var month = StateHelper.workingdate.Month.ToString("00");
                _voucherID = LCS.GetID("gl_voucher", "VOUCHER_NO", "left(Voucher_no,6) = '" + year + month + "' ", con).Substring(6, 6);
                _voucherID = year + month + _voucherID;

                DataSet mainDataSet = LCS.GetDataTableSchema(con, "gl_voucher", "gl_voucher_det", "gl_ledger", "gl_ledger_det");

                InsertCompleteData(dt, mainDataSet);
                copytoledger(mainDataSet);
                //stopWatch.Stop();
                //var elapsedSeconds = stopWatch.ElapsedMilliseconds / 1000;
                //messeg += "Total Seconds for DataTable Creation : " + elapsedSeconds + " Seconds";
                //stopWatch.Restart();
                _transaction = con.BeginTransaction();

                qry = @"DELETE d FROM gl_voucher_det d INNER JOIN gl_voucher v ON d.voucher_no = v.voucher_no AND d.voucher_type=v.voucher_type WHERE v.LOC_CODE='" + city + "' AND v.support = '" + ddlMonth.SelectedValue + ddlYear.SelectedValue + "' AND v.VOUCHER_TYPE='" + vouchertype + "' AND TAX='MSV';DELETE FROM gl_voucher where LOC_CODE='" + city + "' AND voucher_type='" + vouchertype + "' AND support='" + ddlMonth.SelectedValue + ddlYear.SelectedValue + "' AND TAX='MSV';";
                qry = qry + @"DELETE d FROM gl_ledger_det d INNER JOIN gl_ledger v ON d.voucher_no = v.voucher_no AND d.voucher_type=v.voucher_type WHERE v.LOC_CODE='" + city + "' AND v.support = '" + ddlMonth.SelectedValue + ddlYear.SelectedValue + "' AND v.VOUCHER_TYPE='" + vouchertype + "' AND TAX='MSV';DELETE FROM gl_ledger where LOC_CODE='" + city + "' AND voucher_type='" + vouchertype + "' AND support='" + ddlMonth.SelectedValue + ddlYear.SelectedValue + "' AND TAX='MSV'";
                var rslt = DAL.ExecuteNonQuery(con, CommandType.Text, qry);



                headFile = mainDataSet.Tables["gl_voucher"].ConvertDtToCsv();
                detailFile = mainDataSet.Tables["gl_voucher_det"].ConvertDtToCsv();


                MySqlBulkLoader bcp1 = new MySqlBulkLoader(con);

                bcp1.TableName = "gl_voucher";
                bcp1.FieldTerminator = "\t";
                bcp1.LineTerminator = "\n";
                bcp1.FileName = headFile;
                bcp1.NumberOfLinesToSkip = 0;
                bcp1.Load();

                //elapsedSeconds = stopWatch.ElapsedMilliseconds / 1000;
                //messeg += "\nTotal Seconds for Inserting (" + (mainDataSet.Tables["gl_voucher"].Rows.Count + mainDataSet.Tables["gl_voucher_det"].Rows.Count) + "): " + elapsedSeconds + " Seconds";
                //message(messeg, false);

                bcp1.TableName = "gl_voucher_det";
                bcp1.FieldTerminator = "\t";
                bcp1.LineTerminator = "\n";
                bcp1.FileName = detailFile;
                bcp1.NumberOfLinesToSkip = 0;
                bcp1.Load();

                leg_headFile = mainDataSet.Tables["gl_ledger"].ConvertDtToCsv();
                leg_detailFile = mainDataSet.Tables["gl_ledger_det"].ConvertDtToCsv();

                bcp1.TableName = "gl_ledger";
                bcp1.FieldTerminator = "\t";
                bcp1.LineTerminator = "\n";
                bcp1.FileName = leg_headFile;
                bcp1.NumberOfLinesToSkip = 0;
                bcp1.Load();

                bcp1.TableName = "gl_ledger_det";
                bcp1.FieldTerminator = "\t";
                bcp1.LineTerminator = "\n";
                bcp1.FileName = leg_detailFile;
                bcp1.NumberOfLinesToSkip = 0;
                bcp1.Load();
                _transaction.Commit();

                message(mainDataSet.Tables[0].Rows.Count + " Vouchers Generated Successfully", false);
            }
        }
        catch (ArgumentException ex)
        {
            try
            {

                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                _transaction.Rollback();

            }
            catch (Exception exx)
            {

                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }
            
            message(ex.Message, true);
        }
        catch (Exception ex)
        {
            try
            {

                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                _transaction.Rollback();

            }
            catch (Exception exx)
            {

                ErrorLogger.LogError(exx);
                message("Error in Inserting Data.", true);
            }

            ErrorLogger.LogError(ex);
            message("Error in Inserting Data.", true);
        }

        finally
        {

            try
            {
                File.Delete(headFile);
                File.Delete(detailFile);
                File.Delete(leg_headFile);
                File.Delete(leg_detailFile);
            }
            catch (Exception ex)
            {
                ErrorLogger.LogError(ex);
                //DoNoThing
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
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddlcity.ID)
        {
            //dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_city  ");
            dt = LCS.GetCities(DAL.GetConnection(), "001", StateHelper.userid, true);
        }
        //if (dt == null)
        //{
        //    dt = new DataTable();
        //    dt.Columns.Add("col1");
        //    dt.Columns.Add("col2");
        //}
        //if (dt.Rows.Count != 0)
        //{
        //    dt.DefaultView.Sort = dt.Columns[1].ToString() + " asc";
        //}
        //DataRow row = dt.NewRow();
        //row[1] = "<- Please Select ->";
        //row[0] = "00";
        //dt.Rows.InsertAt(row, 0);

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }


}
