using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class Porters: Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Porters Detail";
        DataRow dr = LCS.checkrights("003", "006", "005"); page_id = "003006005";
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
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text", typeof(string));
        dt.Columns.Add("value", typeof(string));

        int coulm = dg1.Columns.Count;
        for(int i = 0; i < coulm; i++)
        {
            if(dg1.Columns[i].HeaderText != "")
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
            DataTable dt = (DataTable)Session[page_id];
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if(ddlsearch.SelectedItem.Text != "All")
            {

                if(dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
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
            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.", true);
        }

    }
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
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if(Editmode.Value == "0")
        {
            if(StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
        }
        else
        {
            if(StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if(StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
        }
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
                    Session[page_id] = null;
                    bindCombo(ddldept);
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {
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
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddldept.ID)
        {
            dt = LCS.GetDepartments(DAL.GetConnection(), true);
        }


        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
          //  txtReason.Text = "";
            txtempdesc.Enabled = true;
            rbEmployeeWise.Checked = true;
            emp_CheckedChanged(null, null);

            using(var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"select 
code,
(select name from hr_employeepersonaldetail where emp_no=trim(fine.Emp_no)) 'Employee',
( case flag
 when 'E' then 'Employee Wise'
 else 'Department Wise'
 end
 )
 as 'flag'
 from hr_porter_comm fine INNER JOIN lcs_user_location lul ON lul.city_code= fine.city_id
  WHERE lul.userid='" + StateHelper.userid + "' ORDER BY Code Desc");
                if(dt != null)
                {
                    if(dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if(dt.Rows[0][0].ToString() == "")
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
            LinkButton _fineID = sender as LinkButton;

            using(var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT code, pc.Emp_no, (SELECT NAME FROM hr_employeepersonaldetail WHERE Emp_No = TRIM(pc.emp_no)) 'Employee', flag FROM hr_porter_comm pc WHERE pc.Code=@id", new MySqlParameter("@id", _fineID.Text.Trim()));
                if(dt != null)
                {
                    if(dt.Rows.Count > 0)
                    {
                        ResetControls(dt.Rows[0].Field<string>("flag").Equals("D", StringComparison.InvariantCultureIgnoreCase));
                        txtCode.Text = dt.Rows[0].Field<string>("code");
                        if(dt.Rows[0].Field<string>("flag").Equals("E", StringComparison.InvariantCultureIgnoreCase))
                        {
                            rbEmployeeWise.Checked = true;
                            rbDepartmetWise.Checked = false;
                            // emp_CheckedChanged(null, null);


                        }
                        else
                        {
                            rbEmployeeWise.Checked = false;
                            rbDepartmetWise.Checked = true;
                            // dept_CheckedChanged(null, null);
                            //ddldept.SelectedValue = dt.Rows[0].Field<string>("code");

                        }
                        txtempcode.Text = dt.Rows[0].Field<string>("emp_no");
                        txtempdesc.Text = dt.Rows[0].Field<string>("Employee");
                    }

                }
            }
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }
    }
    private void ResetControls(bool isDepartmentWise)
    {
        if(isDepartmentWise)
        {
            lblEntryType.InnerText = "Department";
            ddldept.SelectedValue = "00";
            ddldept.Visible = false;
            txtempdesc.Visible = true;
            txtempdesc.Enabled = false;
            txtempcode.Visible = true;
            txtempcode.Enabled = false;
            rfvemp.Enabled = true;
            rbEmployeeWise.Enabled = false;
            rbDepartmetWise.Enabled = false;
            rbDepartmetWise.Checked = true;
            rbEmployeeWise.Checked = false;
          //  txtReason.Enabled = false;
        }
        else
        {
            lblEntryType.InnerText = "Employee";
            ddldept.Visible = false;
            txtempdesc.Visible = true;
            txtempdesc.Enabled = true;
            txtempcode.Visible = true;
            txtempcode.Enabled = false;
            rfvemp.Enabled = true;
            rbEmployeeWise.Enabled = true;
            rbDepartmetWise.Enabled = false;
            rbDepartmetWise.Enabled = true;
            rbEmployeeWise.Checked = true;
           // txtReason.Enabled = true;
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsInsert(MySqlConnection _connection)
    {

        if(rbEmployeeWise.Checked)
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_porter_comm","emp_no=@code" )            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@code",txtempcode.Text.Trim())
        });
            if(validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Emp_no: {0} already exists.", txtempcode.Text.Trim()));
            }
        }
        else
        {
        //    var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
        //        Tuple.Create<string,string>("hr_penalty_fine","flag=@flag and FineDate=@FineDate and Remarks=@Remarks")            
        //}, _connection, new MySqlParameter[] {new MySqlParameter("@flag","D"),new MySqlParameter("@FineDate",_requestDate.SelectedDate),new MySqlParameter("@Remarks",txtReason.Text.Trim())
        //});
        //    if(validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        //    {
        //        throw new ArgumentException(string.Format("Department: {0} has a same entry on the selected date.", ddldept.SelectedItem.Text.Trim().ToDQuote()));
        //    }
            var listOfEmplyees = LCS.GetCurrentDepartmentEmployeesWithLoc(_connection, DateTime.Now, Convert.ToInt32(ddldept.SelectedValue.Trim()), 10);
            if(listOfEmplyees != null)
            {
                if(listOfEmplyees.Count > 0)
                {
                    var sqlQuery = string.Format(@"SELECT perDet.EMP_NO,perdet.NAME FROM hr_porter_comm inc INNER JOIN hr_employeepersonaldetail perDet ON trim(inc.emp_no)=perDet.EMP_NO
WHERE trim(inc.emp_no) in ({0}) ORDER BY perDet.EMP_NO LIMIT 1 ", string.Join(",", listOfEmplyees.Keys.ToList<string>().Select(a => a.ToSQuote())));
                    var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery);
                    if(resultSet != null)
                    {
                        if(resultSet.Rows.Count > 0)
                        {
                            throw new ArgumentException(string.Format("Emp_NO '{0}' : {1} has a same entry on the selected date.", resultSet.Rows[0]["EMP_NO"], resultSet.Rows[0]["NAME"].ToString().ToDQuote()));
                        }
                    }
                }
            }
        }



    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsInsert(con);

                string _penaltyID = LCS.GetID("hr_porter_comm", "Code");
                StringBuilder sqlQuery = new StringBuilder();
                sqlQuery.Append(@"INSERT INTO hr_porter_comm (code,emp_no,city_id,flag,CreatedBy,Created_Date,UpdatedBy,Updated_Date)
VALUES  ");

                List<MySqlParameter> _params = new List<MySqlParameter>();
                Dictionary<string, string> currentEmployees = new Dictionary<string, string>();




                if(rbDepartmetWise.Checked)
                {

                    currentEmployees = LCS.GetCurrentDepartmentEmployeesWithLoc(con, DateTime.Now, Convert.ToInt32(ddldept.SelectedValue.Trim()), 10);
                    int counter = 0;
                    foreach(var empKey in currentEmployees)
                    {

                        sqlQuery.Append("(");
                        int paramCount = _params.Count;
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, (int.Parse(_penaltyID) + counter++).ToString("000000")));//auto Generated ID

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, empKey.Key));//empNo

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, empKey.Value));//CityID

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, "D"));//Flag


                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));//createdBy

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));//createdDate
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));//UpdatedBy
                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));//UpdatedTime

                        sqlQuery.Append("),");
                    }
                    if(currentEmployees.Count > 0)
                    {
                        sqlQuery.Remove(sqlQuery.Length - 1, 1);
                        sqlQuery.Append(";");
                    }
                    else
                    {
                        throw new ArgumentException("There is no employee in selected department.");
                    }
                }
                else
                {
                    sqlQuery.Append("(@code,@emp_no,@city_id,@flag,@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date);");
                    _params.AddRange(new List<MySqlParameter>()
                        {
                            new MySqlParameter("@code",_penaltyID.Trim()),    
    new MySqlParameter("@flag","E"),
    new MySqlParameter("@CreatedBy",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now),
                        });


                    _params.Add(new MySqlParameter("@emp_no", txtempcode.Text.Trim()));
                    _params.Add(new MySqlParameter("@city_id", getcity(txtempcode.Text.Trim(), "E")));
                }


                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                if(noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);
                rbDepartmetWise.Focus();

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
            message("Database Error", true);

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
            message("Unknown Error", true);

        }
    }

    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {
        if(rbEmployeeWise.Checked)
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_porter_comm","emp_no=@emp_no and code<>@code" )            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@emp_no",txtempcode.Text.Trim()),new MySqlParameter("@code",txtCode.Text.Trim())
        });
            if(validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Emp_no: {0} has a same entry on the selected date.", txtempcode.Text.Trim()));
            }
        }
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                ValidateInputsForUpdate(con);


                string _sqlQuery = @"UPDATE hr_porter_comm 
SET
  emp_no =@emp
 ,city_id = @city_id
 ,flag =@flag
  ,CreatedBy =@CreatedBy
 ,Created_Date = @Created_Date
 ,UpdatedBy =@UpdatedBy
 ,Updated_Date =@Updated_Date
WHERE
  code =@code
;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            new MySqlParameter("@code",txtCode.Text.Trim()),    
    new MySqlParameter("@flag",rbDepartmetWise.Checked?"D":"E"),
    new MySqlParameter("@CreatedBy",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now),
                        };


                if(rbDepartmetWise.Checked)
                {
                    _sqlQuery = @"UPDATE hr_porter_comm SET UpdatedBy = @UpdatedBy,  Updated_Date = @Updated_Date WHERE code =@code;";
                    paramaters.Add(new MySqlParameter("@emp", txtempcode.Text.Trim()));
                }
                else
                {
                    paramaters.Add(new MySqlParameter("@emp", txtempcode.Text.Trim()));
                    paramaters.Add(new MySqlParameter("@city_id", getcity(txtempcode.Text.Trim(), rbDepartmetWise.Checked ? "D" : "E")));
                }


                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if(updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                ResetControls(false);
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);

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
            message("Database Error", true);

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
            message("Unknown Error", true);

        }

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
            {


                _transaction = con.BeginTransaction();
                if(LCS.CheckReferences("hr_penalty_fine", new Dictionary<string, object> { { "ID", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_penalty_fine where ID = @ID";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@ID",txtCode.Text.Trim()),
                        };
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if(noOfRecordsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record deleted Successfully", false);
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
            message("Database Error", true);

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
            message("Unknown Error", true);

        }

    }

    protected void dg1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        try
        {
            if(Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable) Session[page_id];
                if(_dataTable != null)
                {
                    if(_dataTable.Rows.Count > 0)
                    {
                        dg1.PageIndex = e.NewPageIndex;
                        dg1.DataSource = _dataTable;
                        dg1.DataBind();
                    }
                }
            }

        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Unknown Error.", true);
        }
    }


    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if(e.Row.RowType == DataControlRowType.DataRow)
        {
            Label _fineDate = (Label)e.Row.FindControl("lblFineDate");



            if(_fineDate != null)
            {
                if(!string.IsNullOrEmpty(_fineDate.Text))
                {
                    _fineDate.Text = DateTime.Parse(_fineDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }
    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
        lblEntryType.InnerText = "Department";
        ddldept.SelectedValue = "00";
        ddldept.Visible = true;
        rbDepartmetWise.Checked = true;
        rbEmployeeWise.Checked = false;
        txtempdesc.Visible = false;
        txtempcode.Visible = false;
        rfvdept.Enabled = true;
        rfvemp.Enabled = false;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
        lblEntryType.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        rbDepartmetWise.Checked = false;
        rbEmployeeWise.Checked = true;
        ddldept.Visible = false;
        txtempdesc.Visible = true;
        txtempcode.Visible = true;
        rfvdept.Enabled = false;
        rfvemp.Enabled = true;
        txtempdesc.Focus();
    }
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
                {


                    if(result[0].Split('~').Count()==2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                    {
                            txtempdesc.Text = result[0].Split('~')[1];
                        txtempcode.Text = result[1];
                        }
                        else
                        {
                            txtempdesc.Clear();
                            txtempcode.Clear();
                            txtempdesc.Focus();
                        }
                    }
                    else
                    {
                        txtempdesc.Clear();
                        txtempcode.Clear();
                        txtempdesc.Focus();
                    }
                }
                else
                {
                    txtempdesc.Clear();
                    txtempcode.Clear();
                    txtempdesc.Focus();
                }
            }
            else
            {
                txtempdesc.Clear();
                txtempcode.Clear();
                txtempdesc.Focus();
            }
        }
        catch
        {
            //do nothing.
        }
    }
    protected string getcity(string id, string flag)
    {
        string query = "";
        using (var con = DAL.GetConnection())
        {
            if (flag == "E")
            {
                query = "SELECT he.P_CITY_CODE FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + id + "'";
            }
            else
            {
                query = "SELECT hd.city_id FROM hr_department hd WHERE hd.Code='" + id + "'";
            }
            var result = DAL.ExecuteDataTable(con, CommandType.Text, query);
            if (result != null && result.Rows.Count > 0)
            {
                return result.Rows[0][0].ToString();
            }
            else
            {
                throw new ArgumentException("Employee or Deparment City has not defined yet.");
            }

        }

    }
}