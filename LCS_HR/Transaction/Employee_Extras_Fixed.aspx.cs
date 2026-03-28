using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using OfficeOpenXml;

public partial class exmployeeextrasfixed : Page
{
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Extras Fixed";
        DataRow dr = LCS.checkrights("003", "002", "010"); page_id = "003002010";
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
        if (Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if (!IsPostBack)
                {
                    if (Session["UploadSuccessMessage"] != null)
                    {
                        lblMessage.Text = Session["UploadSuccessMessage"].ToString();
                        lblMessage.Visible = true;

                        Session.Remove("UploadSuccessMessage");
                    }
                    Session[page_id] = null;
                    getdata();
                    SetColumns();
                    buttonscheck();

                }
                else
                {

                    if (Request[txtToDate.UniqueID].Length > 0)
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
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT
                                    pt.`Code`,
                                    pt.`Emp_No`,
                                    empdet.`NAME`,
                                    pt.`FromDate`,
                                    pt.`ToDate`,
                                    pt.`Amount`
                                  FROM
                                    `hr_employee_extras_fixed` pt INNER JOIN `hr_employeepersonaldetail` empDet ON pt.`Emp_No`=empdet.`EMP_NO`
                                  INNER JOIN lcs_user_location lul ON lul.city_code= empDet.P_CITY_CODE WHERE lul.userid='" + StateHelper.userid + "' ORDER BY pt.`Code` DESC");
    }
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            Txtamount.Text = "";
            txtComments.Text = "";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            txtToDate.Text = "";
            txtToDate.Enabled = false;
            BindExtraTypeDDL();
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
            LinkButton PtCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  PT.`Code`,
  PT.`Emp_No`,
  empdet.`NAME`,
PT.Extra_TypeID,
  PT.`Amount`,
  PT.`FromDate`,  
PT.ToDate,
PT.Comments 
FROM
  `hr_employee_extras_fixed` PT INNER JOIN `hr_employeepersonaldetail` empDet ON PT.`Emp_No`=empdet.`EMP_NO`
where PT.`Code`=@Code", new MySqlParameter("@Code", PtCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = PtCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        Txtamount.Text = dt.Rows[0]["Amount"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["FromDate"]);

                        if (Convert.IsDBNull(dt.Rows[0]["ToDate"]))
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                        }
                        else
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["ToDate"]);
                        }

                        ddlExtraType.SelectedValue = "4";
                        ddlExtraType.Enabled = false;
                        ddlExtraType_SelectedIndexChanged(null, null);
                        ddlExtraSubType.SelectedValue = dt.Rows[0]["Extra_TypeID"].ToString();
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
            else
            {
                throw new ArgumentException("Invalid date fromat.");
            }
        }




        //DateTime? latestTime = null;

        /* Checking if employee exists*/
        var isEmployeeExists = LCS.Exists(new List<Tuple<string, string>>(){
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME")
            }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()) });

        if (isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }



        string sqlQuery = @"SELECT exFix.Code FROM hr_employee_extras_fixed exFix
WHERE exFix.Emp_no=@Emp_no and exFix.ToDate is NULL limit 1
";

        var lastRecordNo = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter("@Emp_no", txtEmployeeCode.Text.Trim()));
        if (lastRecordNo != null && lastRecordNo != DBNull.Value)
        {
            string message = string.Format("You should update ToDate of record number \"{0}\" for selected employee.", lastRecordNo);
            throw new ArgumentException(message);
        }



        /* Checking for latest date of contract*/
        //        var sqlQuery = @"SELECT FromDate FROM hr_employee_extras_fixed WHERE Emp_No=@Emp_No
        //ORDER BY CODE DESC 
        //LIMIT 0,1

        //";
        //        var lastCategoryDate = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter[] { new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()) });

        //        if(lastCategoryDate != null)
        //        {
        //            latestTime = Convert.ToDateTime(lastCategoryDate);
        //        }

        //        if(latestTime.HasValue)
        //        {
        //            if(_FromDate.SelectedDate <= latestTime.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"",latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
        //            }
        //            if(_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.",latestTime.Value.ToString("dd/MM/yyyy")));





    }
    protected void BindExtraTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT `ETId`,`ExtraType` FROM `hr_extratype`  WHERE ParentId = 0 AND `IsDeleted` = 0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    ddlExtraType.DataSource = dt;
                    ddlExtraType.DataTextField = "ExtraType";
                    ddlExtraType.DataValueField = "ETId";
                    ddlExtraType.DataBind();
                    ddlExtraType.SelectedValue = "4";
                    ddlExtraType.Enabled = false;
                    ddlExtraType_SelectedIndexChanged(null, null);
                }

            }


        }
    }
    protected void BindExtraSubTypeDDL(int pId)
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, $@"SELECT `ETId`,`ExtraType` FROM `hr_extratype`  WHERE ParentId = {pId} AND `IsDeleted` = 0 ORDER BY `OrderBy` ASC;");
            if (dt != null)
            {

                ddlExtraSubType.DataSource = dt;
                ddlExtraSubType.DataTextField = "ExtraType";
                ddlExtraSubType.DataValueField = "ETId";
                ddlExtraSubType.DataBind();


            }


        }
    }

    private DataTable GetLatestDetails(MySqlConnection con, string emp_id)
    {

        string sqlQuery = @" SELECT  Code FROM   hr_employee_extras_fixed where Emp_No=@Emp_No and ToDate is null  
 limit 0,1";
        var latestEmpoyeeDetails = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, new MySqlParameter("@Emp_No", emp_id));

        return latestEmpoyeeDetails;


    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                //DataTable latestEmpDetail_dt = GetLatestDetails(con,txtEmployeeCode.Text.Trim());
                //string latestCode = "";

                //if(latestEmpDetail_dt != null)
                //{

                //    if(latestEmpDetail_dt.Rows.Count > 0)
                //    {
                //        latestCode = latestEmpDetail_dt.Rows[0]["Code"].ToString();
                //    }
                //}
                /* Validation checking */


                // comment below line date 09-jan-2024
                //  ValidateInuptsInsert(con);

                string _deptDetailCode = LCS.GetID("hr_employee_extras_fixed", "Code");
                string _sqlQuery = @"INSERT INTO hr_employee_extras_fixed 
VALUES
  (
    @Code,
    @Emp_No,
    @FromDate,
    @ToDate,
    @ETID,
    @Amount,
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
                          new MySqlParameter("@todate",DBNull.Value),
                          new MySqlParameter("@ETID",ddlExtraSubType.SelectedValue.ToString()),
                          new MySqlParameter("@Amount",Txtamount.Text.Trim()),
                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text.Trim())?DBNull.Value:(object)txtComments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                /* Updating record if there is any previous contract exists */
                //if(!string.IsNullOrEmpty(latestCode))
                //{
                //    _sqlQuery += "Update hr_employee_extras_fixed set ToDate=@toDateLast where code=@latestDeptDetailCode;";
                //    paramaters.Add(new MySqlParameter("@latestDeptDetailCode",latestCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast",_FromDate.SelectedDate.Value.AddDays(-1)));
                //}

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

        string sqlQuery = @"SELECT empFixEx.Code FROM hr_employee_extras_fixed empFixEx
WHERE empFixEx.Emp_no=@Emp_no and empFixEx.ToDate IS NULL AND empFixEx.Code<>@Code LIMIT 1;";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@Code",txtCode.Text.Trim())
            };


        object currentRecord = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
        //if(currentRecord != null && currentRecord != DBNull.Value)
        //{
        //    throw new ArgumentException(string.Format("You've to update employee's current record.(i.e. Record # {0})",currentRecord));
        //}


        //DateTime? latestTime = null;

        /* Checking if employee exists*/
        var validations = LCS.Exists(new List<Tuple<string, string>>(){
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME")


        }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())

        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }

        //        if(validations.Tables[1].Rows[0][0].ToString().Equals("1",StringComparison.OrdinalIgnoreCase))
        //        {

        //            txtEmployeeDescription.Focus();
        //            throw new ArgumentException("You cannot delete this record.You have to update or delete employee's current department detail record.");
        //        }


        /* Checking for latest date of contract*/
        //        var sqlQuery = @"SELECT FromDate FROM hr_employee_extras_fixed WHERE Emp_No=@Emp_No and code<>@code
        //ORDER BY CODE DESC 
        //LIMIT 0,1

        //";

        //        DateTime? latestTime = null;
        //        var lastCategoryDate = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter[] { new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),new MySqlParameter("@code",txtCode.Text.Trim()) });

        //        if(lastCategoryDate != null)
        //        {
        //            latestTime = Convert.ToDateTime(lastCategoryDate);
        //        }

        //        if(latestTime.HasValue)
        //        {
        //            if(_FromDate.SelectedDate <= latestTime.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"",latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
        //            }
        //            if(_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.",latestTime.Value.ToString("dd/MM/yyyy")));
        //            }
        //        }

    }
    private string GetEmployeeDeptDetailID(MySqlConnection con, string emloyeeNo, bool insert = true)
    {
        string returnResult = "";
        var sqlQuery = "";
        if (insert)
            sqlQuery = @"SELECT CODE FROM  `hr_employee_extras_fixed`
WHERE `EMP_NO`=@EMP_NO
ORDER BY `CODE` DESC
LIMIT 0,1";
        else
        {
            sqlQuery = @"SELECT CODE FROM  `hr_employee_extras_fixed`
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
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                //  ValidateInputsForUpdate(con);
                /* Getting latest Contract ID for Update */
                //string latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con,txtEmployeeCode.Text.Trim(),false);
                string _sqlQuery = @"UPDATE 
  hr_employee_extras_fixed 
SET  
  Emp_No = @Emp_No,
  Amount = @Amount,
  FromDate = @FromDate,
  ToDate = @ToDate,
Extra_TypeID = @ETID,
  Comments = @Comments,  
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
where CODE = @Code ;
";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                         new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:(object)_ToDate.SelectedDate),
                          new MySqlParameter("@ETID",ddlExtraSubType.SelectedValue.ToString()),
                          new MySqlParameter("@Amount",Txtamount.Text.Trim()),
                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text.Trim())?DBNull.Value:(object)txtComments.Text.Trim()),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                /* Updating record if there is any previous contract exists */
                //if(!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                //{
                //    _sqlQuery += "Update hr_employee_extras_fixed set ToDate=@toDateLast where code=@latestFuelCode;";
                //    paramaters.Add(new MySqlParameter("@latestFuelCode",latestEmployeeDepartmentCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast",_FromDate.SelectedDate.Value.AddDays(-1)));
                //}

                _transaction = con.BeginTransaction();
                /* Recording Changes before update */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(con, "hr_employee_extras_fixed", "U", _params);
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
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                //  ValidationForDelete(con);
                //string latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con,txtEmployeeCode.Text.Trim(),false);

                List<MySqlParameter> _params = new List<MySqlParameter>();

                if (LCS.CheckReferences("hr_employee_extras_fixed", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                string qry = "";
                //if(!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                //{
                //    qry += "Update hr_employee_extras_fixed set ToDate=@ToDateLatest where code=@CodeLatest;";


                //    _params.Add(new MySqlParameter("@ToDateLatest",DBNull.Value));
                //    _params.Add(new MySqlParameter("@CodeLatest",latestEmployeeDepartmentCode));

                //}


                qry += @"delete from hr_employee_extras_fixed where Code = @Code";
                _params.Add(new MySqlParameter("@Code", txtCode.Text.Trim()));


                _transaction = con.BeginTransaction();
                /* Recording Changes before delete */
                var _params2 = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(con, "hr_employee_extras_fixed", "D", _params2);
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

    private void ValidationForDelete(MySqlConnection con)
    {
        string query = @"SELECT exFix.Code FROM hr_employee_extras_fixed exFix
where exFix.Code>@code and exFix.Emp_no=@Emp_no and exFix.ToDate is NULL LIMIT 1";

        var lastActiveRecord = DAL.ExecuteScalar(
            con, CommandType.Text, query
            , new MySqlParameter("@code", txtCode.Text.Trim())
            , new MySqlParameter("@Emp_no", txtEmployeeCode.Text.Trim())
            );

        if (lastActiveRecord != DBNull.Value && lastActiveRecord != null)
        {
            throw new ArgumentException(string.Format("You cannot delete this record.You have to update ToDate of record # {0}.", lastActiveRecord));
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

    protected void ddlExtraType_SelectedIndexChanged(object sender, EventArgs e)
    {


        BindExtraSubTypeDDL(Convert.ToInt32(ddlExtraType.SelectedValue));
        ddlExtraSubType.Enabled = Convert.ToInt32(ddlExtraType.SelectedValue) == (int)LCS.EExtraType.Amount ? true : false;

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
                }
            }
        }
        catch
        {
            //do nothing.
        }
    }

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

    // working condition 
    //    protected void btnBulkUpload_Click(object sender, EventArgs e)
    //    {

    //        if (!bulkEmployeeExtraFixed.HasFile)
    //        {
    //            message("Please select an Excel file to upload.", true);
    //            return;
    //        }

    //        MySqlTransaction _transaction = null;

    //        try
    //        {
    //            using (var con = DAL.GetConnection())
    //            {

    //                _transaction = con.BeginTransaction();
    //                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    //                using (var package = new ExcelPackage(bulkEmployeeExtraFixed.FileContent))
    //                {
    //                    if (package.Workbook.Worksheets.Count == 0)
    //                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

    //                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
    //                    DataTable dt = new DataTable();

    //                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
    //                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());

    //                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
    //                    {
    //                        DataRow dataRow = dt.NewRow();
    //                        for (int col = 1; col <= dt.Columns.Count; col++)
    //                            dataRow[col - 1] = worksheet.Cells[row, col].Text.Trim();
    //                        dt.Rows.Add(dataRow);
    //                    }
    //                    Dictionary<string, string> lastInsertedCodes = new Dictionary<string, string>();
    //                    foreach (DataRow row in dt.Rows)
    //                    {
    //                        string empCode = row["EmpCode"].ToString().Trim();
    //                        DateTime fromDate = DateTime.Parse(row["FromDate"].ToString());
    //                        string toDateText = row["ToDate"].ToString().Trim();
    //                        DateTime? toDate = string.IsNullOrEmpty(toDateText) ? (DateTime?)null : DateTime.Parse(toDateText);
    //                        decimal Amount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0;
    //                            string ExtraType = row["ExtraType"].ToString().Trim();
    //                        string comments = row["Comments"].ToString().Trim();

    //                        string ExtraTypeQuery = " SELECT t.ETId FROM   hr_extratype t WHERE t.ExtraType = @ExtraType LIMIT 1";
    //                        MySqlParameter ExtraTypeParam = new MySqlParameter("@ExtraType", row["ExtraType"].ToString().Trim());
    //                        object ExtraTypeCodeobj = DAL.ExecuteScalar(_transaction, CommandType.Text, ExtraTypeQuery, ExtraTypeParam);
    //                        if (ExtraTypeCodeobj == null || ExtraTypeCodeobj == DBNull.Value)
    //                        {
    //                            throw new Exception($"Extra Type '{row["ExtraType"]}' not found.");
    //                        }


    //                        if (!string.IsNullOrEmpty(empCode))
    //                        {
    //                            if (empCode.Length <= 5)
    //                            {
    //                                empCode = empCode.PadLeft(14, '0');
    //                            }
    //                        }


    //                        ValidateBulkUploaderDates(fromDate, toDate, empCode);


    //                        string key = empCode + "|" + ExtraTypeCodeobj.ToString();


    //                        if (lastInsertedCodes.ContainsKey(key))
    //                        {
    //                            string previousCode = lastInsertedCodes[key];
    //                            string updatePrevious = @"UPDATE hr_employee_extras_fixed 
    //                            SET ToDate = @ToDate, UpdatedBy = @UpdatedBy, Updated_Date = @UpdatedDate 
    //                            WHERE Code = @Code";

    //                            List<MySqlParameter> updatePrevParams = new List<MySqlParameter>
    //                        {
    //                            new MySqlParameter("@ToDate", fromDate.AddDays(-1)),
    //                            new MySqlParameter("@UpdatedBy", StateHelper.userid),
    //                            new MySqlParameter("@UpdatedDate", DateTime.Now),
    //                            new MySqlParameter("@Code", previousCode)
    //                        };

    //                            DAL.ExecuteNonQuery(_transaction, CommandType.Text, updatePrevious, updatePrevParams.ToArray());
    //                        }
    //                        else
    //                        {

    //                            string existingCheckQuery = @"SELECT Code FROM hr_employee_extras_fixed 
    //                            WHERE Emp_No = @Emp_No AND Extra_TypeID = @ETID AND ToDate IS NULL 
    //                            ORDER BY CODE DESC LIMIT 1";

    //                            List<MySqlParameter> checkParams = new List<MySqlParameter>
    //                        {
    //                            new MySqlParameter("@Emp_No", empCode),
    //                            new MySqlParameter("@ETID", ExtraTypeCodeobj)
    //                        };

    //                            object existingCodeObj = DAL.ExecuteScalar(_transaction, CommandType.Text, existingCheckQuery, checkParams.ToArray());

    //                            if (existingCodeObj != null && existingCodeObj != DBNull.Value)
    //                            {
    //                                string updateQuery = @"UPDATE hr_employee_extras_fixed 
    //                                SET ToDate = @ToDate, UpdatedBy = @UpdatedBy, Updated_Date = @UpdatedDate 
    //                                WHERE Code = @Code";

    //                                List<MySqlParameter> updateParams = new List<MySqlParameter>
    //                            {
    //                                new MySqlParameter("@ToDate", fromDate.AddDays(-1)),
    //                                new MySqlParameter("@UpdatedBy", StateHelper.userid),
    //                                new MySqlParameter("@UpdatedDate", DateTime.Now),
    //                                new MySqlParameter("@Code", existingCodeObj.ToString())
    //                            };

    //                                DAL.ExecuteNonQuery(_transaction, CommandType.Text, updateQuery, updateParams.ToArray());
    //                            }
    //                        }






    //                        string _deptDetailCode = LCS.BulkUploadGetID("hr_employee_extras_fixed", "Code");
    //                        string insertSql = @"INSERT INTO hr_employee_extras_fixed 
    //VALUES
    //  (
    //    @Code,
    //    @Emp_No,
    //    @FromDate,
    //    @ToDate,
    //    @ETID,
    //    @Amount,
    //    @Comments,
    //    @CreatedBy,
    //    @Created_Date,
    //    @UpdatedBy,
    //    @Updated_Date
    //  ) ;
    //";
    //                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
    //                        {

    //                          new MySqlParameter("@Code",_deptDetailCode),
    //                          new MySqlParameter("@Emp_No",empCode),
    //                          new MySqlParameter("@fromdate",fromDate),
    //                          new MySqlParameter("@todate",toDate),
    //                          new MySqlParameter("@ETID",ExtraTypeCodeobj),
    //                          new MySqlParameter("@Amount",Amount),
    //                          new MySqlParameter("@Comments",comments),
    //                          new MySqlParameter("@createdby",StateHelper.userid),
    //                          new MySqlParameter("@Created_Date",DateTime.Now),
    //                          new MySqlParameter("@updatedby",StateHelper.userid),
    //                          new MySqlParameter("@Updated_Date",DateTime.Now)
    //                        };
    //                        try
    //                        {
    //                            int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, insertSql, paramaters.ToArray());
    //                            if (insertResult <= 0)
    //                                throw new Exception($"Insert failed for EmpCode: {empCode}");

    //                        }
    //                        catch (MySqlException ex)
    //                        {
    //                            ErrorLogger.LogError(ex);
    //                            message("Database Error", true);
    //                        }


    //                    }
    //                }

    //                _transaction.Commit();

    //                Session["UploadSuccessMessage"] = "Bulk Upload Complated Sucessfully";
    //                Response.Redirect(Request.RawUrl);
    //                //message("Bulk upload completed successfully.", false);
    //                getdata();
    //                buttonscheck();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            if (_transaction != null && _transaction.Connection?.State == ConnectionState.Open)
    //                _transaction.Rollback();

    //            ErrorLogger.LogError(ex);
    //            message("Bulk upload failed: " + ex.Message, true);
    //        }
    //    }


    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {
        if (!bulkEmployeeExtraFixed.HasFile)
        {
            message("Please select an Excel file to upload.", true);
            return;
        }

        MySqlTransaction _transaction = null;

        try
        {
            using (var con = DAL.GetConnection())
            {
                _transaction = con.BeginTransaction();
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(bulkEmployeeExtraFixed.FileContent))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                        throw new Exception("The uploaded Excel file does not contain any worksheets.");

                    ExcelWorksheet worksheet = package.Workbook.Worksheets.First();
                    DataTable dt = new DataTable();

                    for (int col = 1; col <= worksheet.Dimension.Columns; col++)
                        dt.Columns.Add(worksheet.Cells[1, col].Text.Trim());

                    for (int row = 2; row <= worksheet.Dimension.Rows; row++)
                    {
                        DataRow dataRow = dt.NewRow();
                        for (int col = 1; col <= dt.Columns.Count; col++)
                            dataRow[col - 1] = worksheet.Cells[row, col].Text.Trim();
                        dt.Rows.Add(dataRow);
                    }

                    Dictionary<string, string> lastInsertedCodes = new Dictionary<string, string>();

                    foreach (DataRow row in dt.Rows)
                    {
                        string empCode = row["EmpCode"].ToString().Trim();
                        DateTime fromDate = DateTime.Parse(row["FromDate"].ToString());
                        string toDateText = row["ToDate"].ToString().Trim();
                        DateTime? toDate = string.IsNullOrEmpty(toDateText) ? (DateTime?)null : DateTime.Parse(toDateText);
                        decimal amount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0;
                        string extraType = row["ExtraType"].ToString().Trim();
                        string comments = row["Comments"].ToString().Trim();

                        if (empCode.Length == 13)
                        {
                            empCode = empCode.PadLeft(14, '0');
                        }
                        if (!string.IsNullOrEmpty(empCode) && empCode.Length <= 5)
                            empCode = empCode.PadLeft(14, '0');

                        ValidateBulkUploaderDates(fromDate, toDate, empCode);

                        string extraTypeQuery = "SELECT ETId FROM hr_extratype WHERE ExtraType = @ExtraType LIMIT 1";
                        object extraTypeCodeObj = DAL.ExecuteScalar(_transaction, CommandType.Text, extraTypeQuery, new MySqlParameter("@ExtraType", extraType));

                        if (extraTypeCodeObj == null || extraTypeCodeObj == DBNull.Value)
                            throw new Exception($"Extra Type '{extraType}' not found.");

                        string key = empCode + "|" + extraTypeCodeObj.ToString();

                        // Update previously inserted record in same session
                        if (lastInsertedCodes.ContainsKey(key))
                        {
                            string previousCode = lastInsertedCodes[key];
                            string updatePrev = @"UPDATE hr_employee_extras_fixed 
                                              SET ToDate = @ToDate, UpdatedBy = @UpdatedBy, Updated_Date = @UpdatedDate 
                                              WHERE Code = @Code";

                            var updateParams = new[]
                            {
                            new MySqlParameter("@ToDate", fromDate.AddDays(-1)),
                            new MySqlParameter("@UpdatedBy", StateHelper.userid),
                            new MySqlParameter("@UpdatedDate", DateTime.Now),
                            new MySqlParameter("@Code", previousCode)
                        };

                            DAL.ExecuteNonQuery(_transaction, CommandType.Text, updatePrev, updateParams);
                        }
                        else
                        {

                            string existingCheckQuery = @"SELECT Code FROM hr_employee_extras_fixed 
                                                      WHERE Emp_No = @Emp_No AND Extra_TypeID = @ETID AND ToDate IS NULL 
                                                      ORDER BY CODE DESC LIMIT 1";

                            var checkParams = new[]
                            {
                            new MySqlParameter("@Emp_No", empCode),
                            new MySqlParameter("@ETID", extraTypeCodeObj)
                        };

                            object existingCodeObj = DAL.ExecuteScalar(_transaction, CommandType.Text, existingCheckQuery, checkParams);

                            if (existingCodeObj != null && existingCodeObj != DBNull.Value)
                            {
                                string updateQuery = @"UPDATE hr_employee_extras_fixed 
                                                   SET ToDate = @ToDate, UpdatedBy = @UpdatedBy, Updated_Date = @UpdatedDate 
                                                   WHERE Code = @Code";

                                var updateParams = new[]
                                {
                                new MySqlParameter("@ToDate", fromDate.AddDays(-1)),
                                new MySqlParameter("@UpdatedBy", StateHelper.userid),
                                new MySqlParameter("@UpdatedDate", DateTime.Now),
                                new MySqlParameter("@Code", existingCodeObj.ToString())
                            };

                                DAL.ExecuteNonQuery(_transaction, CommandType.Text, updateQuery, updateParams);
                            }
                        }

                        string newCode = LCS.BulkUploadGetID("hr_employee_extras_fixed", "Code");
                        string insertSql = @"INSERT INTO hr_employee_extras_fixed 
                                         VALUES (
                                            @Code, @Emp_No, @FromDate, @ToDate, @ETID,
                                            @Amount, @Comments, @CreatedBy, @Created_Date,
                                            @UpdatedBy, @Updated_Date
                                         )";

                        var insertParams = new[]
                        {
                        new MySqlParameter("@Code", newCode),
                        new MySqlParameter("@Emp_No", empCode),
                        new MySqlParameter("@FromDate", fromDate),
                        new MySqlParameter("@ToDate", toDate),
                        new MySqlParameter("@ETID", extraTypeCodeObj),
                        new MySqlParameter("@Amount", amount),
                        new MySqlParameter("@Comments", comments),
                        new MySqlParameter("@CreatedBy", StateHelper.userid),
                        new MySqlParameter("@Created_Date", DateTime.Now),
                        new MySqlParameter("@UpdatedBy", StateHelper.userid),
                        new MySqlParameter("@Updated_Date", DateTime.Now)
                    };

                        int insertResult = DAL.ExecuteNonQuery(_transaction, CommandType.Text, insertSql, insertParams);
                        if (insertResult <= 0)
                            throw new Exception($"Insert failed for EmpCode: {empCode}");

                        lastInsertedCodes[key] = newCode;
                    }
                }

                _transaction.Commit();
                Session["UploadSuccessMessage"] = "Bulk Upload Completed Successfully";
                Response.Redirect(Request.RawUrl);
                getdata();
                buttonscheck();
            }
        }
        catch (Exception ex)
        {
            if (_transaction != null && _transaction.Connection?.State == ConnectionState.Open)
                _transaction.Rollback();

            ErrorLogger.LogError(ex);
            message("Bulk upload failed: " + ex.Message, true);
        }
    }

    private void ValidateBulkUploaderDates(DateTime fromDate, DateTime? toDate, string empCode)
    {
        if (toDate.HasValue && toDate.Value < fromDate)
        {
            throw new Exception($"Invalid dates for EmpCode: {empCode}. 'ToDate' must be greater than or equal to 'FromDate'.");
        }
    }
}