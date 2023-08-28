using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;

using System.IO;

public partial class Setup_CommissionEligibility : System.Web.UI.Page
{
    string page_id = "";
    private List<BulkInsertionEmpCommEligibility> EmpCommEligibilityList = new List<BulkInsertionEmpCommEligibility>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Commission Eligibility";
        DataRow dr = LCS.checkrights("002", "003", "013"); page_id = "002003013";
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
    private bool IsEmpLeft(string emp_No)
    {

        bool ifExists = false;
        string sqlQuery = @"SELECT 1 FROM hr_employeepersonaldetail emp
  WHERE emp.EMP_NO=@emp_no ";
        List<MySqlParameter> _params = new List<MySqlParameter>()
        {
        new MySqlParameter("@emp_no",emp_No)
        };
        using (var con = DAL.GetConnection())
        {
            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (queryResult != DBNull.Value)
            {
                if (queryResult != null)
                {
                    int testInt;
                    if (int.TryParse(queryResult.ToString(), out testInt))
                    {
                        ifExists = true;
                    }
                }
            }

        }

        return ifExists;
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
                foreach (DataColumn col in dv.Table.Columns)
                {
                    if (counter > 1)
                    {
                        sb.Append(" or ");
                    }
                    sb.Append(string.Concat(" CONVERT(", col.ColumnName, ", System.String)"));
                    sb.Append(string.Concat(" LIKE '%", txtsearch.Text.Trim(), "%'"));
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
      //  btnupdate.Enabled = false;
       // btndelete.Enabled = false;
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
                btnsave.Enabled = true;
                btnsave.Text = "Update";
                
            }
            //if (StateHelper.Delete == "1")
            //{
            //    btndelete.Enabled = true;
            //}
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
                   // trUploader.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" ? true : false;
                  //  btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" ? true : false;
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
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT eli.`Emp_no`,p.`NAME` AS emp_Name,po.`Type`,IF(eli.`IsEligible`=TRUE,'Yes','No') AS IsEligible
FROM  `hr_empcommissioneligibility` eli
INNER JOIN `hr_commissionpolicy` po ON po.`RateID`=eli.`CommissionId`
INNER JOIN `hr_employeepersonaldetail` p ON p.`EMP_NO` = eli.`Emp_no`
ORDER BY DATE(eli.`CreatedDate`)  DESC;");
    }
    protected void getdata()
    {
        try
        {

           
            Editmode.Value = "0";
            //txtcode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Enabled = true;
            txtEmployeeDescription.Text = "";
           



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

            using (var _connection = DAL.GetConnection())
            {
                string sqlQuery = @"SELECT el.Emp_no,p.`NAME` ,el.CommissionId,el.`IsEligible`
  FROM `hr_empcommissioneligibility` el 
INNER JOIN `hr_employeepersonaldetail` p ON p.Emp_no =el.Emp_no  
  WHERE el.Emp_no  = @Code";

                var sqlReader = DAL.ExecuteReader(_connection, CommandType.Text, sqlQuery, new MySqlParameter("@Code", _code.Text));
                if (sqlReader != null)
                {
                    while (sqlReader.Read())
                    {
                      //  txtcode.Text = _code.Text.Trim();
                        txtEmployeeCode.Text = sqlReader.GetString("emp_no");
                        txtEmployeeDescription.Text = sqlReader.GetString("NAME");
                        int comID = sqlReader.GetInt32("CommissionId");
                        bool chkStatus = sqlReader.GetBoolean("IsEligible");
                        switch (comID)
                        {
                            case 2:
                                chkOLE_Dispatch_Proper.Checked = chkStatus;
                                break;
                            case 3:
                                chkOLE_Transit_Dispatch.Checked = chkStatus;
                                break;
                            case 4:
                                chkOLE_Delivery_OPS.Checked = chkStatus;
                                break;
                        }

                     
                        
                       

                    }
                }

            }
            buttonscheck();
            txtEmployeeDescription.Enabled = false;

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
    private void ValidateInuptsForInsertion(MySqlConnection con)
    {

        decimal testDecimal;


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
        //employeeExistence = LCS.Exists(
        //                                       new List<Tuple<string, string>>() {
        //                                           Tuple.Create<string, string>("hr_empcommissioneligibility", "EMP_NO=@EMP_NO and CommissionId=@commID and month=@month and Extra_type=@extra_type")
        //                                       }, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@commID", ddlYear.SelectedValue.Trim()), new MySqlParameter("@month", ddlMonth.SelectedValue.Trim()), new MySqlParameter("@extra_type", ddlExtraType.SelectedValue.Trim())
        //                                       }
        //                                       );
        //if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        //{
        //    throw new ArgumentException("Record Already Exists.");
        //}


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
                string _sqlQuery = string.Empty;
          
                for (int i = 2; i <= 4; i++)
                {
                    bool chkStatus = i == 2 ? chkOLE_Dispatch_Proper.Checked : i == 3 ? chkOLE_Transit_Dispatch.Checked : i == 4 ? chkOLE_Delivery_OPS.Checked : false;
                     _sqlQuery += @" INSERT INTO `hr_empcommissioneligibility` VALUES ('"+ txtEmployeeCode.Text.Trim() + "', "+i+", "+ chkStatus + ","+ StateHelper.userid + ",NOW(),NULL,NULL) ON DUPLICATE KEY UPDATE `IsEligible`  =  " + chkStatus + ", updatedBy = " + StateHelper.userid + ", UpdatedDate = Now();";
                
                }
              
                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery);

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

    private void ValidateInputsForUpdate(MySqlConnection con)
    {

        ValidateInuptsForUpdation(con);
    }
    private void ValidateInuptsForUpdation(MySqlConnection con)
    {
        decimal testDecimal;
      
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
    //    protected void btnupdate_Click(object sender, EventArgs e)
    //    {
    //        MySqlTransaction _transaction = null;
    //        using (var con = DAL.GetConnection())
    //        {
    //            try
    //            {

    //                _transaction = con.BeginTransaction();
    //                ValidateInputsForUpdate(con);


    //               /* string _sqlQuery = @"UPDATE 
    //hr_employeeextras 
    //SET  
    //  month = @month,
    //year = @year,
    //  Extra_type = @Extra_type,
    //  value = @value,
    //comments = @comments 

    //WHERE code = @code";
    //                List<MySqlParameter> paramaters = new List<MySqlParameter>
    //                        {
    //                            new MySqlParameter("@code", txtcode.Text.Trim()),
    //                            new MySqlParameter("@Extra_type",ddlExtraType.SelectedValue),
    //                            new MySqlParameter("@year",ddlYear.SelectedValue),
    //                            new MySqlParameter("@month",ddlMonth.SelectedValue),
    //                            new MySqlParameter("@value",txtReason.Text.Trim()),
    //                            new MySqlParameter("@comments",txtcomments.Text.Trim()),
    //                            new MySqlParameter("@updatedby",StateHelper.userid),
    //                            new MySqlParameter("@Updated_Date",DateTime.Now)
    //                        };
    //                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

    //                if (updatedRecords == -1)
    //                {
    //                    throw new ArgumentException("Error while updating data in the database");
    //                }
    //                _transaction.Commit();
    //                getdata();
    //                buttonscheck();
    //                message("Record updated Successfully", false);
    //                */

    //            }
    //            catch (ArgumentException ex)
    //            {

    //                try
    //                {
    //                    if (_transaction != null)
    //                        if (_transaction.Connection != null)
    //                            if (_transaction.Connection.State == ConnectionState.Open)
    //                                _transaction.Rollback();
    //                }
    //                catch (Exception exx)
    //                {
    //                    ErrorLogger.LogError(exx);
    //                }
    //                message(ex.Message, true);
    //            }
    //            catch (MySqlException ex)
    //            {
    //                try
    //                {
    //                    if (_transaction != null)
    //                        if (_transaction.Connection != null)
    //                            if (_transaction.Connection.State == ConnectionState.Open)
    //                                _transaction.Rollback();
    //                }
    //                catch (Exception exx)
    //                {
    //                    ErrorLogger.LogError(exx);
    //                }
    //                ErrorLogger.LogError(ex);
    //                message("Database Error", true);

    //            }
    //            catch (Exception ex)
    //            {
    //                try
    //                {
    //                    if (_transaction != null)
    //                        if (_transaction.Connection != null)
    //                            if (_transaction.Connection.State == ConnectionState.Open)
    //                                _transaction.Rollback();
    //                }
    //                catch (Exception exx)
    //                {
    //                    ErrorLogger.LogError(exx);
    //                }
    //                ErrorLogger.LogError(ex);
    //                message("Unknown Error", true);

    //            }

    //        }
    //    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
      /*  MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_employeeextras", new Dictionary<string, object> { { "emp_no", txtEmployeeCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeeextras where Code=@code   ";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code", txtcode.Text.Trim()),

                        };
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

        }*/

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


    //Label _requestDate = (Label)e.Row.FindControl("lblAdjustmentDate");



    //if (_requestDate != null)
    //{
    //    if (!string.IsNullOrEmpty(_requestDate.Text))
    //    {
    //        _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
    //    }

    //}
   
    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            Editmode.Value = "0";
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
    protected void bulkExtraFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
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
           // bulkExtraFile.SaveAs(StateHelper.SignatureFilePath);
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
                    BulkInsertionEmpCommEligibility objModel = new BulkInsertionEmpCommEligibility();
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (values.Length != 6)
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
                        objModel.CommID = (string.IsNullOrEmpty(values[1])) ? 0 : Convert.ToInt32(values[1]);
                        objModel.IsEligible = (string.IsNullOrEmpty(values[2])) ? 0 : Convert.ToInt32(values[2]);


                        EmpCommEligibilityList.Add(objModel);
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
                        for (int i = 0; i < EmpCommEligibilityList.Count; i++)
                        {
                            string sqlQuery = /* @"SELECT LEFT_DATE FROM hr_employeepersonaldetail emp WHERE emp.EMP_NO= '" + EmpExtraList[i].EmpNO + "'; ";*/"";
                            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
                            bool ISEmpExist = queryResult == DBNull.Value ? true : false;
                            if (ISEmpExist)
                            {

                                string _sqlQuery = string.Empty; /*@"


INSERT INTO hr_employeeextras " +
    " VALUES(@CID,'" + EmpExtraList[i].EmpNO + "'," + EmpExtraList[i].Year + ",'" + EmpExtraList[i].Month + "','" + EmpExtraList[i].ExtraType + "'," + EmpExtraList[i].value + ",'" + EmpExtraList[i].Comments + "'," +
    "'" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "', '" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "') ;";

*/
                                sb.Append(_sqlQuery);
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
                        message("Record Saved Successfully", false);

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

class BulkInsertionEmpCommEligibility
{
    public int RowNumber { get; set; }
    public string EmpNO { get; set; }
    public int CommID { get; set; }
    public int IsEligible { get; set; }
   
}