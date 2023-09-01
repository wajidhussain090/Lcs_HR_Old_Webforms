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
using AjaxControlToolkit;
using System.Web.Services;

public partial class Increment : Page
{
    string page_id = "";
    private List<BulkInsertionEmpIncrements> EmpIncrementList = new List<BulkInsertionEmpIncrements>();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Salary Increment";
        DataRow dr = LCS.checkrights("003", "001", "008"); page_id = "003001008";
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
        if (Session["userid"] != null)
        {

            try
            {
                pnlmessage.Visible = false;
                if (!IsPostBack)
                {
                    Session[page_id] = null;
                    bindCombo(ddldept);
                    getdata();
                    SetColumns();
                    buttonscheck();
                    emp_CheckedChanged(null, null);
                    trUploader.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;
                    btnBulkUpload.Visible = StateHelper.isAdmin != null && StateHelper.isAdmin == "1" ? true : false;

                }
                else
                {

                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _fromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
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
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddldept.ID)
        {
            dt = LCS.GetDepartments(DAL.GetConnection(), true);
        }


        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT
                                    inc.Code,
                                    inc.ID,
                                    (CASE LENGTH(TRIM(inc.ID))
                                    WHEN 14 THEN (SELECT
                                    NAME
                                    FROM hr_employeepersonaldetail
                                    WHERE emp_no = TRIM(inc.ID))
                                    END) AS 'Emp',
                                    (
                                    CASE inc.flag
                                    WHEN 'E' THEN 'Employee Wise' ELSE 'Department Wise'
                                    END
                                    ) AS 'flag',
                                    inc.type MODE,
                                    inc.FromDate,
                                    inc.Amount AS Basic,
                                    inc.Increment AS Gross
                                    FROM hr_increment inc INNER JOIN lcs_user_location lul ON lul.city_code=inc.city_id
                                     WHERE lul.userid='" + StateHelper.userid + "' ORDER BY  inc.Code desc");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtAmount.Text = "";
            txtcomments.Text = "";
            _fromDate.SelectedDate = StateHelper.workingdate;
          //  lblvouchertype.InnerText = "Department";
            //ddldept.SelectedValue = "";
            //ddldept.Visible = true;
            //txtempdesc.Visible = false;
            //txtempcode.Visible = false;
            //rfvdept.Enabled = true;
            //rfvemp.Enabled = false;
            rbDepartmetWise.Checked = true;
            rbEmployeeWise.Checked = false;
            spanCurrentSalary.Visible = false;
            txtCurrentSalary.Visible = false;

            rbDepartmetWise.Enabled = true;
            rbEmployeeWise.Enabled = true;
            txtFromDate.Enabled = true;
            txtempdesc.Enabled = true;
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
            LinkButton _incrementID = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT
 inc.Code,
  inc.ID,
  (CASE LENGTH(TRIM(inc.ID))
    WHEN 14 THEN (SELECT
      Name
    FROM hr_employeepersonaldetail
    WHERE emp_no = TRIM(inc.ID))
  END) AS 'Emp',
  inc.flag,
  inc.type,
  inc.FromDate,  
  inc.Amount,
  inc.Comments
FROM hr_increment inc
WHERE inc.code=@code;", new MySqlParameter("@code", _incrementID.Text.Trim()));
                buttonscheck();
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        ResetControls(dt.Rows[0].Field<string>("flag").Equals("D", StringComparison.InvariantCultureIgnoreCase));
                        decimal test;
                        txtCode.Text = dt.Rows[0].Field<string>("code");
                        if (dt.Rows[0].Field<string>("flag").Equals("E", StringComparison.InvariantCultureIgnoreCase))
                        {
                            //emp_CheckedChanged(null, null);
                            txtempcode.Text = dt.Rows[0].Field<string>("ID");
                            txtempdesc.Text = dt.Rows[0].Field<string>("Emp");


                        }
                        else
                        {

                            txtempcode.Text = dt.Rows[0].Field<string>("ID");
                            txtempdesc.Text = dt.Rows[0].Field<string>("Emp");

                            // ddldept.SelectedValue = dt.Rows[0].Field<string>("ID");

                        }
                        txtCurrentSalary.Text = LCS.GetCurrentSalary(con, dt.Rows[0].Field<string>("ID"), dt.Rows[0].Field<DateTime>("FromDate"), out test).ToString();
                        _fromDate.SelectedDate = dt.Rows[0].Field<DateTime>("FromDate");
                        txtAmount.Text = dt.Rows[0].Field<decimal>("amount").ToString();
                        ddlType.SelectedValue = dt.Rows[0].Field<string>("type").ToString();
                        txtcomments.Text = dt.Rows[0].Field<string>("Comments").ToString();
                    }

                }
            }

        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred", true);
        }
    }
    private void ResetControls(bool isDepartmentWise)
    {
        if (isDepartmentWise)
        {
            //lblvouchertype.InnerText = "Department";
            //ddldept.SelectedValue = "00";
            //ddldept.Visible = false;
            //txtempdesc.Visible = true;
            //txtempdesc.Enabled = false;
            //txtFromDate.Enabled = false;
            //txtempcode.Visible = true;
            //txtempcode.Enabled = false;
            //rfvemp.Enabled = true;
            divEmployee.Visible = false;
            divDept.Visible = true;
            spanCurrentSalary.Visible = true;
            txtCurrentSalary.Visible = true;
            txtCurrentSalary.Clear();
            rbEmployeeWise.Enabled = false;
            rbDepartmetWise.Enabled = false;
            rbDepartmetWise.Checked = true;
            rbEmployeeWise.Checked = false;
        }
        else
        {
            //lblvouchertype.InnerText = "Employee";
            //ddldept.Visible = false;
            //txtempdesc.Visible = true;
            //txtempdesc.Enabled = true;
            //txtempcode.Visible = true;
            //txtempcode.Enabled = false;
            //rfvemp.Enabled = true;
            divEmployee.Visible = true;
            divDept.Visible = false;
            txtFromDate.Enabled = true;
            spanCurrentSalary.Visible = true;
            txtCurrentSalary.Visible = true;
            txtCurrentSalary.Clear();
            rbEmployeeWise.Enabled = true;
            rbDepartmetWise.Enabled = false;
            rbDepartmetWise.Enabled = true;
            rbEmployeeWise.Checked = true;
        }
    }
    protected void btnreset_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsInsert(MySqlConnection _connection)
    {

        if (rbEmployeeWise.Checked)
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_increment","ID=@ID and fromDate=@fromDate")            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@ID",txtempcode.Text.Trim()),new MySqlParameter("@fromDate",_fromDate.SelectedDate)
        });

            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Emp_no: {0} has a same entry on the selected date.", txtempcode.Text.Trim()));
            }
        }
        else
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_increment","flag=@flag and fromDate=@fromDate")            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@flag","D"),new MySqlParameter("@fromDate",_fromDate.SelectedDate)
        });
            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(string.Format("Department: {0} has a same entry on the selected date.", ddldept.SelectedItem.Text.Trim().ToDQuote()));
            }
            var listOfEmplyees = LCS.GetCurrentDepartmentEmployeesWithLoc(_connection, _fromDate.SelectedDate.Value, Convert.ToInt32( ddldept.SelectedValue.Trim()), Convert.ToInt32(ddlSubDepartments.SelectedValue.Trim()));
            if (listOfEmplyees != null)
            {
                if (listOfEmplyees.Count > 0)
                {
                    var sqlQuery = string.Format(@"SELECT perDet.EMP_NO,perdet.NAME FROM hr_increment inc INNER JOIN hr_employeepersonaldetail perDet ON trim(inc.ID)=perDet.EMP_NO
WHERE trim(ID) in ({0}) AND fromDate=@fromDate ORDER BY perDet.EMP_NO LIMIT 1 ", string.Join(",", listOfEmplyees.Keys.ToList<string>().Select(a => a.ToSQuote())));
                    List<MySqlParameter> _params = new List<MySqlParameter>(){                    
                    new MySqlParameter("@fromDate",_fromDate.SelectedDate.Value)
                    };
                    var resultSet = DAL.ExecuteDataTable(_connection, CommandType.Text, sqlQuery, _params.ToArray());
                    if (resultSet != null)
                    {
                        if (resultSet.Rows.Count > 0)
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
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                /* Validation checking */
                ValidateInuptsInsert(con);//todo

                string incrementID = LCS.GetID("hr_increment", "Code");
                StringBuilder sqlQuery = new StringBuilder();
                sqlQuery.Append(@"
INSERT INTO hr_increment (code,ID,flag,type,City_id,fromDate,Amount,comments,CreatedBy,Created_Date,UpdatedBy,Updated_Date,Increment) 
VALUES  ");
                List<MySqlParameter> _params = new List<MySqlParameter>();
                Dictionary<string, string> currentEmployee = new Dictionary<string, string>();
                if (rbDepartmetWise.Checked)
                {
                    currentEmployee = LCS.GetCurrentDepartmentEmployeesWithLoc(con, _fromDate.SelectedDate.Value, Convert.ToInt32(ddldept.SelectedValue.Trim()), Convert.ToInt32(ddlSubDepartments.SelectedValue.Trim()));

                    int counter = 0;
                    foreach (var empKey in currentEmployee)
                    {

                        sqlQuery.Append("(");
                        int paramCount = _params.Count;

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, (int.Parse(incrementID) + counter++).ToString("00000000")));//auto Generated ID

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, empKey.Key));//empNo

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, "D"));//Flag

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, ddlType.SelectedValue));//Type - Increment or decrement

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, empKey.Value));//CityID

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, _fromDate.SelectedDate.Value));//fromDate

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, decimal.Parse(txtAmount.Text.Trim())));//Amount

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, txtcomments.Text.Trim()));//comments          

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));

                        sqlQuery.Append("@" + ++paramCount + ",");
                        _params.Add(new MySqlParameter("@" + paramCount, StateHelper.userid));
                        sqlQuery.Append("@" + ++paramCount);
                        _params.Add(new MySqlParameter("@" + paramCount, DateTime.Now));
                        sqlQuery.Append("),");
                    }
                    if (currentEmployee.Count > 0)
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
                    sqlQuery.Append("(@code,@ID,@flag,@type,@city_id,@fromDate,@Amount,@comments,@CreatedBy,@Created_Date,@UpdatedBy,@Updated_Date,@Amount)");
                    _params.AddRange(new List<MySqlParameter>(){
                            new MySqlParameter("@code",incrementID),    
                            new MySqlParameter("@flag",rbDepartmetWise.Checked?"D":"E"),
                            new MySqlParameter("@type",ddlType.SelectedValue),
                            new MySqlParameter("@fromDate",_fromDate.SelectedDate.Value),
                            new MySqlParameter("@Amount",decimal.Parse(txtAmount.Text.Trim())),
                            new MySqlParameter("@comments",txtcomments.Text.Trim()),
                            new MySqlParameter("@CreatedBy",StateHelper.userid),                            
                            new MySqlParameter("@Created_Date",DateTime.Now),
                            new MySqlParameter("@UpdatedBy",StateHelper.userid),
                            new MySqlParameter("@Updated_Date",DateTime.Now)});

                    _params.Add(new MySqlParameter("@ID", txtempcode.Text.Trim()));
                    _params.Add(new MySqlParameter("@city_id", getcity(txtempcode.Text.Trim(), "E")));

                }



                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery.ToString(), _params.ToArray());

                if (noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                txtFromDate.TextChanged -= txtFromDate_TextChanged;
                getdata();
                emp_CheckedChanged(null, null);
                buttonscheck();
                message("Record Saved Successfully", false);

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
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
                if (_transaction != null)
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
                if (_transaction != null)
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
    private void ValidateInputsForUpdate(MySqlConnection _connection)
    {
        if (rbEmployeeWise.Checked)
        {
            var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_increment","ID=@ID and fromDate=@fromDate and code<>@code")            
        }, _connection, new MySqlParameter[] {new MySqlParameter("@ID",txtempcode.Text.Trim()),new MySqlParameter("@fromDate",_fromDate.SelectedDate),new MySqlParameter("@code",txtCode.Text.Trim())
        });

            if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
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
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                ValidateInputsForUpdate(con);


                string _sqlQuery = @"
UPDATE 
  hr_increment 
SET  
  ID = @ID,
  flag = @flag,
  type = @type,
  city_id = @city_id,
  fromDate = @fromDate,  
  Amount = @Amount,
comments = @comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date ,
 Increment=@Amount
WHERE CODE = @code 
;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                            
    new MySqlParameter("@code",txtCode.Text.Trim()),
    new MySqlParameter("@flag",rbDepartmetWise.Checked?"D":"E"),
    new MySqlParameter("@type",ddlType.SelectedValue),
    new MySqlParameter("@fromDate",_fromDate.SelectedDate.Value),    
    new MySqlParameter("@Amount",decimal.Parse(txtAmount.Text.Trim())),    
    new MySqlParameter("@comments",txtcomments.Text.Trim()), 
    new MySqlParameter("@UpdatedBy",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                if (rbDepartmetWise.Checked)
                {
                    _sqlQuery = @"UPDATE   hr_increment SET      Amount = @Amount,    UpdatedBy = @UpdatedBy,  Updated_Date = @Updated_Date WHERE CODE = @code;";
                    paramaters.Add(new MySqlParameter("@ID", txtempcode.Text.Trim()));

                }
                else
                {
                    paramaters.Add(new MySqlParameter("@ID", txtempcode.Text.Trim()));
                    paramaters.Add(new MySqlParameter("@city_id", getcity(txtempcode.Text.Trim(), rbDepartmetWise.Checked ? "D" : "E")));

                }

                /* Recording Changes before update */

                    var _params = new MySqlParameter[] {
                    new MySqlParameter("@code",txtCode.Text.Trim())               
                };

                    LCS.AuditChanges(con,"hr_increment","U",_params);
                int updatedRecords = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                getdata();
                emp_CheckedChanged(null, null);
                buttonscheck();
                message("Record updated Successfully", false);

            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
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
                if (_transaction != null)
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
                if (_transaction != null)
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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {


                _transaction = con.BeginTransaction();
                if (LCS.CheckReferences("hr_increment", new Dictionary<string, object> { { "code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string deleteQuery = @"DELETE FROM hr_increment WHERE code=@code";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@code",txtCode.Text.Trim()),
                        };
                
                /* Recording Changes before Delete */                    

                    LCS.AuditChanges(con,"hr_increment","D",paramaters);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, paramaters);

                if (noOfRecordsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                emp_CheckedChanged(null, null);
                buttonscheck();
                message("Record deleted Successfully", false);
            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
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
                if (_transaction != null)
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
                if (_transaction != null)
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
            Label _fromDate = (Label)e.Row.FindControl("lblFromDate");

            if (_fromDate != null)
            {
                if (!string.IsNullOrEmpty(_fromDate.Text))
                {
                    _fromDate.Text = DateTime.Parse(_fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }

        }
    }
    protected void dept_CheckedChanged(object sender, EventArgs e)
    {
       // lblvouchertype.InnerText = "Department";
      //  ddldept.SelectedValue = "0";
        //ddldept.Visible = true;
        //txtempdesc.Visible = false;
        //txtempcode.Visible = false;
      //  rfvdept.Enabled = true;
      //  rfvemp.Enabled = false;
        spanCurrentSalary.Visible = false;
        txtCurrentSalary.Visible = false;
        txtCurrentSalary.Clear();
        rbEmployeeWise.Checked = false;
        rbDepartmetWise.Checked = true;
        rbEmployeeWise.Enabled = true;
        rbDepartmetWise.Enabled = true;
        divEmployee.Visible = false;
        divDept.Visible = true;
    }
    protected void emp_CheckedChanged(object sender, EventArgs e)
    {
       // lblvouchertype.InnerText = "Employee";
        txtempdesc.Text = "";
        txtempcode.Text = "";
        spanCurrentSalary.Visible = true;
        txtCurrentSalary.Visible = true;
        //ddldept.Visible = false;
        //txtempdesc.Visible = true;
        //txtempcode.Visible = true;
        //rfvdept.Enabled = false;
        //rfvemp.Enabled = true;
        txtCurrentSalary.Clear();
        rbEmployeeWise.Checked = true;
        rbDepartmetWise.Checked = false;
        rbEmployeeWise.Enabled = true;
        rbDepartmetWise.Enabled = true;
        divEmployee.Visible = true;
        divDept.Visible = false;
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


                    if (result[0].Split('~').Count() == 2)
                    {
                        if (LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];
                            decimal test;
                            var currentSalary = LCS.GetCurrentSalary(DAL.GetConnection(), result[1].Trim(), _fromDate.SelectedDate.Value, out test);
                            txtCurrentSalary.Text = currentSalary.ToString();

                            txtAmount.Focus();
                        }
                        else
                        {
                            txtempdesc.Clear();
                            txtempcode.Clear();
                            txtCurrentSalary.Clear();
                            txtempdesc.Focus();
                        }
                    }
                    else
                    {
                        txtempdesc.Clear();
                        txtempcode.Clear();
                        txtCurrentSalary.Clear();
                        txtempdesc.Focus();
                    }
                }
                else
                {
                    txtempdesc.Clear();
                    txtempcode.Clear();
                    txtCurrentSalary.Clear();
                    txtempdesc.Focus();
                }

            }
            else
            {
                txtempdesc.Clear();
                txtempcode.Clear();
                txtCurrentSalary.Clear();
                txtempdesc.Focus();
            }
        }
        catch (ArgumentException ex)
        {
            txtCurrentSalary.Clear();
            message(ex.Message, true);
        }
        catch
        {
            txtempdesc.Clear();
            txtempcode.Clear();
            txtCurrentSalary.Clear();
            txtempdesc.Focus();
        }
    }
    protected void txtFromDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrEmpty(txtempcode.Text))
            {
                return;
            }
            decimal test;
            var currentSalary = LCS.GetCurrentSalary(DAL.GetConnection(), txtempcode.Text.Trim(), _fromDate.SelectedDate.Value, out test);
            txtCurrentSalary.Text = currentSalary.ToString();
        }
        catch (Exception)
        {

            message("Unknown error occurred.", true);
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
                throw new ArgumentException("Employee or Department City has not defined yet.");
            }

        }

    }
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

    protected void bulkIncrementFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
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
            bulkIncrementFile.SaveAs(StateHelper.SignatureFilePath);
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
                    BulkInsertionEmpIncrements objModel = new BulkInsertionEmpIncrements();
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
                        objModel.EmpNO = (values[0] == string.Empty) ? null : values[0].Trim();
                        objModel.Type = (values[1] == string.Empty) ? null : values[1].Trim();
                        objModel.CityId = (values[2] == string.Empty) ? null : values[2].Trim();
                        objModel.Fromdate = (values[3] == string.Empty) ? null : values[3].Trim();
                        objModel.Amount = (string.IsNullOrEmpty(values[4])) ? 0 : Convert.ToDouble(values[4]);
                        objModel.Comments = (values[5] == string.Empty) ? null : values[5];

                        EmpIncrementList.Add(objModel);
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
                        for (int i = 0; i < EmpIncrementList.Count; i++)
                        {
                            string sqlQuery = @"SELECT LEFT_DATE FROM hr_employeepersonaldetail emp WHERE emp.EMP_NO= '" + EmpIncrementList[i].EmpNO + "'; ";
                            var queryResult = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery);
                            bool ISEmpExist = queryResult == DBNull.Value ? true : false;
                            if (ISEmpExist)
                            {

                                string _sqlQuery = @"

SET @CID = (SELECT RIGHT(CONCAT('000000',MAX(Code)+ 1),8) AS Code FROM `hr_increment`);
INSERT INTO hr_increment " +
    " VALUES(@CID,'" + EmpIncrementList[i].EmpNO + "','E','" + EmpIncrementList[i].Type + "','" + EmpIncrementList[i].CityId + "','" + EmpIncrementList[i].Fromdate + "'," + EmpIncrementList[i].Amount + ",'" + EmpIncrementList[i].Comments + "',1," +
    "'" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "', '" + StateHelper.userid + "','" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "', "+ EmpIncrementList[i].Amount + ") ;";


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

    protected void btnApprovedUnApproved_Click(object sender, EventArgs e)
    {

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
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues)
    {

        List<CascadingDropDownNameValue> _departmentsList = new List<CascadingDropDownNameValue>();
        var bUnit = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        string sqlQuery = $@"SELECT pd.`PDID`,pd.`PDName` FROM `hr_parentdepartment` pd
WHERE pd.`CompanyId` = 1 AND pd.`BUID` = {bUnit["BUnit"]} AND pd.`IsDeleted` =0
ORDER BY pd.`PDName` ASC";

        using (var con = DAL.GetConnection())
        {

            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery);
            while (reader.Read())
            {
                _departmentsList.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));

            }
        }


        return _departmentsList.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetSubDepartments(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _SubdepartmentsList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT sd.`SDID`,sd.`FullName` AS SubDept FROM `hr_subdepartment` sd WHERE sd.`ParentID` = @pDeptID AND sd.`IsDeleted` =0 ORDER BY sd.`FullName`;";
        var PDID = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@pDeptID", PDID["Department"]));
            while (reader.Read())
            {
                _SubdepartmentsList.Add(new CascadingDropDownNameValue(reader["SubDept"].ToString(), reader["SDID"].ToString()));

            }
        }


        return _SubdepartmentsList.ToArray();

    }
}

class BulkInsertionEmpIncrements
{
    public int RowNumber { get; set; }
    public string EmpNO { get; set; }
    public string Type { get; set; }
    public string CityId { get; set; }
    public string Fromdate { get; set; }
    public double Amount { get; set; }
    public string Comments { get; set; }
}