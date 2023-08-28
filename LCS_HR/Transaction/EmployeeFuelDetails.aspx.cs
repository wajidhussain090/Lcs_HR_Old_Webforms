using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeFuelDetails : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Fuel Details";
        DataRow dr = LCS.checkrights("003", "002", "005");page_id = "003002005";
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
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();
                }
                else
                {
                    if(Request[txtToDate.UniqueID].Length > 0)
                    {
                        DateTime __toDate;
                        if(!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            if(DateTime.TryParse(Request[txtToDate.UniqueID],new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal,out __toDate))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = __toDate;
                            }
                            else
                            {
                                txtToDate.Text = "";
                                _ToDate.SelectedDate = null;
                            }
                        }
                        else
                        {
                            txtToDate.Text = "";
                            _ToDate.SelectedDate = null;
                        }
                    }
                    else if(string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;
                    }
                    if (txtFromDate.Enabled)
                        if (Request[txtFromDate.UniqueID].Length > 0)
                        {
                            txtFromDate.Text = Request[txtFromDate.UniqueID];
                            _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
    private static DataTable GetGridData(MySqlConnection con)
    {
        string sqlQury = $@"
SELECT
  emFuDet.`Code`,
  empDet.`Name`,
  empDet.emp_no,
  fDet.`Type`,
  DATE_FORMAT(emFuDet.FromDate,'%d/%m/%Y')FromDate,
  DATE_FORMAT(emFuDet.ToDate,'%d/%m/%Y')ToDate,
  emFuDet.`Fuel_Pday`,
  emFuDet.`Comments`
FROM `hr_employeefueldetails` emFuDet
  INNER JOIN `hr_employeepersonaldetail` empDet
    ON emFuDet.`emp_no` = empDet.`emp_no`
  INNER JOIN `hr_fueltype` fDet
    ON emFuDet.Fcode = fDet.`Code`
  INNER JOIN lcs_user_location lul
    ON empDet.P_CITY_CODE = lul.city_code
WHERE lul.UserID = {StateHelper.userid } AND `empDet`.`IsExecutive` = {(StateHelper.user_role == "023" ? 1 : 0)} ORDER BY emFuDet.`Code` DESC";
        return DAL.ExecuteDataTable(con,CommandType.Text,sqlQury);

    }
    protected void getdata()
    {
        try
        {
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            txtToDate.Enabled = false;
            txtToDate.Text = "";
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtEmployeeDescription.Enabled = true;

            txtFuelTypeDescription.Text = "";
            txtFuelTypeCode.Text = "";
            rdbPD.Checked = true;
            rdbFA.Checked = false;
            rdbFL.Checked = false;
            txtFuelPerDay.Text = "0";
            txtComments.Text = "";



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
            txtToDate.Enabled = true;
            LinkButton _fuelDetailCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.`Code`,
  hr.`Emp_No`,
  empdet.`NAME`,
  hr.fcode,
  fdet.`Type`,
  hr.`Fuel_Mode`,
  hr.`Fuel_Pday`,
  hr.`Comments`,
  hr.FromDate ,
hr.ToDate,
fcd.`FuelCardNo`,
fcd.`FuelCardName`
FROM
  `hr_employeefueldetails` hr 
  INNER JOIN `hr_employeepersonaldetail` empDet 
    ON hr.`Emp_No` = empdet.`EMP_NO` 
  INNER JOIN `hr_fueltype` fDet 
    ON hr.fcode = fdet.`Code` 
LEFT JOIN hr_fuelcarddetail fcd ON fcd.`Emp_No` = hr.`Emp_No` AND fcd.`ToDate` IS NULL
where hr.`Code`=@Code", new MySqlParameter("@Code",_fuelDetailCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _fuelDetailCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        txtFuelTypeCode.Text = dt.Rows[0]["fcode"].ToString();
                        txtFuelTypeDescription.Text = dt.Rows[0]["Type"].ToString();
                        txtCardName.Text = dt.Rows[0]["FuelCardName"].ToString();
                        txtCardNo.Text = dt.Rows[0]["FuelCardNo"].ToString();
                        if (dt.Rows[0]["Fuel_Mode"].ToString() == "PD")
                        {
                            rdbFA.Checked = false;
                            rdbFL.Checked = false;
                            rdbPD.Checked = true;
                        }
                        else if (dt.Rows[0]["Fuel_Mode"].ToString() == "FL")
                        {
                            rdbFA.Checked = false;
                            rdbPD.Checked = false;
                            rdbFL.Checked = true;
                        }
                        else
                        {
                            rdbPD.Checked = false;
                            rdbFL.Checked = false;
                            rdbFA.Checked = true;
                        }
                        txtFuelPerDay.Text = dt.Rows[0]["Fuel_Pday"].ToString();
                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
                        if (dt.Rows[0]["fromdate"] != DBNull.Value)
                        {
                            _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["fromdate"]);
                        }
                        else
                        {
                            txtFromDate.Text = "";
                        }
                        txtToDate.Text = "";
                        if(Convert.IsDBNull(dt.Rows[0]["ToDate"]))
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                        }
                        else
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["ToDate"]);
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
    private void ValidateInuptsInsert(MySqlConnection con)
    {
        //if (StateHelper.roleDesc != "Developers")
        if (StateHelper.isAdmin != "1")
        {
            if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtEmployeeCode.Text.Trim()).ToString("MM/dd/yyyy")))
            {
                throw new ArgumentException("Employee Entry Date is not matched.");
            }
        }

        if (LCS.IsExecutiveEmp(txtEmployeeCode.Text.Trim()) && StateHelper.user_role != "023")
        {
            throw new ArgumentException("You are not authorized for Executive Emp");
        }
        else if (!LCS.IsExecutiveEmp(txtEmployeeCode.Text.Trim()) && StateHelper.user_role == "023")
        {
            throw new ArgumentException("You are not authorized for this Emp");
        }

        var month = _FromDate.SelectedDate.Value.Month;
        var year = _FromDate.SelectedDate.Value.Year;
        if(!string.IsNullOrEmpty(txtToDate.Text))
        {
            DateTime _testToDate;
            if(DateTime.TryParse(txtToDate.Text.Trim(),new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal,out _testToDate))
            {
                if(_testToDate <= _FromDate.SelectedDate)
                {
                    txtToDate.Focus();
                    throw new ArgumentException("To date cannot be smaller or equal to From date.");
                }
            }
            else
            {
                throw new ArgumentException("Invalid date fromat.");
            }
        }
        string sqlQuery = @"SELECT empFuDet.Code FROM hr_employeefueldetails empFuDet
WHERE empFuDet.Emp_No=@Emp_No and empFuDet.ToDate is NULL LIMIT 1;";
        var lastRecordNo = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()));
        if(lastRecordNo != null && lastRecordNo != DBNull.Value)
        {
            string message = string.Format("You should update ToDate of record number \"{0}\" for selected employee.",lastRecordNo.ToString());
            throw new ArgumentException(message);
        }

        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                            new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeefueldetails", "EMP_NO=@EMP_NO and Fcode=@Fcode and YEAR(FromDate)=@year and MONTH(FromDate)=@month")}, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@Fcode", txtFuelTypeCode.Text.Trim()),new MySqlParameter("@year", year.ToString()), new MySqlParameter("@month", month.ToString()) }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee already has fuel allowance in selected month.");
        }


    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                /* Validation checking */
                ValidateInuptsInsert(con);

                string _fuelDetailCode = LCS.GetID("hr_employeefueldetails", "Code");
                string fuelmode = "";
                if (rdbPD.Checked) fuelmode = "PD"; else if (rdbFL.Checked) fuelmode = "FL"; else fuelmode = "FA";

                string _sqlQuery = @"INSERT INTO hr_employeefueldetails  
VALUES
  (
    @Code,
    @Fcode,
    @Emp_No,
    @Fuel_Pday,
    @Fuel_Mode,
    @fromdate,
    @todate,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                    
                         new MySqlParameter("@Code",_fuelDetailCode),
    new MySqlParameter("@Fcode",txtFuelTypeCode.Text.Trim()),
    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    new MySqlParameter("@Fuel_Pday",string.IsNullOrEmpty(txtFuelPerDay.Text)?DBNull.Value:(object) txtFuelPerDay.Text.Trim()),
    new MySqlParameter("@Fuel_Mode",fuelmode),
    new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",DBNull.Value),
    new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };


                _transaction = con.BeginTransaction();
                int noOfRowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
                _transaction.Commit();

                if (noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }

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

    private void ValidateInputsForUpdate(MySqlConnection con)
    {
        var month = _FromDate.SelectedDate.Value.Month;
        var year = _FromDate.SelectedDate.Value.Year;
        if(!string.IsNullOrEmpty(txtToDate.Text))
        {
            DateTime _testToDate;
            if(DateTime.TryParse(txtToDate.Text.Trim(),new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal,out _testToDate))
            {
                if(_testToDate <= _FromDate.SelectedDate)
                {
                    txtToDate.Focus();
                    throw new ArgumentException("To date cannot be smaller or equal to From date.");
                }
            }
        }
        string sqlQuery = @"SELECT empFuDet.Code FROM hr_employeefueldetails empFuDet
WHERE empFuDet.Emp_no=@Emp_no and empFuDet.ToDate IS NULL AND empFuDet.Code<>@Code LIMIT 1;";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@Code",txtCode.Text.Trim())            
            };
        object currentRecord = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,_params.ToArray());
        if(currentRecord != null && currentRecord != DBNull.Value)
        {
            throw new ArgumentException(string.Format("You've to update employee's current record.(i.e. Record # {0})",currentRecord));
        }
        /* Checking Whether employee exists or not */
        var employeeExistence = LCS.Exists(
                            new List<Tuple<string, string>>() { 
                                                   Tuple.Create<string, string>("hr_employeefueldetails", "EMP_NO=@EMP_NO and Fcode=@Fcode and YEAR(FromDate)=@year and MONTH(FromDate)=@month and code<>@code")}, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@Fcode", txtFuelTypeCode.Text.Trim()), new MySqlParameter("@Code", txtCode.Text.Trim()),new MySqlParameter("@year", year.ToString()), new MySqlParameter("@month", month.ToString()) }
                                               );

        if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee already has fuel allowance in selected month.");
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
                string fuelmode = "";
                if (rdbPD.Checked) fuelmode = "PD"; else if (rdbFL.Checked) fuelmode = "FL"; else fuelmode = "FA";

                string _sqlQuery = @"UPDATE 
  hr_employeefueldetails 
SET  
  Fcode = @Fcode,
  Emp_No = @Emp_No,
  Fuel_Pday = @Fuel_Pday,
  Fuel_Mode = @Fuel_Mode,
  FromDate = @fromdate,
  ToDate = @ToDate,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;";

                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {                         
    new MySqlParameter("@Code",txtCode.Text.Trim()),
                            new MySqlParameter("@Fcode",txtFuelTypeCode.Text.Trim()),
    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    new MySqlParameter("@Fuel_Pday",string.IsNullOrEmpty(txtFuelPerDay.Text)?DBNull.Value:(object) txtFuelPerDay.Text.Trim()),
    new MySqlParameter("@Fuel_Mode",fuelmode),
    new MySqlParameter("@fromdate",_FromDate.SelectedDate),
    new MySqlParameter("@ToDate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:GetToDate(txtToDate.Text)),
    new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),                          
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())

                };

                LCS.AuditChanges(con,"hr_employeefueldetails","U",_params);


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
                ValidationForDelete(con);

                if (LCS.CheckReferences("hr_employeefueldetails", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }
                string qry = @"delete from hr_employeefueldetails where Code = @Code";
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                        };
                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())

                };

                _transaction = con.BeginTransaction();
                LCS.AuditChanges(con,"hr_employeefueldetails","D",_params);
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
    protected void rdbPD_CheckedChanged(object sender, EventArgs e)
    {
        if (rdbFA.Checked)
        {
            spanFuelPerDay.InnerText = "Amount";
        }
        else
        {
            spanFuelPerDay.InnerText = "Liter";
        }
    }
    private object GetToDate(string _toDate)
    {
        DateTime testDateTime;
        if(DateTime.TryParse(_toDate,new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal,out testDateTime))
        {
            return testDateTime;
        }
        else
        {
            txtToDate.Focus();
            throw new ArgumentException("Invalid Date.");
        }
        return DBNull.Value;
    }
    private void ValidationForDelete(MySqlConnection con)
    {
        string query = @"select Code  from hr_employeefueldetails 
 where Code>@code and Emp_no=@Emp_no and ToDate is NULL LIMIT 1";
        var lastActiveRecord = DAL.ExecuteScalar(
            con,CommandType.Text,query
            ,new MySqlParameter("@code",txtCode.Text.Trim())
            ,new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim())
            );
        if(lastActiveRecord != DBNull.Value && lastActiveRecord != null)
        {
            throw new ArgumentException(string.Format("You cannot delete this record.You have to update ToDate of record # {0}.",lastActiveRecord));
        }
    }
}