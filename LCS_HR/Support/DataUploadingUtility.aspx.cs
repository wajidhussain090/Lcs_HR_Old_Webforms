using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;




public partial class DataUploadingUtility: Page
{

    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Data Upload Utiltity";
        DataRow dr = LCS.checkrights("005", "001", "001"); page_id = "005001001";
        if(dr != null)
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
        if(error)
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
        //btnupdate.Enabled = false;
        //btndelete.Enabled = false;
        if(ModeUpdate.Value == "0")
        {
            btnUpload.Enabled = true;
        }
        //else
        //{
        //    btnupdate.Enabled = true;
        //    btndelete.Enabled = true;
        //}
    }

    #endregion
    protected void Page_Load(object sender, EventArgs e)
    {

        if(Session["userid"] != null)
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
                {
                    buttonscheck();


                }

            }
            catch(ArgumentException ex)
            {

                message(ex.Message, true);
            }
            catch(MySqlException ex)
            {
                ErrorLogger.LogError(ex);
                message("Database Error", true);
            }
            catch(Exception ex)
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
       

    private void ResetPage()
    {
        rbCurrentConnection.Checked = true;
        rbCustomConnection.Checked = false;
        txtConnectionString.Text = @"Data Source=host;
Initial Catalog=defaultDb;
User Id=demo;
Password=demo";
        rbCurrentConnection_CheckedChanged(null, null);

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            int rowsInserted = 0;


            if(docUploader.UploadedFiles.Count == 0)
            {
                throw new ArgumentException("Please upload excel sheet again.");
            }

            ValidateConnection();

            MySqlConnection serverConnection = null;

            if(rbCustomConnection.Checked && !IsConnectionValid)
            {
                throw new ArgumentException("Invalid Connection String. Please check user credentials.");

            }
            if(IsConnectionValid)
            {
                serverConnection = new MySqlConnection(txtConnectionString.Text.Trim());
                serverConnection.Open();
            }
            else
            {
                serverConnection = DAL.GetConnection();
            }

            using(serverConnection)
            {             


                byte[] excelStream = docUploader.UploadedFiles[0].InputStream.ReadAllBytes();

                /* Converting Excel Sheets in dataset */
                var excelDataSet = DAL.GetDataTableFromExcel(excelStream, docUploader.UploadedFiles[0].GetExtension().Equals(".xlsx", StringComparison.InvariantCultureIgnoreCase));
                DAL.RemoveEmptyRow(excelDataSet);
                var db_table=DAL.ValidateDataSource(excelDataSet, serverConnection);
                if(ddlUploadingMode.SelectedIndex == 0)
                {
                    FillDataTablesPrimaryKeys(excelDataSet, serverConnection);
                }



                string user_ID = StateHelper.userid;
                DateTime _currntTime = DateTime.Now;


                for(int dataTableCounter = 0; dataTableCounter < excelDataSet.Tables.Count; dataTableCounter++)
                {
                    bool isCreatedBy = excelDataSet.Tables[dataTableCounter].Columns.Contains("CreatedBy");
                    bool isCreated_Date = excelDataSet.Tables[dataTableCounter].Columns.Contains("Created_Date");
                    bool isUpdatedBy = excelDataSet.Tables[dataTableCounter].Columns.Contains("UpdatedBy");
                    bool isUpdated_Date = excelDataSet.Tables[dataTableCounter].Columns.Contains("Updated_Date");


                    for(int tableRowCounter = 0; tableRowCounter < excelDataSet.Tables[dataTableCounter].Rows.Count; tableRowCounter++)
                    {
                        if(isCreatedBy)
                        {
                            excelDataSet.Tables[dataTableCounter].Rows[tableRowCounter]["CreatedBy"] = user_ID;
                        }
                        if(isCreated_Date)
                        {
                            excelDataSet.Tables[dataTableCounter].Rows[tableRowCounter]["Created_Date"] = _currntTime;
                        }
                        if(isUpdatedBy)
                        {
                            excelDataSet.Tables[dataTableCounter].Rows[tableRowCounter]["UpdatedBy"] = user_ID;

                        }
                        if(isUpdated_Date)
                        {
                            excelDataSet.Tables[dataTableCounter].Rows[tableRowCounter]["Updated_Date"] = _currntTime;

                        }
                    }
                }


                /* Beginning connection transaction */
                _transaction = serverConnection.BeginTransaction();
                //rowsInserted = MasterDetailEntry(excelDataSet, serverConnection);
                rowsInserted =LCS.MasterDetailEntry(excelDataSet, serverConnection,db_table);

                if(rowsInserted == 0)
                {
                    throw new ArgumentException("No Record(s) inserted");

                }
                _transaction.Commit();
                ResetPage();
                message(rowsInserted + " Record(s) inserted.", false);

            }



        }
        catch(ArgumentException ex)
        {

            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
            }

            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message(ex.Message, true);

        }
        catch(Exception ex)
        {
            try
            {
                if(_transaction != null)
                    if(_transaction.Connection != null)
                        if(_transaction.Connection.State == ConnectionState.Open)
                    _transaction.Rollback();
            }
            catch(Exception exx)
            {
                ErrorLogger.LogError(exx);
            }
            ErrorLogger.LogError(ex);
            message(ex.Message, true);

        }
        finally
        {
            if(StateHelper.SignatureFilePath != null)
            {
                if(File.Exists(StateHelper.SignatureFilePath))
                {
                    File.Delete(StateHelper.SignatureFilePath);
                }
                StateHelper.SignatureFilePath = null;
            }
        }
    }

    
    private void ValidateConnection()
    {
        IsConnectionValid = LCS.ValidteConnection(txtConnectionString.Text.Trim());
    }
    private void FillDataTablesPrimaryKeys(DataSet excelDataSet, MySqlConnection con)
    {
        string schemaName = con.Database;

        for(int dataTableCounter = 0; dataTableCounter < excelDataSet.Tables.Count; dataTableCounter++)
        {
            string primaryKey = "";
            string tableName = excelDataSet.Tables[dataTableCounter].TableName;
            DataTable primaryKeysList = new DataTable();
            UInt64 primaryKeyLength = 0;
            string ID;
            UInt64 _ID = 0;

            string sqlQuery = @"SELECT
   COLUMN_NAME,CHARACTER_MAXIMUM_LENGTH
FROM information_schema.COLUMNS
WHERE TABLE_NAME = '" + tableName + "' AND TABLE_SCHEMA = '" + schemaName + "' AND COLUMN_KEY='PRI'";

            var resultPrimaryKeys = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery);
            if(resultPrimaryKeys != null)
            {
                if(resultPrimaryKeys.Rows.Count > 0)
                {
                    if(resultPrimaryKeys.Rows.Count > 1)
                    {
                        throw new ArgumentException(string.Format("Table {0} have more than one primary key defined", tableName.ToDQuote()));
                    }
                    else
                    {
                        primaryKey = resultPrimaryKeys.Rows[0]["COLUMN_NAME"].ToString();
                        primaryKeyLength = (UInt64)resultPrimaryKeys.Rows[0]["CHARACTER_MAXIMUM_LENGTH"];
                        ID = LCS.GetID(tableName, primaryKey, con);
                        _ID = Convert.ToUInt64(ID);
                    }
                }
                else
                {
                    throw new ArgumentException(string.Format("Table {0} does not have a primary key defined", tableName.ToDQuote()));
                }
            }



            for(int tableRowCounter = 0; tableRowCounter < excelDataSet.Tables[dataTableCounter].Rows.Count; tableRowCounter++)
            {
                excelDataSet.Tables[dataTableCounter].Rows[tableRowCounter][primaryKey] = LCS.CreateID(_ID++, primaryKeyLength);

            }
        }

    }


    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddlUploadingMode.ID)
        {
            dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, FullName FROM hr_city  ");
        }
        if(dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }
        if(dt.Rows.Count != 0)
        {
            dt.DefaultView.Sort = dt.Columns[1].ToString() + " asc";
        }
        DataRow row = dt.NewRow();
        row[1] = "<- Please Select ->";
        row[0] = "00";
        dt.Rows.InsertAt(row, 0);

        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void rbCurrentConnection_CheckedChanged(object sender, EventArgs e)
    {
        txtConnectionString.Visible = false;
        btnValidateConnectionString.Visible = false;
        lblConnectionString.Visible = false;
        rfvConnnectionString.Enabled = false;
    }
    protected void rbCustomConnection_CheckedChanged(object sender, EventArgs e)
    {
        txtConnectionString.Visible = true;
        btnValidateConnectionString.Visible = true;
        lblConnectionString.Visible = true;
        rfvConnnectionString.Enabled = true;
    }
    protected void btnValidateConnectionString_Click(object sender, EventArgs e)
    {
        try
        {
            bool isConValid = LCS.ValidteConnection(txtConnectionString.Text.Trim());
            if(isConValid)
            {
                txtConnectionString.Enabled = false;
                //btnValidateConnectionString.Enabled = false;
                btnValidateConnectionString.Text = "Successfully";
                //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "MyScript", "alert('Connected Successfully to server.')", true);
            }
            else
            {
                txtConnectionString.Enabled = true;
                btnValidateConnectionString.Enabled = true;
                message("Invalid connection string.Please check user credentials.", true);
            }

        }
        catch(ArgumentException ex)
        {
            message(ex.Message, true);
        }
        catch(MySqlException ex)
        {
            ErrorLogger.LogError(ex);
            message("Database Error", true);
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error", true);
        }
    }

    public bool IsConnectionValid
    {
        get;
        set;
    }
}