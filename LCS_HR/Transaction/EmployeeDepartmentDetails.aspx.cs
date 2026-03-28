using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using AjaxControlToolkit;
using System.Web.Services;

public partial class EmployeeDepartmentDetails : Page
{
     string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        if (new List<string> { "126", "159", "135", "125", "147","163", "166","171" }.Contains(StateHelper.userid))
        {
            Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Department Details";
        DataRow dr = LCS.checkrights("003", "002", "002");
        page_id = "003002002";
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
        else
        {
            Response.Redirect("~/home.aspx", false); Context.ApplicationInstance.CompleteRequest();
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
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

                    if (Request[txtToDate.UniqueID]!=null&& Request[txtToDate.UniqueID].Length > 0)
                    {
                        DateTime __toDate;
                        if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out __toDate))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = __toDate;
                            }
                        }

                    }
                    else if (string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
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
                //acetxtDepartmentDescription.ContextKey = txtEmployeeCode.Text;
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
        return DAL.ExecuteDataTable(con,CommandType.Text, @"SELECT
                                    hr.Code,
                                    hr.emp_no,
                                    empDet.Name,
                                    hr.DeptCode,
                                   dept.FullName AS departmentName,
                                    hr.FromDate,
                                    hr.ToDate
                                  FROM hr_employeedepartmentdetails hr
                                    INNER JOIN hr_employeepersonaldetail empDet
                                      ON hr.emp_no = empDet.emp_no
                                    INNER JOIN `hr_subdepartment` dept
                                      ON hr.DeptCode = dept.`SDID`
                                 INNER JOIN hr_city c ON empDet.`P_CITY_CODE` = c.Code
                                  INNER JOIN lcs_user_location lul ON empDet.`P_CITY_CODE` = lul.city_code
                                    WHERE  empDet.`LEFT_DATE` IS NULL AND lul.userid='" + StateHelper.userid + "' ORDER BY hr.`Code` DESC");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            //txtDepartmentDescription.Text = "";
            //txtDepartmentCode.Text = "";
            ddldept.SelectedValue = "0";
            ddlSubDepartments.SelectedValue = "0";
            txtComments.Text = "";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if(dt != null)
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
                Session[page_id] = dt;

            }
            BindBussinessUnitCombo();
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
            LinkButton deptDetailCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.`Code`,
  hr.`Emp_No`,
  empdet.`NAME`,
  p.`BUID`,
  p.`PDID`,
  hr.`DeptCode`,
  hr.`FromDate`,
  hr.`ToDate` ,
hr.Comments 
FROM
  `hr_employeedepartmentdetails` hr 
  INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No`=empdet.`EMP_NO`
  INNER JOIN `hr_subdepartment` dept ON hr.`DeptCode`=dept.`SDID`
INNER JOIN `hr_parentdepartment` p ON p.`PDID` = dept.`ParentID`

WHERE hr.code =@Code", new MySqlParameter("@Code",deptDetailCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = deptDetailCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        // txtDepartmentDescription.Text  = dt.Rows[0]["departmentName"].ToString();
                       ddlBU.SelectedValue = dt.Rows[0]["BUID"].ToString();
                        ddlBU_SelectedIndexChanged(null,null);
                     ddldept.SelectedValue = dt.Rows[0]["PDID"].ToString();
                        ddldept_SelectedIndexChanged(null, null);
                        ddlSubDepartments.SelectedValue = dt.Rows[0]["DeptCode"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["FromDate"]);
                        txtToDate.Text = "";

                        if (Convert.IsDBNull(dt.Rows[0]["ToDate"]))
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                        }
                        else
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["ToDate"]);
                        }


                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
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
    private void ValidateInuptsInsert(MySqlConnection con)
    {
        DataSet _dataSetResults = new DataSet();

        // *** Check Department Strength ***//
       
       
            _dataSetResults.Tables.Add(LCS.GetDepartmentStrength(DAL.GetConnection(),ddldept.SelectedValue,ddlSubDepartments.SelectedValue,ddlCity.SelectedValue));
            if (Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][0]) >= Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][1]))
            {
                throw new ArgumentException("Selected Department Strength is exceed, Department strength set to " + Convert.ToInt16(_dataSetResults.Tables[0].Rows[0][1]));
            }
        
        //if (StateHelper.roleDesc != "Developers")
        if (StateHelper.isAdmin != "1")
        {
            if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtEmployeeCode.Text.Trim()).ToString("MM/dd/yyyy")))
            {
                throw new ArgumentException("Employee Entry Date is not matched.");
            }
        }

        if (!string.IsNullOrEmpty(txtToDate.Text))
        {
            DateTime _testToDate;
            if (DateTime.TryParse(txtToDate.Text.Trim(), new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out _testToDate))
            {
                if (_testToDate <= _FromDate.SelectedDate)
                {
                    txtToDate.Focus();
                    throw new ArgumentException("To date cannot be smaller or equal to From date.");
                }
            }
        }
        //** check employee posting city and department city.
       /* var postingcity = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.P_CITY_CODE  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + txtEmployeeCode.Text.Trim() + "'");
        var deptcity = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hd.city_id FROM hr_department hd WHERE hd.Code='" + txtDepartmentCode.Text.Trim() + "'");
        if (postingcity != null && deptcity != null)
        {
            if (postingcity.ToString() != deptcity.ToString())
            {
                throw new ArgumentException("Posting City and Department City not matched.");
            }

        }
        else
        {
            throw new ArgumentException("posting City and Department City code not found.");
        }*/




        DateTime? latestTime = null;

        /* Checking if employee exists*/
        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME")
            }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()) });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }


        /* Checking for latest date of contract*/
        var sqlQuery = @"SELECT FromDate FROM hr_employeedepartmentdetails WHERE Emp_No=@Emp_No
ORDER BY CODE DESC 
LIMIT 0,1

";
        var lastCategoryDate = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()) });

        if (lastCategoryDate != null)
        {
            latestTime = Convert.ToDateTime(lastCategoryDate);
        }

        if (latestTime.HasValue)
        {
            if (_FromDate.SelectedDate <= latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
            }
            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
            }
        }



    }
    private DataTable GetLatestEmpDeptDetails(MySqlConnection con, string emp_id)
    {

        string sqlQuery = @" SELECT  Code,DeptCode FROM   hr_employeedepartmentdetails where Emp_No=@Emp_No and ToDate is null  limit 0,1";
        var latestEmpoyeeDetails = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter("@Emp_No", emp_id));

        return latestEmpoyeeDetails;


    }
    private string GetEmployeeDeptDetailID(MySqlConnection con, string emloyeeNo, bool insert = true)
    {
        string returnResult = "";
        var sqlQuery = "";
        if (insert)
            sqlQuery = @"SELECT CODE FROM  `hr_employeedepartmentdetails`
WHERE `EMP_NO`=@EMP_NO
ORDER BY `CODE` DESC
LIMIT 0,1";
        else
        {
            sqlQuery = @"SELECT CODE FROM  `hr_employeedepartmentdetails`
WHERE `EMP_NO`=@EMP_NO and code<>@code
ORDER BY `CODE` DESC
LIMIT 0,1";
        }
        var latestCode = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter("@EMP_NO", emloyeeNo), new MySqlParameter("@Code", txtCode.Text.Trim()));
        if (latestCode != null)
        {
            returnResult = latestCode.ToString();
        }
        return returnResult;
    }
    private object GetToDate(string _toDate)
    {
        DateTime testDateTime;
        if (DateTime.TryParse(_toDate, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out testDateTime))
        {
            return testDateTime;
        }
        return DBNull.Value;
    }
    private void BindBussinessUnitCombo()
    {

        using (var _connection = DAL.GetConnection())
        {
            DataTable bussinessUnit = LCS.GetBussinessUnit(_connection);
            DataRow row = bussinessUnit.NewRow();
            row[1] = "Please Select";
            row[0] = "0";
            bussinessUnit.Rows.InsertAt(row, 0);
            if (bussinessUnit != null)
            {
                ddlBU.DataTextField = "Name";
                ddlBU.DataValueField = "BUID";
                ddlBU.DataSource = bussinessUnit;
                ddlBU.DataBind();
            }
        }
    }
    private void BindParentDept()
    {
        using (var con = DAL.GetConnection())
        {

            var ParentDeptList = LCS.GetParentDepartmentsByID(con, 1, Convert.ToInt32(ddlBU.SelectedValue.Trim()), true,"Please Select");


            ddldept.DataTextField = "PDName";
            ddldept.DataValueField = "PDID";
            ddldept.DataSource = ParentDeptList;
            ddldept.DataBind();


        }
    }

    private void BindSubDept()
    {
        using (var con = DAL.GetConnection())
        {

            var SubDeptList = LCS.GetSubDepartmentsByID(con, Convert.ToInt32(ddldept.SelectedValue.Trim()), true,"Please Select");


            ddlSubDepartments.DataTextField = "FullName";
            ddlSubDepartments.DataValueField = "SDID";
            ddlSubDepartments.DataSource = SubDeptList;
            ddlSubDepartments.DataBind();


        }
    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                /* Getting latest Dept Code ID for Update */

                DataTable latestEmpDetail_dt = GetLatestEmpDeptDetails(con, txtEmployeeCode.Text.Trim());
                string latestEmployeedeptDetailCode = "";
                string lastDepartmentCode = "";

                if (latestEmpDetail_dt != null)
                {

                    if (latestEmpDetail_dt.Rows.Count > 0)
                    {
                        latestEmployeedeptDetailCode = latestEmpDetail_dt.Rows[0]["Code"].ToString();
                        lastDepartmentCode = latestEmpDetail_dt.Rows[0]["DeptCode"].ToString();
                    }
                }

                if (!string.IsNullOrEmpty(lastDepartmentCode))
                {
                    if (lastDepartmentCode.Equals(ddlSubDepartments.SelectedValue.Trim(), StringComparison.InvariantCultureIgnoreCase))
                    {
                        throw new ArgumentException(string.Format("Employee is already working in \"{0}\"", ddlSubDepartments.SelectedItem.Text.Trim()));
                    }
                }

                /* Validation checking */
                ValidateInuptsInsert(con);

                string _deptDetailCode = LCS.GetID("hr_employeedepartmentdetails", "Code");
                string _sqlQuery = @"INSERT INTO hr_employeedepartmentdetails 
VALUES
  (
    @Code,
    @Emp_No,
    @DeptCode,
    @FromDate,
    @ToDate,
    @Comments,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                    
                          new MySqlParameter("@Code",_deptDetailCode),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:GetToDate(txtToDate.Text)),
                          new MySqlParameter("@DeptCode",string.IsNullOrEmpty(ddlSubDepartments.SelectedValue.Trim())?DBNull.Value:(object) ddlSubDepartments.SelectedValue.Trim()),
                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text.Trim())?DBNull.Value:(object)txtComments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                /* Updating record if there is any previous contract exists */
                if (!string.IsNullOrEmpty(latestEmployeedeptDetailCode))
                {
                    _sqlQuery += "Update hr_employeedepartmentdetails set ToDate=@toDateLast where code=@latestDeptDetailCode;";
                    paramaters.Add(new MySqlParameter("@latestDeptDetailCode", latestEmployeedeptDetailCode));
                    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }

                _transaction = con.BeginTransaction();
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
        //DataSet _dataSetResults = new DataSet();

        //// *** Check Department Strength ***//
        //_dataSetResults.Tables.Add(LCS.GetDepartmentStrength(DAL.GetConnection(), ddldept.SelectedValue.Trim(), ddlSubDepartments.SelectedValue, ddlCity.SelectedValue));
        //if (Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][0]) >= Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][1]))
        //{
        //    throw new ArgumentException("Selected Department Strength is exceed, Department strength set to " + Convert.ToInt16(_dataSetResults.Tables[0].Rows[0][1]));
        //}
        DataSet _dataSetResults = new DataSet();

        // *** Check Department Strength ***//
      
            _dataSetResults.Tables.Add(LCS.GetDepartmentStrength(DAL.GetConnection(), ddldept.SelectedValue,ddlSubDepartments.SelectedValue, ddlCity.SelectedValue));
            if (Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][0]) >= Convert.ToInt32(_dataSetResults.Tables[0].Rows[0][1]))
            {
                throw new ArgumentException("Selected Department Strength is exceed, Department strength set to " + Convert.ToInt16(_dataSetResults.Tables[0].Rows[0][1]));
            }
        
        if (!string.IsNullOrEmpty(txtToDate.Text))
        {
            DateTime _testToDate;
            if (DateTime.TryParse(txtToDate.Text.Trim(), new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out _testToDate))
            {
                if (_testToDate <= _FromDate.SelectedDate)
                {
                    txtToDate.Focus();
                    throw new ArgumentException("To date cannot be smaller or equal to From date.");
                }
            }
        }

        //DateTime? latestTime = null;

        /* Checking if employee exists*/
        var validations = LCS.Exists(new List<Tuple<string, string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME"),
                Tuple.Create<string,string>("hr_employeedepartmentdetails","code=@code and todate IS NOT NULL")
            
        
        }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())
        ,new MySqlParameter("@code",txtCode.Text.Trim())
        ,new MySqlParameter("@ToDate",DBNull.Value)
        
        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }

        if (validations.Tables[1].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("You cannot delete this record.You have to update or delete employee's current department detail record.");
        }


        /* Checking for latest date of contract*/
        var sqlQuery = @"SELECT FromDate FROM hr_employeedepartmentdetails WHERE Emp_No=@Emp_No and code<>@code
ORDER BY CODE DESC 
LIMIT 0,1

";

        DateTime? latestTime = null;
        var lastCategoryDate = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@code", txtCode.Text.Trim()) });

        if (lastCategoryDate != null)
        {
            latestTime = Convert.ToDateTime(lastCategoryDate);
        }

        if (latestTime.HasValue)
        {
            if (_FromDate.SelectedDate <= latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
            }
            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
            {
                txtFromDate.Focus();
                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
            }
        }
        //** check employee posting city and department city.
        sqlQuery = "";
      /*  var postingcity = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.P_CITY_CODE  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + txtEmployeeCode.Text.Trim() + "'");
        var deptcity = DAL.ExecuteScalar(con, CommandType.Text, "SELECT hd.city_id FROM hr_department hd WHERE hd.Code='"+txtDepartmentCode.Text.Trim()+"'");
        if (postingcity != null && deptcity != null)
        {
            if (postingcity.ToString() != deptcity.ToString())
            {
                throw new ArgumentException("Posting City and Department City not matched.");
            }
            
        }
        else
        {
            throw new ArgumentException("posting City and Department City code not found.");
        }
      */


    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                string _sqlQuery = string.Empty;
                string latestEmployeeDepartmentCode = string.Empty;
               ValidateInputsForUpdate(con);
                /* Getting latest Contract ID for Update */
                DataTable deptDet = GetLatestEmpDeptDetails(con, txtEmployeeCode.Text.Trim());
                latestEmployeeDepartmentCode = deptDet.Rows[0]["Code"].ToString();
                if (deptDet!=null&& deptDet.Rows.Count>0)
                {
                    if (deptDet.Rows[0]["DeptCode"].ToString() != ddlSubDepartments.SelectedValue.ToString())
                    {
                         _sqlQuery = @"Update hr_employeedepartmentdetails Set ToDate = Now(), UpdatedBy = @UpdatedBy, Updated_Date = @Updated_Date  Where Emp_no = @Emp_No And ToDate Is NUll;
SET @newAutoCode = (SELECT RIGHT(CONCAT('000000',MAX(CODE)+ 1),6) AS CODE FROM `hr_employeedepartmentdetails`);
INSERT INTO `hr_employeedepartmentdetails` (`CODE`,`Emp_No`,`DeptCode`,`FromDate`,Comments ,`CreatedBy`,`Created_Date`,`UpdatedBy`,`Updated_Date`)
VALUES (@newAutoCode,@Emp_no,@DeptCode,@fromdate, @Comments,'" + StateHelper.userid + "',Now(), '" + StateHelper.userid + "',Now());";
                    }
                    else
                    {
                         latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con, txtEmployeeCode.Text.Trim(), false);
                                            _sqlQuery = @"UPDATE 
                      hr_employeedepartmentdetails 
                    SET  
                      Emp_No = @Emp_No,
                      DeptCode = @DeptCode,
                      FromDate = @FromDate,
                      ToDate = @ToDate,
                      Comments = @Comments,  
                      UpdatedBy = @UpdatedBy,
                      Updated_Date = @Updated_Date 
                    where CODE = @Code ;";
                    }
                }
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {                          
                         new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:GetToDate(txtToDate.Text)),
                          new MySqlParameter("@DeptCode",string.IsNullOrEmpty(ddlSubDepartments.SelectedValue.Trim())?DBNull.Value:(object) ddlSubDepartments.SelectedValue.Trim()),
                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text.Trim())?DBNull.Value:(object)txtComments.Text.Trim()),                          
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                /* Updating record if there is any previous contract exists */
                //if (!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                //{
                //    _sqlQuery += "Update hr_employeedepartmentdetails set ToDate=@toDateLast where code=@latestFuelCode;";
                //    paramaters.Add(new MySqlParameter("@latestFuelCode", latestEmployeeDepartmentCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                //}

                _transaction = con.BeginTransaction();
                /* Recording Changes before update */

                //var _params = new MySqlParameter[] {
                //    new MySqlParameter("@Code",txtCode.Text.Trim()),
                //    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                          
                //};

           //  LCS.AuditChanges(con,"hr_employeedepartmentdetails","U",_params);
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

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var zoneCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city c
            INNER JOIN `lcs_user_location` ul ON ul.`city_code`=c.`Code`
                       where   ul.`userid` = '{0}' ;", StateHelper.userid));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                ValidationForDelete(con);
                string latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con, txtEmployeeCode.Text.Trim(), false);

                List<MySqlParameter> _params = new List<MySqlParameter>();

                if (LCS.CheckReferences("hr_employeedepartmentdetails", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                string qry = "";
                if (!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                {
                    qry += "Update hr_employeedepartmentdetails set ToDate=@ToDateLatest where code=@CodeLatest;";


                    _params.Add(new MySqlParameter("@ToDateLatest", DBNull.Value));
                    _params.Add(new MySqlParameter("@CodeLatest", latestEmployeeDepartmentCode));

                }


                qry += @"delete from hr_employeedepartmentdetails where Code = @Code";
                _params.Add(new MySqlParameter("@Code", txtCode.Text.Trim()));


                _transaction = con.BeginTransaction();

                /* Recording Changes before Delete */

                var _params2 = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim())                          
                };

                LCS.AuditChanges(con,"hr_employeedepartmentdetails","D",_params2);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, _params.ToArray());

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

    private void ValidationForDelete(MySqlConnection con)
    {
        string query = @"select ToDate from hr_employeedepartmentdetails where code=@code";

        var isValide = DAL.ExecuteScalar(con, CommandType.Text, query, new MySqlParameter("@code", txtCode.Text.Trim()));

        if (isValide != DBNull.Value)
        {
            throw new ArgumentException("You cannot delete this record.You have to update or delete employee's current department detail record.");
        }
        query = @"select 1 from hr_employeedepartmentdetails where Emp_No=@emp_no AND code<>@code";

        isValide = DAL.ExecuteScalar(con, CommandType.Text, query, new MySqlParameter("@code", txtCode.Text.Trim()), new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()));

        if (isValide == null)
        {
            throw new ArgumentException("You cannot delete this record.Employee must be atleast in one department.");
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

    protected void ddlBU_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindParentDept();


    }
    protected void ddldept_SelectedIndexChanged(object sender, EventArgs e)
    {
        BindSubDept();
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
                    txtEmployeeDescription.Text = result[0].Split('~')[1];
                    txtEmployeeCode.Text = result[1];
                  //  txtDepartmentDescription.Focus();
                }
            }
        }
        catch
        {
            //do nothing.
        }
    }
    //protected void txtDepartmentDescription_TextChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        string[] result = LCS.SplitString(txtDepartmentDescription.Text.Trim());
    //        if (result != null)
    //        {
    //            if (result.Length == 2)
    //            {
    //                txtDepartmentDescription.Text = result[0];
    //                txtDepartmentCode.Text = result[1];
    //                txtFromDate.Focus();
    //            }
    //        }
    //    }
    //    catch
    //    {
    //        //do nothing.
    //    }
    //}
    protected void dg1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label fromDate = (Label)e.Row.FindControl("lblFromDate");
            Label toDate = (Label)e.Row.FindControl("lblToDate");


            if (fromDate != null && toDate != null)
            {
                if (!string.IsNullOrEmpty(fromDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
                if (!string.IsNullOrEmpty(toDate.Text))
                {

                    toDate.Text = DateTime.Parse(toDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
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

    //    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //    public static CascadingDropDownNameValue[] GetBU()
    //    {

    //        List<CascadingDropDownNameValue> _bussinessUnit = new List<CascadingDropDownNameValue>();

    //        using (var con = DAL.GetConnection())
    //        {
    //            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT bu.`BUID`,bu.`Name` FROM `lcs_setup`.`BusinessUnit` bu WHERE bu.`IsDeleted` =0 ORDER BY bu.`SOrder` ASC;"));
    //            while (reader.Read())
    //            {
    //                _bussinessUnit.Add(new CascadingDropDownNameValue(reader["Name"].ToString(), reader["BUID"].ToString()));
    //            }
    //        }


    //        return _bussinessUnit.ToArray();

    //    }
    //    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //    public static CascadingDropDownNameValue[] GetDepartments(string knownCategoryValues)
    //    {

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
    //                _departmentsList.Add(new CascadingDropDownNameValue(reader["PDName"].ToString(), reader["PDID"].ToString()));

    //            }
    //        }


    //        return _departmentsList.ToArray();

    //    }
    //    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    //    public static CascadingDropDownNameValue[] GetSubDepartments(string knownCategoryValues, string category)
    //    {

    //        List<CascadingDropDownNameValue> _SubdepartmentsList = new List<CascadingDropDownNameValue>();
    //        string sqlQuery = @"SELECT sd.`SDID`,sd.`FullName` AS SubDept FROM `hr_subdepartment` sd WHERE sd.`ParentID` = @pDeptID AND sd.`IsDeleted` =0 ORDER BY sd.`FullName`;";
    //        var PDID = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
    //        using (var con = DAL.GetConnection())
    //        {
    //            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@pDeptID", PDID["Department"]));
    //            while (reader.Read())
    //            {
    //                _SubdepartmentsList.Add(new CascadingDropDownNameValue(reader["SubDept"].ToString(), reader["SDID"].ToString()));

    //            }
    //        }


    //        return _SubdepartmentsList.ToArray();

    //    }

   
}