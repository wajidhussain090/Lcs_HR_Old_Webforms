using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeParttime: Page
{
    string page_id = "";
    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Part Time";
        DataRow dr = LCS.checkrights("003","002","010"); page_id = "003002010";
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
            StateHelper.isAdmin = dr[3].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx",false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
    #region Common Function
    public void SetColumns()
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("text",typeof(string));
        dt.Columns.Add("value",typeof(string));

        int coulm = dg1.Columns.Count;
        for(int i = 0;i < coulm;i++)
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
    protected void btnSearch_click(object sender,EventArgs e)
    {
        try
        {
            DataTable dt = GetGridData(DAL.GetConnection());
            DataView dv = new DataView(dt);
            StringBuilder sb = new StringBuilder();
            if(ddlsearch.SelectedItem.Text != "All")
            {

                if(dv.Table.Columns[ddlsearch.SelectedValue].DataType != typeof(String))
                {
                    sb.Append(string.Concat("CONVERT(",dv.Table.Columns[ddlsearch.SelectedValue],", System.String)"));
                    sb.Append(string.Concat(" LIKE '%",txtsearch.Text.Trim(),"%'"));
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
            if(dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.",true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            Session[page_id] = dv.ToTable();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred.",true);
        }

    }
    protected void message(string msg,bool error)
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
    protected void Page_Load(object sender,EventArgs e)
    {
        if(Session["userid"] != null && LCS.checkappsession(Session["userid"].ToString()))
        {
            pnlmessage.Visible = false;
            try
            {
                if(!IsPostBack)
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
                        }

                    }
                    else if(string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                    {
                        txtToDate.Text = "";
                        _ToDate.SelectedDate = null;
                    }

                    if(Request[txtFromDate.UniqueID].Length > 0)
                    {
                        txtFromDate.Text = Request[txtFromDate.UniqueID];
                        _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID],new CultureInfo("EN-GB"),DateTimeStyles.AssumeLocal);
                    }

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
            catch(Exception ex)
            {
                ErrorLogger.LogError(ex);
                message("Unknown Error",true);
            }
        }
        else
        {
            string redirectPath = LCS.GetRedirectUrl("~/login.aspx",Request);
            Session.Abandon();
            Response.Redirect(redirectPath,true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con,CommandType.Text,@"SELECT
                                     pt.`Code`,
                                     pt.`Emp_No`,
                                     empdet.`NAME`,
                                     pt.`FromDate`,
                                     pt.`ToDate`,
                                     pt.`Amount`
                                   FROM
                                     `hr_employee_parttime` pt INNER JOIN `hr_employeepersonaldetail` empDet ON pt.`Emp_No`=empdet.`EMP_NO`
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
            txtToDate.Enabled=false;
            txtToDate.Text="";
            using(var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if(dt != null)
                {
                    if(dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.PageIndex = 0;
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
    protected void bid_Click(object sender,EventArgs e)
    {
        try
        {
            Editmode.Value = "1";
            txtToDate.Enabled=true;
            LinkButton PtCode = sender as LinkButton;

            using(var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con,CommandType.Text,@"SELECT 
  PT.`Code`,
  PT.`Emp_No`,
  empdet.`NAME`,
  PT.`Amount`,
  PT.`FromDate`,
  PT.`ToDate` ,
PT.Comments 
FROM
  `hr_employee_parttime` PT INNER JOIN `hr_employeepersonaldetail` empDet ON PT.`Emp_No`=empdet.`EMP_NO`
where PT.`Code`=@Code",new MySqlParameter("@Code",PtCode.Text.Trim()));
                if(dt != null)
                {
                    if(dt.Rows.Count > 0)
                    {
                        txtCode.Text = PtCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        Txtamount.Text = dt.Rows[0]["Amount"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["FromDate"]);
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


                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
                    }

                }
            }
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
            message("Error Occurred",true);
        }
    }
    protected void btnreset_Click(object sender,EventArgs e)
    {

        Response.Redirect(Request.RawUrl,false);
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

        string sqlQuery = @"SELECT hep.Code FROM hr_employee_parttime hep
WHERE hep.Emp_no=@Emp_no and hep.ToDate is NULL limit 1";

        var lastRecordNo = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()));
        if(lastRecordNo != null && lastRecordNo != DBNull.Value)
        {
            string message=string.Format("You should update ToDate of record number \"{0}\" for selected employee.",lastRecordNo.ToString());
            throw new ArgumentException(message);
        }


        //        DateTime? latestTime = null;

        //        /* Checking if employee exists*/
        //        var isEmployeeExists = LCS.Exists(new List<Tuple<string,string>>(){       
        //            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME")
        //            },con,new MySqlParameter[] { new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),new MySqlParameter("@NAME",txtEmployeeDescription.Text.Trim()) });

        //        if(isEmployeeExists.Tables[0].Rows[0][0].ToString().Equals("0",StringComparison.OrdinalIgnoreCase))
        //        {

        //            txtEmployeeDescription.Focus();
        //            throw new ArgumentException("Employee does not exists in database!");
        //        }


        //        /* Checking for latest date of contract*/
        //        var sqlQuery = @"SELECT FromDate FROM hr_employee_parttime WHERE Emp_No=@Emp_No
        //ORDER BY CODE DESC 
        //LIMIT 0,1
        //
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
        //            }
        //        }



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
    private DataTable GetLatestDetails(MySqlConnection con,string emp_id)
    {

        string sqlQuery = @" SELECT  Code FROM   hr_employee_parttime where Emp_No=@Emp_No and ToDate is null  
 limit 0,1";
        var latestEmpoyeeDetails = DAL.ExecuteDataTable(con,CommandType.Text,sqlQuery,new MySqlParameter("@Emp_No",emp_id));

        return latestEmpoyeeDetails;


    }
    protected void btnsave_Click(object sender,EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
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

                ValidateInuptsInsert(con);

                string _deptDetailCode = LCS.GetID("hr_employee_parttime","Code");
                string _sqlQuery = @"INSERT INTO hr_employee_parttime 
VALUES
  (
    @Code,
    @Emp_No,
    @FromDate,
    @ToDate,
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
                          new MySqlParameter("@todate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:GetToDate(txtToDate.Text)),
                          new MySqlParameter("@Amount",Txtamount.Text.Trim()),
                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text.Trim())?DBNull.Value:(object)txtComments.Text.Trim()),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                ///* Updating record if there is any previous contract exists */
                //if(!string.IsNullOrEmpty(latestCode))
                //{
                //    _sqlQuery += "Update hr_employee_parttime set ToDate=@toDateLast where code=@latestDeptDetailCode;";
                //    paramaters.Add(new MySqlParameter("@latestDeptDetailCode",latestCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast",_FromDate.SelectedDate.Value.AddDays(-1)));
                //}

                _transaction = con.BeginTransaction();
                int noOfRowsInserted = DAL.ExecuteNonQuery(con,CommandType.Text,_sqlQuery,paramaters.ToArray());

                if(noOfRowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully",false);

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
            message(ex.Message,true);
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
            message("Database Error",true);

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
            message("Unknown Error",true);

        }
    }

    private void ValidateInputsForUpdate(MySqlConnection con)
    {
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
        else
        {
             string sqlQuery = @"SELECT empPt.Code FROM hr_employee_parttime empPt
WHERE empPt.Emp_no=@Emp_no and empPt.ToDate IS NULL AND empPt.Code<>@Code LIMIT 1;";
            List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@Code",txtCode.Text.Trim())            
            };


            object currentRecord = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,_params.ToArray());
            if(currentRecord != null && currentRecord != DBNull.Value)
            {
                throw new ArgumentException(string.Format("You've to update employee's current record.(i.e. Record # {0})",currentRecord));
            }
        }

        //DateTime? latestTime = null;

        /* Checking if employee exists*/
        var validations = LCS.Exists(new List<Tuple<string,string>>(){       
            Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and NAME=@NAME"),
                Tuple.Create<string,string>("hr_employee_parttime","code=@code and todate IS NOT NULL")
            
        
        },con,new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim())
        ,new MySqlParameter("@code",txtCode.Text.Trim())
        ,new MySqlParameter("@ToDate",DBNull.Value)
        
        });

        if(validations.Tables[0].Rows[0][0].ToString().Equals("0",StringComparison.OrdinalIgnoreCase))
        {

            txtEmployeeDescription.Focus();
            throw new ArgumentException("Employee does not exists in database!");
        }

//        if(validations.Tables[1].Rows[0][0].ToString().Equals("1",StringComparison.OrdinalIgnoreCase))
//        {

//            txtEmployeeDescription.Focus();
//            throw new ArgumentException("You cannot delete this record.You have to update or delete employee's current department detail record.");
//        }


//        /* Checking for latest date of contract*/
//        var sqlQuery = @"SELECT FromDate FROM hr_employee_parttime WHERE Emp_No=@Emp_No and code<>@code
//ORDER BY CODE DESC 
//LIMIT 0,1
//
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
    private string GetEmployeeDeptDetailID(MySqlConnection con,string emloyeeNo,bool insert = true)
    {
        string returnResult = "";
        var sqlQuery = "";
        if(insert)
            sqlQuery = @"SELECT CODE FROM  `hr_employee_parttime`
WHERE `EMP_NO`=@EMP_NO
ORDER BY `CODE` DESC
LIMIT 0,1";
        else
        {
            sqlQuery = @"SELECT CODE FROM  `hr_employee_parttime`
WHERE `EMP_NO`=@EMP_NO and code<>@code
ORDER BY `CODE` DESC
LIMIT 0,1";
        }
        var latestCode = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter("@EMP_NO",emloyeeNo),new MySqlParameter("@Code",txtCode.Text.Trim()));
        if(latestCode != null)
        {
            returnResult = latestCode.ToString();
        }
        return returnResult;
    }
    protected void btnupdate_Click(object sender,EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
            {

                ValidateInputsForUpdate(con);
                /* Getting latest Contract ID for Update */
               // string latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con,txtEmployeeCode.Text.Trim(),false);
                string _sqlQuery = @"UPDATE 
  hr_employee_parttime 
SET  
  Emp_No = @Emp_No,
  Amount = @Amount,
  FromDate = @FromDate,
  ToDate = @ToDate,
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
                          new MySqlParameter("@todate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:GetToDate(txtToDate.Text)),
                          new MySqlParameter("@Amount",Txtamount.Text.Trim()),
                          new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text.Trim())?DBNull.Value:(object)txtComments.Text.Trim()),                          
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                ///* Updating record if there is any previous contract exists */
                //if(!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                //{
                //    _sqlQuery += "Update hr_employee_parttime set ToDate=@toDateLast where code=@latestFuelCode;";
                //    paramaters.Add(new MySqlParameter("@latestFuelCode",latestEmployeeDepartmentCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast",_FromDate.SelectedDate.Value.AddDays(-1)));
                //}

                _transaction = con.BeginTransaction();
                /* Recording Changes before update */
                var _params = new MySqlParameter[] {
                     new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(con,"hr_employee_parttime","U",_params);
                int updatedRecords = DAL.ExecuteNonQuery(con,CommandType.Text,_sqlQuery,paramaters.ToArray());

                if(updatedRecords == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record updated Successfully",false);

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

            message(ex.Message,true);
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
            message("Database Error",true);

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
            message("Unknown Error",true);

        }

    }
    protected void btndelete_Click(object sender,EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using(var con = DAL.GetConnection())
            {
                ValidationForDelete(con);
               
                List<MySqlParameter> _params = new List<MySqlParameter>();
                string qry = "";
                
                //string latestEmployeeDepartmentCode = GetEmployeeDeptDetailID(con,txtEmployeeCode.Text.Trim(),false);


                //if(LCS.CheckReferences("hr_employee_parttime",new Dictionary<string,object> { { "Code",txtCode.Text.Trim() } }))
                //{
                //    throw new ArgumentException("This Record has been referenced in another table");
                //}

                //
                //if(!string.IsNullOrEmpty(latestEmployeeDepartmentCode))
                //{
                //    qry += "Update hr_employee_parttime set ToDate=@ToDateLatest where code=@CodeLatest;";


                //    _params.Add(new MySqlParameter("@ToDateLatest",DBNull.Value));
                //    _params.Add(new MySqlParameter("@CodeLatest",latestEmployeeDepartmentCode));

                //}


                qry += @"delete from hr_employee_parttime where Code = @Code";
                _params.Add(new MySqlParameter("@Code",txtCode.Text.Trim()));


                _transaction = con.BeginTransaction();
                /* Recording Changes before Delete */
                var _params2 = new MySqlParameter[] {
                     new MySqlParameter("@Code",txtCode.Text.Trim()),
                          new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(con,"hr_employee_parttime","D",_params2);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con,CommandType.Text,qry,_params.ToArray());

                if(noOfRecordsDeleted == -1)
                {
                    throw new ArgumentException("Error while deleting data in the database");
                }
                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record deleted Successfully",false);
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

            message(ex.Message,true);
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
            message("Database Error",true);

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
            message("Unknown Error",true);

        }

    }

    private void ValidationForDelete(MySqlConnection con)
    {
        string query = @"select Code  from hr_employee_parttime 
 where Code>@code and Emp_no=@Emp_no and ToDate is NULL LIMIT 1";

        var lastActiveRecord = DAL.ExecuteScalar(
            con,CommandType.Text,query
            ,new MySqlParameter("@code",txtCode.Text.Trim())
            ,new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim())
            );

        if(lastActiveRecord != DBNull.Value && lastActiveRecord!=null)
        {
            throw new ArgumentException(string.Format("You cannot delete this record.You have to update ToDate of record # {0}.",lastActiveRecord));
        }


    }
    protected void dg1_PageIndexChanging(object sender,GridViewPageEventArgs e)
    {
        try
        {
            if(Session[page_id] != null)
            {
                DataTable _dataTable = (DataTable)Session[page_id];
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
            message("Unknown Error.",true);
        }
    }



    protected void txtEmployeeDescription_TextChanged(object sender,EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtEmployeeDescription.Text.Trim());
            if(result != null)
            {
                if(result.Length == 2)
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

    protected void dg1_RowDataBound(object sender,GridViewRowEventArgs e)
    {
        if(e.Row.RowType == DataControlRowType.DataRow)
        {
            Label fromDate = (Label)e.Row.FindControl("lblFromDate");
            Label toDate = (Label)e.Row.FindControl("lblToDate");


            if(fromDate != null && toDate != null)
            {
                if(!string.IsNullOrEmpty(fromDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                }
                if(!string.IsNullOrEmpty(toDate.Text))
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
            Editmode.Value = "0";
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }
}