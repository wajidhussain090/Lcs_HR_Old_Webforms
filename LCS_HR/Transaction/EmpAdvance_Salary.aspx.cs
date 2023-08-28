using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.IO;

public partial class Advance_Salary : Page
{
    string page_id = "";
    private List<BulkInsertionEmpAdvanceSalaryRecords> EmpAdvanceSalaryList = new List<BulkInsertionEmpAdvanceSalaryRecords>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Advance Salary";
        DataRow dr = LCS.checkrights("003", "006", "004");page_id = "003006004";
        if (dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();


        }
        else
        {
            Response.Redirect("~/home.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for (int i = 0; i < coulm; i++)
        {
            if (dg1.Columns[i].HeaderText != "")
            {
                DataRow dr = dt.NewRow();
                dr[0] = dg1.Columns[i].HeaderText;
                dr[1] = dg1.Columns[i].SortExpression;
                dt.Rows.Add(dr);
            }
        }
        ddlsearch.DataSource = dt;
        ddlsearch.DataTextField = "text";
        ddlsearch.DataValueField = "value";
        ddlsearch.DataBind();

    }
    protected void btnSearch_click(object sender, EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if (ddlsearch.SelectedItem.Text != "All")
            {

                if (dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(", dv.Table.Columns[ddlsearch.SelectedValue], ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
                    dv.RowFilter = sb.ToString();
                }
                else
                {
                    dv.RowFilter = ddlsearch.SelectedValue + "  like '%" + txtsearch.Text.Trim() + "%'";
                }
            }
            else
            {
                sb.Append(" 1=1 and( ");
                int counter = 1;
                foreach(DataColumn col in dv.Table.Columns)
                {
                    if(counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(",col.ColumnName,", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
                    counter++;
                }
                sb.Append(" )");
                dv.RowFilter = sb.ToString();
            }
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dv.ToTable();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }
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
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if (Editmode.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if (StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if (StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
    }
    private void RegisterPostBackControl()
    {
        foreach (RepeaterItem row in BDExtraRepeater.Items)
        {
            Button download = row.FindControl("btnDownload") as Button;
            ScriptManager.GetCurrent(this).RegisterPostBackControl(download);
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
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();
                 /*   trUploader.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "149" || StateHelper.userid == "148" ? true : false;
                    btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "149" || StateHelper.userid == "148" ? true : false;*/
                    btnBulkDelete.Visible = StateHelper.userid == "135" || StateHelper.userid == "125" || StateHelper.userid == "112" ? true : false;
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
    private static DataTable GetGridData(MySqlConnection con)
    {
        DataTable dt = DAL.ExecuteDataTable(con,CommandType.Text, @"
                   SELECT
                   e.Code,
                   e.emp_no,
                     emp.name emp_Name,
                   e.month,
                   e.year,
                   e.amount,
                     CASE STATUS
                     WHEN 'P' then 'Pending'
                     WHEN 'R' then 'Rejected'
                     WHEN 'A' then 'Approved'
                     end status,
                     u.UserName
                   FROM
                     hr_advance_salary e
                     INNER JOIN hr_employeepersonaldetail emp ON e.emp_no = emp.emp_no
                     INNER JOIN lcs_user_location lul ON lul.city_code= emp.P_CITY_CODE 
inner JOIN `lcs_users` u ON u.UserID = e.CreatedBy
WHERE lul.userid='" + StateHelper.userid + "' ORDER BY e.Code DESC");
        return dt;
    }
    protected void getdata()
    {
        try
        {

            LCS.BindYearDropDown(ddlYear);
            LCS.BindMonthDropDown(ddlMonth, StateHelper.workingdate.Month);
            Editmode.Value = "0";
            txtcode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Enabled = true;
            ddlMonth.Enabled = true;
            ddlYear.Enabled = true;
            txtEmployeeDescription.Text = "";
            txtamount.Clear();
            txtbasicsalary.Clear();
            txtnetsalary.Clear();



            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.PageIndex = 0;
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if (dt.Rows[0][0].ToString() == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                Session[page_id] = dt;

            }
        }
        catch
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton _code = sender as LinkButton;
            Label emp_no = (Label)_code.FindControl("lblemp_no");
            Label emp_name = (Label)_code.FindControl("lblEmployeeName");
            Label month = (Label)_code.FindControl("lblmonth");
            Label year = (Label)_code.FindControl("lblyear");
            Label amount = (Label)_code.FindControl("lblextravalue");
            Label status = (Label)_code.FindControl("lblstatus");
            GLService service = new GLService();
            var serviceResult = service.EmployeeBasicAndNetSalary(emp_name.Text.Trim(), emp_no.Text.Trim(),DateTime.Now.ToString());
            if (serviceResult != "0")
            {
                //return cursalary + "~" + netsalary
                var splitedValue = serviceResult.Split('~');
                if (splitedValue.Length == 2)
                {
                    txtbasicsalary.Text = splitedValue[0];
                    txtnetsalary.Text = splitedValue[1];
                }
                else
                {
                    txtbasicsalary.Text = "";
                    txtnetsalary.Text = "";

                }

            }

            txtcode.Text = _code.Text.Trim();
            txtEmployeeCode.Text = emp_no.Text.Trim();
            txtEmployeeDescription.Text = emp_name.Text.Trim();
            ddlYear.SelectedValue = year.Text.Trim();
            LCS.BindMonthDropDown(ddlMonth);
            ddlMonth.SelectedValue = month.Text.Trim();
            txtamount.Text = amount.Text.Trim();
            txtEmployeeDescription.Enabled = false;
            ddlYear.Enabled = false;
            ddlMonth.Enabled = false;

            if (status.Text != "Pending")
            {
                btnsave.Enabled = false;
                btnupdate.Enabled = false;
                btndelete.Enabled = false;
            }
          
            else
            {
                buttonscheck();
            }
            if (StateHelper.user_role=="006" && StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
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
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error",true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsForInsertion(MySqlConnection con)
    {

        decimal testDecimal;
        if (!decimal.TryParse(txtamount.Text, out testDecimal))
        {
            txtamount.Focus();
            throw new ArgumentException("Enter a valid decimal value");
        }
        if (testDecimal <= 0)
        {
            txtamount.Focus();
            throw new ArgumentException("Amount should be greater than 0");
        }

        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'")                                                     
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }

        employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_advance_salary", "EMP_NO=@EMP_NO and year=@year and month=@month")                                                     
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@year", ddlYear.SelectedValue.Trim()), new MySqlParameter("@month", ddlMonth.SelectedValue.Trim())
                                               }
                                               );
        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Record Already Exists.");
        }
        if (ddlYear.SelectedValue != StateHelper.workingdate.Year.ToString())
        {
            //** todo advance entry must be in same month
            //  throw new ArgumentException("Please Select Current Year");
        }
        if (Convert.ToInt32(ddlMonth.SelectedValue) < StateHelper.workingdate.Month)
        {
            // ** TOTO comments By Faheem for save entry after month.
            //throw new ArgumentException("Can not issue advance salary in back date.");
        }


    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsForInsertion(con);
                SalaryCheck(con);
             //   noofadvances(con, txtEmployeeCode.Text.Trim());
                string ID = LCS.GetID("hr_advance_salary", "Code");
                string _sqlQuery = @"
INSERT INTO hr_advance_salary
VALUES
  (
    @Code,
    @emp_no,
    @year,
    @month,
    @Amount,
    @status,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date,
    @Approvedby,
    @Approveddate,
@lPrintDate
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@Code",ID),
                         new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),
                         new MySqlParameter("@year",ddlYear.SelectedValue),
                         new MySqlParameter("@month",ddlMonth.SelectedValue),
                         new MySqlParameter("@Amount",txtamount.Text.Trim()), 
                         new MySqlParameter("@status","P"), 
                         new MySqlParameter("@createdby",StateHelper.userid),
                         new MySqlParameter("@Created_Date",DateTime.Now),
                         new MySqlParameter("@updatedby",StateHelper.userid),
                         new MySqlParameter("@Updated_Date",DateTime.Now),
                         new MySqlParameter("@Approvedby",DBNull.Value),
                         new MySqlParameter("@Approveddate",DBNull.Value),
                         new MySqlParameter("@lPrintDate",DBNull.Value)
                        };

                //toDate Validation



                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);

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
            }
            
            message(ex.Message, true);
        }
        catch (MySqlException ex)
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
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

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
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }
    }

    private void ValidateInputsForUpdate(MySqlConnection con)
    {

        ValidateInuptsForUpdation(con);
    }
    private void ValidateInuptsForUpdation(MySqlConnection con)
    {
        decimal testDecimal;
        if (!decimal.TryParse(txtamount.Text, out testDecimal))
        {
            txtamount.Focus();
            throw new ArgumentException("Enter a valid decimal value");
        }
        if (testDecimal <= 0)
        {
            txtamount.Focus();
            throw new ArgumentException("Amount should be greater than 0");
        }
        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                                               new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'")                                              
                                               }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())
                                               }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee does not exists.");
        }

    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        using (var con = DAL.GetConnection())
        {
            try
            {

                _transaction = con.BeginTransaction();
                ValidateInputsForUpdate(con);
                  SalaryCheck(con);


                string _sqlQuery = @"UPDATE 
hr_advance_salary 
SET  
  Amount = @Amount,
    UpdatedBy = @updatedby,
Updated_Date = @Updated_Date   
WHERE Code = @Code";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                            new MySqlParameter("@Code", txtcode.Text.Trim()),    
                            new MySqlParameter("@Amount",txtamount.Text.Trim()),
                        
                           new MySqlParameter("@updatedby",StateHelper.userid),
                           new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                /* Recording Changes before update */

                var _params = new MySqlParameter[] { new MySqlParameter("@Code",txtcode.Text.Trim()) };

                LCS.AuditChanges(con,"hr_advance_salary","U",_params);
                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);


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
                }
                message(ex.Message, true);
            }
            catch (MySqlException ex)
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
                }
                ErrorLogger.LogError(ex);
                message("Database Error", true);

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
                }
                ErrorLogger.LogError(ex);
                message("Unknown Error", true);

            }

        }
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_advance_salary", new Dictionary<string, object> { { "Code", txtcode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_advance_salary where Code=@code   ";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code", txtcode.Text.Trim()),
                          
                        };
                /* Recording Changes before delete */

                var _params = new MySqlParameter[] { new MySqlParameter("@Code",txtcode.Text.Trim()) };

                LCS.AuditChanges(con,"hr_advance_salary","D",_params);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (noOfRecordsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record deleted Successfully", false);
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
            }
            message(ex.Message, true);
        }
        catch (MySqlException ex)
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
            }
            ErrorLogger.LogError(ex);
            message("Database Error", true);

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
            }
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);

        }

    }

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
                if (_dataTable != null)
                {
                    if (_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }
    }


    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            //Label _requestDate = (Label)e.Row.FindControl("lblAdjustmentDate");



            //if (_requestDate != null)
            //{
            //    if (!string.IsNullOrEmpty(_requestDate.Text))
            //    {
            //        _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
            //    }

            //}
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
    private void SalaryCheck(MySqlConnection con)
    {

        decimal cursalary = 0;
        cursalary = Convert.ToDecimal(txtbasicsalary.Text.Trim()) / 3;
        if (cursalary < 3000)
        {
            cursalary = 3000;
        }
        if (Convert.ToDecimal(txtamount.Text.Trim()) > cursalary)
        {  
            if (StateHelper.userid != "135" && StateHelper.userid != "163")
            {
                throw new ArgumentException("Amount must be less or equal to " + Math.Round(cursalary, 2));
            }
        }
    }
    protected void noofadvances(MySqlConnection con, string emp_no)
    {
        string query = "SELECT COUNT(has.emp_no)  FROM hr_advance_salary has WHERE has.Year='"+ddlYear.SelectedValue+"' AND has.emp_no='"+emp_no+"' ";
        var result = DAL.ExecuteScalar(con, CommandType.Text, query);
        if (result != null && result != DBNull.Value)
        {
            if (Convert.ToInt32(result) >= 2)
            {
                throw new ArgumentException("Employee Already avail 2 Salary advances.");
            }
            
        }
    }
    protected void btnClearSearch_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            Editmode.Value="0";
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);

        }
    }

    protected void bulkAdvanceSalaryFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
    {
        try
        {
            StateHelper.SignatureFilePath = Server.MapPath("ExcelFiles\\" + e.FileName);
            if (!Directory.Exists(Server.MapPath(@"ExcelFiles")))
            {
                Directory.CreateDirectory(Server.MapPath(@"ExcelFiles"));
            }

            if (!Path.GetExtension(StateHelper.SignatureFilePath).Equals(".csv", StringComparison.InvariantCultureIgnoreCase))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
                throw new ArgumentException("File should have  .csv extension.");
            }
            if (e.FileSize > (10000000))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;

                ScriptManager.RegisterStartupScript(this, this.GetType(), "Wolla", "alert('File Size should be less than 10 MB.');", true);
            }

            if (File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
            }
            bulkAdvanceSalaryFile.SaveAs(StateHelper.SignatureFilePath);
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

    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (StateHelper.SignatureFilePath != null)
        {
            int row = 0;
            bool isFormatCorrect = true;
            using (var reader = new StreamReader(StateHelper.SignatureFilePath))
            {

                while (!reader.EndOfStream)
                {
                    BulkInsertionEmpAdvanceSalaryRecords objModel = new BulkInsertionEmpAdvanceSalaryRecords();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 5)
                    {
                        isFormatCorrect = false;
                        break;
                    }

                    if (row == 0)
                    {
                        row++;
                        continue;
                    }

                    row++;
                    try
                    {

                        objModel.RowNumber = row;
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0].ToString().PadLeft(14, '0');
                        objModel.Year = (string.IsNullOrEmpty(values[1])) ? 0 : Convert.ToInt32(values[1]);
                        objModel.Month = (string.IsNullOrEmpty(values[2])) ? 0 : Convert.ToInt32(values[2]);
                        objModel.Amount = (string.IsNullOrEmpty(values[3])) ? 0 : Convert.ToDouble(values[3]);
                        objModel.Status = (values[4] == string.Empty) ? null : values[4];

                        EmpAdvanceSalaryList.Add(objModel);
                    }
                    catch (Exception exc)
                    {
                        isFormatCorrect = false;
                        break;
                    }



                }
            }
            if (isFormatCorrect)
            {
                MySqlTransaction _transaction = null;
                try
                {
                    using (var con = DAL.GetConnection())
                    {
                        _transaction = con.BeginTransaction();
                        StringBuilder sb = new StringBuilder();
                        string tranDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss");
                        for (int i = 0; i < EmpAdvanceSalaryList.Count; i++)
                        {
                            string sqlQuery = @"SELECT LEFT_DATE FROM hr_employeepersonaldetail emp WHERE emp.EMP_NO= '" + EmpAdvanceSalaryList[i].EmpNO + "'; ";
                            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
                            bool ISEmpExist = queryResult == DBNull.Value ? true : false;
                            if (ISEmpExist)
                            {
                             DataSet   employeeExistence = LCS.Exists(
                                           new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_advance_salary", "EMP_NO=@EMP_NO and year=@year and month=@month")
                                           }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", EmpAdvanceSalaryList[i].EmpNO), new MySqlParameter("@year", EmpAdvanceSalaryList[i].Year), new MySqlParameter("@month", EmpAdvanceSalaryList[i].Month)
                                           }
                                           );
                              
                                if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.InvariantCultureIgnoreCase))
                                {
                                    // Get BasicSalary
                                    decimal test;
                                    decimal cursalary = LCS.GetCurrentSalary(con, EmpAdvanceSalaryList[i].EmpNO, DateTime.Now, out test);

                                     cursalary = cursalary / 3;
                                     if (cursalary < 3000)
                                     {
                                         cursalary = 3000;
                                     }
                                 
                                    //Temp Check Comment For Slary Advance EID
                                    if (Convert.ToDecimal(EmpAdvanceSalaryList[i].Amount) <= cursalary)
                                  
                                    {
                                     
                                            string _sqlQuery = @"

SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_advance_salary`);
INSERT INTO hr_advance_salary " +
" VALUES(@CID,'" + EmpAdvanceSalaryList[i].EmpNO + "'," + EmpAdvanceSalaryList[i].Year + "," + EmpAdvanceSalaryList[i].Month + "," + EmpAdvanceSalaryList[i].Amount + ",'" + EmpAdvanceSalaryList[i].Status + "'," +
"'" + StateHelper.userid + "','" + tranDateTime + "', '" + StateHelper.userid + "','" + tranDateTime + "', '" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "',NULL) ;";


                                            sb.Append(_sqlQuery);
                                      
                                     
                                    }
                                    else
                                    {
                                        if(StateHelper.userid=="135" || StateHelper.userid=="163")
                                        {
                                            string _sqlQuery = @"

SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_advance_salary`);
INSERT INTO hr_advance_salary " +
" VALUES(@CID,'" + EmpAdvanceSalaryList[i].EmpNO + "'," + EmpAdvanceSalaryList[i].Year + "," + EmpAdvanceSalaryList[i].Month + "," + EmpAdvanceSalaryList[i].Amount + ",'" + EmpAdvanceSalaryList[i].Status + "'," +
"'" + StateHelper.userid + "','" + tranDateTime + "', '" + StateHelper.userid + "','" + tranDateTime + "', '" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "',NULL) ;";

                                            sb.Append(_sqlQuery);
                                        
                                        }
                                    }
                                   

                             
                                }
                               // ValidateInuptsForInsertion(con);
                             //   SalaryCheck(con);

                                
                            }
                        }
                        int noOfRowsInserted = 0;
                        if (!string.IsNullOrEmpty(sb.ToString()))
                        {
                         noOfRowsInserted = DAL.ExecuteNonQuery(_transaction, CommandType.Text, sb.ToString());
                        }

                        if (noOfRowsInserted == -1)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }
                        _transaction.Commit();
                        getdata();
                        buttonscheck();
                        message(" " + noOfRowsInserted + " Record Saved Successfully", false);
                        StateHelper.SignatureFilePath = null;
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
            else
            {
                message("File is not in correct format! Please review sample file.", true);
                // throw new ArgumentException("File is not in correct format! Please review sample file.");
            }
        }
        else
        {
            message("Please Upload File In CSV Formate.", true);
            // throw new ArgumentException("File is not in correct format! Please review sample file.");
        }
    }
    protected void btnBulkDelete_Click(object sender, EventArgs e)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT * FROM (
SELECT COUNT(ex.`code`) AS Records,u.`userID`, u.username AS `CreatedBy`,Created_Date
FROM  `hr_advance_salary` ex 
INNER JOIN `lcs_users` u ON u.`userID` = ex.`CreatedBy`
WHERE MONTH(`Created_Date`) IN (MONTH(CURRENT_DATE())  , MONTH(CURRENT_DATE - INTERVAL 1 MONTH))
AND YEAR(`Created_Date`) = YEAR(CURRENT_DATE())
GROUP BY  Created_Date ,ex.`CreatedBy`) AS xb WHERE xb.Records >1 
ORDER BY xb.Created_Date DESC;");
            if (dt != null)
            {

                BDExtraRepeater.DataSource = dt;
                BDExtraRepeater.DataBind();
                RegisterPostBackControl();

            }


        }
    }
    protected void BDExtraRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "Download")
        {
            using (var con = DAL.GetConnection())
            {
                string queryFileDownlaod = $@"SELECT p.`Code`,p.`emp_no`,p.`Year`,p.`Month`,p.Status
                                            ,p.`Amount`,p.`CreatedBy`,p.`Created_Date`
                                            FROM `hr_advance_salary` p 
                                            WHERE Created_Date = '{e.CommandArgument.ToString().Split(',')[1]}' 
                                          AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}'; ";

                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, queryFileDownlaod);
                if (dt != null && dt.Rows.Count > 0)
                {

                    LCS.ExportToExcel(dt, Response, $"Advance Salary Records({e.CommandArgument.ToString().Split(',')[1]})", Context, "", "");

                }


            }
        }
        else if (e.CommandName == "Delete")
        {
            using (var con = DAL.GetConnection())
            {
                string queryFileDel = $@"Delete  FROM `hr_advance_salary`   WHERE Created_Date = '{e.CommandArgument.ToString().Split(',')[1]}' AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}' ; ";
                int rowsAffected = DAL.ExecuteNonQuery(con, CommandType.Text, queryFileDel);
                btnBulkDelete_Click(null, null);
                message(rowsAffected + " Record Delete Successfully", false);
            }
        }
    }
}
class BulkInsertionEmpAdvanceSalaryRecords
{
    public int RowNumber { get; set; }
    public string EmpNO { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public double Amount { get; set; }
    public string Status { get; set; }
}