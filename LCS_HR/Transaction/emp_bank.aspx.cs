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

public partial class emp_bank : Page
{
    string page_id = "";
    private List<BulkInsertionEmpBankDetail> EmpBankDetailList = new List<BulkInsertionEmpBankDetail>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Bank Detail";
        DataRow dr = LCS.checkrights("003", "001", "005");page_id = "003001005";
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
                    ddlbank.DataTextField = "value";
                    ddlbank.DataValueField = "id";
                    ddlbank.DataSource = LCS.GetBanks();
                    ddlbank.DataBind();
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();
                    trUploader.Visible =    (StateHelper.isAdmin != null && StateHelper.isAdmin == "1")    ||  StateHelper.userid == "044" || StateHelper.userid == "127" ? true : false;
                    btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") ||  StateHelper.userid == "044" || StateHelper.userid == "127" ? true : false;
                }
                else
                {
                    if (Request[txtToDate.UniqueID].Length > 0)
                    {
                        if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            DateTime t;

                            if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = t;
                            }
                            else
                            {
                                txtToDate.Text = "";
                                _ToDate.SelectedDate = null;


                            }

                        }
                    }
                    else
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;


                    }
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con,CommandType.Text,@"SELECT CODE, AccountNo, ep.EMP_NO,ep.NAME, BankName, BankLocation FROM hr_employeebankdetails eb INNER JOIN hr_employeepersonaldetail ep ON eb.emp_no=ep.EMP_NO   INNER JOIN lcs_user_location lul ON ep.P_CITY_CODE=lul.city_code WHERE lul.userid='" + StateHelper.userid + "'  order by eb.code desc");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            txtToDate.Clear();
            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                        dg1.PageIndex = 0;
                        dg1.DataSource = dt;
                        dg1.DataBind();
                        dg1.Rows[0].Visible = false;
                    }
                    else
                    {
                        dg1.PageIndex = 0;
                        dg1.DataSource = dt;
                        dg1.DataBind();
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
    private void ValidateDates()
    {
        if (Request[txtToDate.UniqueID].Length > 0)
        {
            if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
            {
                DateTime t;

                if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                {
                    if (_FromDate.SelectedDate.Value >= t)
                    {
                        txtFromDate.Focus();
                        throw new ArgumentException("From date should be smaller than To date.");
                    }
                }
                else
                {
                    txtToDate.Text = "";
                    _ToDate.SelectedDate = null;
                    throw new ArgumentException("Invalid date format.");


                }

            }
        }

    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            LinkButton ls = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {

                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE, AccountNo, eb.Emp_No, ep.NAME, BankName, BranchCode,BankLocation,fromdate,todate,eb.Comments FROM hr_employeebankdetails eb INNER JOIN hr_employeepersonaldetail ep ON eb.emp_no=ep.EMP_NO WHERE eb.CODE ='" + ls.Text.Trim() + "'");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtbranchid.Text = ls.Text;
                        txtaccno.Text = dt.Rows[0]["AccountNo"].ToString();
                        txtempdesc.Text = dt.Rows[0]["name"].ToString();
                        txtempcode.Text = dt.Rows[0]["emp_no"].ToString();
                        ddlbank.SelectedIndex = ddlbank.Items.IndexOf(ddlbank.Items.FindByText(dt.Rows[0]["BankName"].ToString()));
                        txtbranch.Text = dt.Rows[0]["BranchCode"].ToString();
                        txtbanklocation.Text = dt.Rows[0]["BankLocation"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["fromdate"]);

                        if (dt.Rows[0]["todate"] != DBNull.Value)
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["todate"]);
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Clear();

                        }
                        txtcomments.Text = dt.Rows[0]["comments"].ToString();
                        txtempdesc.Enabled = false;

                    }

                }
            }
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        try
        {
            ValidateDates();
            using (var con = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_employeebankdetails", "AccountNo='" + txtaccno.Text + "' and Emp_No = '" + txtempcode.Text.Trim() + "'") == "no")
                {
                    string ID = LCS.GetID("hr_employeebankdetails", "CODE");
                    string insertQuery = @"insert into hr_employeebankdetails values (@code,@emp_no,@AccountNo,@BankName,@BranchCode,@BankLocation,@fromdate,@todate,@comments,@createdby,@createddate,@updatedby,@updateddate)";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",ID),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@AccountNo",txtaccno.Text),
                          new MySqlParameter("@BankName",ddlbank.SelectedItem.Text.Trim()),
                          new MySqlParameter("@BranchCode",txtbranch.Text.Trim()),
                          new MySqlParameter("@BankLocation",txtbanklocation.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",_ToDate.SelectedDate),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@createdby",Session["userid"]),
                          new MySqlParameter("@createddate",DateTime.Now),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    int rowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, insertQuery, paramaters);

                    if (rowsInserted == -1)
                    {
                        throw new ArgumentException("Error while inserting data in the database.");
                    }
                    else
                    {
                        DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE FROM hr_employeebankdetails WHERE EMP_NO='" + txtempcode.Text.Trim() + "' and code <> '" + ID + "' ORDER BY CODE DESC LIMIT 1");
                        if (dt != null)
                        {
                            if (dt.Rows.Count > 0)
                            {
                                insertQuery = "update hr_employeebankdetails set todate=@todate where CODE=@code";
                                MySqlParameter[] para1 = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",dt.Rows[0][0].ToString()),
                          new MySqlParameter("@todate",_FromDate.SelectedDate.Value.AddDays(-1)),
                        };
                                DAL.ExecuteNonQuery(con, CommandType.Text, insertQuery, para1);

                            }
                        }
                    }
                    getdata();
                    txtempdesc.Text = ""; txtempcode.Text = ""; txtempdesc.Enabled = true; txtaccno.Text = ""; ddlbank.SelectedValue = "0"; txtbranch.Text = ""; txtbanklocation.Text = ""; txtcomments.Text = "";
                    txtbranchid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record Saved Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Entry already exists.");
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

    protected void btnupdate_Click(object sender, EventArgs e)
    {
        try
        {
            ValidateDates();
            using(var _connection = DAL.GetConnection())
            {
                if (DAL.checkexist("hr_employeebankdetails", "AccountNo='" + txtaccno.Text + "' and CODE <> '" + txtbranchid.Text.Trim() + "'") == "no")
                {
                    string updateQuery = @"update hr_employeebankdetails set AccountNo=@AccountNo,BankName=@bankname,BranchCode=@branch,BankLocation=@location,FromDate=@fromdate,ToDate=@todate,comments=@comments,updatedby = @updatedby,updated_date=@updateddate where CODE = @CODE";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",txtbranchid.Text.Trim()),
                          new MySqlParameter("@AccountNo",txtaccno.Text),
                          new MySqlParameter("@BankName",ddlbank.SelectedItem.Text.Trim()),
                          new MySqlParameter("@Branch",txtbranch.Text.Trim()),
                          new MySqlParameter("@Location",txtbanklocation.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",_ToDate.SelectedDate),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                        };
                    LCS.AuditChanges(_connection,"hr_employeebankdetails","U",new MySqlParameter[] { new MySqlParameter("@code",txtbranchid.Text.Trim()) });
                    int rowsUpdated = DAL.ExecuteNonQuery(_connection,CommandType.Text,updateQuery,paramaters);

                    if (rowsUpdated == -1)
                    {
                        throw new ArgumentException("Error while updating data in the database");
                    }
                    else
                    {
                        DataTable dt = DAL.ExecuteDataTable(_connection,CommandType.Text,"SELECT CODE FROM hr_employeebankdetails WHERE EMP_NO='" + txtempcode.Text.Trim() + "' and code <> '" + txtbranchid.Text.Trim() + "' ORDER BY CODE DESC LIMIT 1");
                        if (dt != null)
                        {
                            if (dt.Rows.Count > 0)
                            {
                                updateQuery = "update hr_employeebankdetails set todate=@todate where CODE=@code";
                                MySqlParameter[] para1 = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",dt.Rows[0][0].ToString()),
                          new MySqlParameter("@todate",_FromDate.SelectedDate.Value.AddDays(-1)),
                        };
                                DAL.ExecuteNonQuery(_connection,CommandType.Text,updateQuery,para1);

                            }
                        }
                    }
                    getdata();
                    txtempdesc.Text = ""; txtempcode.Text = ""; txtempdesc.Enabled = true; txtaccno.Text = ""; ddlbank.SelectedValue = "0"; txtbranch.Text = ""; txtbanklocation.Text = ""; txtcomments.Text = "";
                    txtbranchid.Text = "Auto Generated";
                    buttonscheck();
                    message("Record updated Successfully", false);
                }
                else
                {
                    throw new ArgumentException("Entry already exists.");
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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (LCS.CheckReferences("hr_employeebankdetails", new Dictionary<string, object> { { "CODE", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeebankdetails where CODE = @ID";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@ID",txtbranchid.Text.Trim()),
                        };
                LCS.AuditChanges(con,"hr_employeebankdetails","D",new MySqlParameter[] { new MySqlParameter("@code",txtbranchid.Text.Trim()) });
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if (i == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                else
                {
                    DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT CODE FROM hr_employeebankdetails WHERE EMP_NO='" + txtempcode.Text.Trim() + "' and code <> '" + txtbranchid.Text.Trim() + "' ORDER BY CODE DESC LIMIT 1");
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            qry = "update hr_employeebankdetails set todate=@todate where CODE=@code";
                            MySqlParameter[] para1 = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",dt.Rows[0][0].ToString()),
                          new MySqlParameter("@todate",StateHelper.EndDate),
                        };
                            DAL.ExecuteNonQuery(con, CommandType.Text, qry, para1);

                        }
                    }
                }
                getdata();
                txtbranchid.Text = "Auto Generated";
                txtempdesc.Text = ""; txtempcode.Text = ""; txtempdesc.Enabled = true; txtaccno.Text = ""; ddlbank.SelectedValue = "0"; txtbranch.Text = ""; txtbanklocation.Text = ""; txtcomments.Text = "";
                buttonscheck();
                message("Record deleted Successfully", false);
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
    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if (Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable) Session[page_id];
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


    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    txtempdesc.Text = result[0];
                    txtempcode.Text = result[1];
                    txtaccno.Focus();
                }

            }
        }
        catch
        {
            //do nothing.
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

    protected void bulkEmpBankDetailFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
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
            bulkEmpBankDetailFile.SaveAs(StateHelper.SignatureFilePath);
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
                    BulkInsertionEmpBankDetail objModel = new BulkInsertionEmpBankDetail();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 7)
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
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0];
                        objModel.AccountNo = (string.IsNullOrEmpty(values[1])) ? null : values[1];
                        objModel.BankName = (string.IsNullOrEmpty(values[2])) ? null : values[2];
                        objModel.BranchCode = (values[3] == string.Empty) ? null : values[3].Trim();
                        objModel.BankLocation = (string.IsNullOrEmpty(values[4])) ? null : values[4];
                        objModel.Fromdate = (string.IsNullOrEmpty(values[5])) ? null : values[5];
                        objModel.Comments = (values[6] == string.Empty) ? null : values[6];

                        EmpBankDetailList.Add(objModel);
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
                        // ValidateInuptsForInsertion(con);
                        for (int i = 0; i < EmpBankDetailList.Count; i++)
                        {
                            string sqlQuery = @"SELECT LEFT_DATE FROM hr_employeepersonaldetail emp WHERE emp.EMP_NO= '" + EmpBankDetailList[i].EmpNO + "'; ";
                            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
                            bool ISEmpExist = queryResult == DBNull.Value ? true : false;
                            if (ISEmpExist)
                            {
                                if (DAL.checkexist("hr_employeebankdetails", "AccountNo='" + EmpBankDetailList[i].AccountNo + "' and Emp_No = '" + EmpBankDetailList[i].EmpNO + "'") == "no")
                                {
                                    string _sqlQuery = @"

SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),6) AS Code FROM `hr_employeebankdetails`);
INSERT INTO hr_employeebankdetails " +
                                       " VALUES(@CID,'" + EmpBankDetailList[i].EmpNO + "','" + EmpBankDetailList[i].AccountNo + "','" + EmpBankDetailList[i].BankName + "','" + EmpBankDetailList[i].BranchCode + "','" + EmpBankDetailList[i].BankLocation + "','" + Convert.ToDateTime(EmpBankDetailList[i].Fromdate).ToString("yyyy-MM-dd") + "',NULL,'" + EmpBankDetailList[i].Comments + "'," +
                                       "'" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "', '" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "') ;";


                                    sb.Append(_sqlQuery);
                                }

                                   
                            }
                        }
                        int noOfRowsInserted = DAL.ExecuteNonQuery(_transaction, CommandType.Text, sb.ToString());

                        if (noOfRowsInserted == -1)
                        {
                            throw new ArgumentException("Error while inserting data in the database.");
                        }
                        _transaction.Commit();
                        getdata();
                        buttonscheck();
                        message(noOfRowsInserted + " " + " Record Saved Successfully", false);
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
}

class BulkInsertionEmpBankDetail
{
    public int RowNumber { get; set; }
    public string EmpNO { get; set; }
    public string AccountNo { get; set; }
    public string BankName { get; set; }
    public string BranchCode { get; set; }
    public string BankLocation { get; set; }
    public string Fromdate { get; set; }
    public string Comments { get; set; }
  
}









