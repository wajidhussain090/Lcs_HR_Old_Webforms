using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;



public partial class EmployeeLeaves : Page
{
    string page_id = "";
    DateTime tmpFromDate = new DateTime();
    DateTime tmpToDate = new DateTime();
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Leaves";
        DataRow dr = LCS.checkrights("003", "005", "001"); page_id = "003005001";
        if (dr != null)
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
    protected void btnSearch_click(object sender, ImageClickEventArgs e)
    {
        try
        {
            DataTable dt = (DataTable)Session[page_id];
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
            if (dv.Count == 0)
            {
                dv = dt.DefaultView;
                message("Record not found.", true);
            }
            dg1.DataSource = dv;
            dg1.DataBind();
            //Session[page_id] = dv.ToTable();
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
    protected void buttonsCheckProbationMode()
    {
        btnsave.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        btnreset.Enabled = false;
        if (HProbationMode.Value == "0")
        {
           
        }
        else
        {
            if (StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
            if (StateHelper.Update == "1")
            {
                btnupdate.Enabled = true;
            }
            if (StateHelper.Delete == "1")
            {
                btndelete.Enabled = true;
            }
            btnActive.Visible = false;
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
                    //if (txtFromDate.Enabled)
                    //    if (Request[txtFromDate.UniqueID].Length > 0)
                    //    {
                    //        txtFromDate.Text = Request[txtFromDate.UniqueID];
                    //        _FromDate.SelectedDate = DateTime.Parse(Request[txtFromDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                    //    }

                    //if (txtToDate.Enabled)
                    //    if (Request[txtToDate.UniqueID].Length > 0)
                    //    {
                    //        txtToDate.Text = Request[txtToDate.UniqueID];
                    //        _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal);
                    //    }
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
    protected void getdata()
    {
        try
        {
            Editmode.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtReason.Text = "";
           
            _ToDate.SelectedDate = StateHelper.workingdate;
            _FromDate.SelectedDate = StateHelper.workingdate;

            LCS.BindYearDropDown(ddlYear);

            using (var con = DAL.GetConnection())
            {
                //string query = @"select TL.year,TL.emp_no,emp.NAME,min(TL.LeaveDate) as minDate,max(TL.LeaveDate) as maxDate,TL.Comments from TakenLeaves TL
                //    inner join hr_employeepersonaldetail emp on tl.emp_no = emp.EMP_NO and emp.LEFT_DATE is null and emp.EMP_STATUS <> 'I' 
                //    group by  TL.Emp_no, TL.year,TL.Comments
                //    order by TL.LeaveDate desc; ";
                string query = @"select TL.year,TL.emp_no,emp.NAME,TL.LeaveDate,TL.Comments from TakenLeaves TL
                                inner join hr_employeepersonaldetail emp on tl.emp_no = emp.EMP_NO and emp.LEFT_DATE is null and emp.EMP_STATUS <> 'I' 
                                order by TL.emp_no,TL.LeaveDate  desc; ";
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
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
            spanFromDate.InnerText = "Leave Date";
            spanToDate.Visible = false;
            txtToDate.Visible = false;
            btnActive.Visible = false;
            LinkButton _leaveRequestCode = sender as LinkButton;
            var closeLink = (Control)sender;
            GridViewRow row = (GridViewRow)closeLink.NamingContainer;
            Label lblValue = (Label)row.FindControl("lblRequestDate");
            //Label lblValue1 = (Label)row.FindControl("lblRequestDate1");

           DateTime.TryParseExact(lblValue.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture,DateTimeStyles.None, out tmpFromDate);
         //  DateTime.TryParseExact(lblValue1.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tmpToDate);

            using (var con = DAL.GetConnection())
            {
                //                string query = @"SELECT 
                // TL.year,
                //TL.emp_no,
                //emp.NAME,
                //min(TL.LeaveDate) as startdate, 
                //max(TL.LeaveDate) as enddate,
                //TL.Comments
                //from TakenLeaves TL
                //inner join hr_employeepersonaldetail emp on tl.emp_no = emp.EMP_NO and emp.LEFT_DATE is null and emp.EMP_STATUS <> 'I'
                //where TL.LeaveDate between STR_TO_DATE('" + lblValue.Text.Trim() + "','%d/%m/%Y') and STR_TO_DATE('" + lblValue1.Text.Trim()+ "','%d/%m/%Y') and emp.EMP_NO = '" + _leaveRequestCode.Text.Trim() + "' and TL.year = " + int.Parse(ddlYear.SelectedValue)+ @"
                //group by  TL.Emp_no, TL.year, TL.Comments
                //order by TL.LeaveDate desc";
                string query = @"SELECT  TL.year,TL.emp_no,emp.NAME,TL.LeaveDate, TL.Comments
                from TakenLeaves TL
                inner join hr_employeepersonaldetail emp on tl.emp_no = emp.EMP_NO and emp.LEFT_DATE is null and emp.EMP_STATUS <> 'I'
                where TL.LeaveDate = STR_TO_DATE('" + lblValue.Text.Trim() + "','%d/%m/%Y') and emp.EMP_NO = '" + _leaveRequestCode.Text.Trim() + "' and TL.year = " + int.Parse(ddlYear.SelectedValue) + " ";
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, query);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _leaveRequestCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        ddlYear.SelectedValue = dt.Rows[0]["year"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["LeaveDate"]);
                        _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["LeaveDate"]);
                        txtReason.Text = dt.Rows[0]["Comments"].ToString();
                       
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
        spanFromDate.InnerText = "From Date";
        spanToDate.Visible = true;
        txtToDate.Visible = true;
        btnActive.Visible = true;
        Response.Redirect(Request.RawUrl, false);
        Context.ApplicationInstance.CompleteRequest();
    }
    private void ValidateInuptsForInsertion(MySqlConnection con, DateTime from, DateTime to)
    {

        int totalDays = Convert.ToInt32((to - from).TotalDays);
        /* Checking Whether employee exists or not 
        var employeeExistence = LCS.Exists(new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_employeepersonaldetail", "EMP_NO=@EMP_NO and NAME=@NAME and EMP_STATUS <> 'I'"),
                                                       Tuple.Create<string, string>("hr_leavestructure", "Code=@Code and FullName=@FullName")
}, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), 
new MySqlParameter("@NAME", txtEmployeeDescription.Text.Trim()), new MySqlParameter("@Code", txtLeaveCode.Text.Trim()), 
new MySqlParameter("@FullName", txtLeaveCodeDescription.Text.Trim()) }
                                               );*/
        string query = @"select RemainingLeaves from TotalLeaves where Year=" + int.Parse(ddlYear.SelectedValue) + " and Emp_no='" + txtEmployeeCode.Text.Trim() + "' ";
        int remainingLeaves = Convert.ToInt32(DAL.ExecuteScalar(con, CommandType.Text, query));
        /* From Date Validation */
        if(remainingLeaves < totalDays)
        {
            throw new ArgumentException("Remaining Leaves are smaller than Requested Leaves");
        }
      
        /* From Date and To Date Validation */
        if (_FromDate.SelectedDate > _ToDate.SelectedDate)
        {
            throw new ArgumentException("From Date cannot be greater than To Date.");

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
                DateTime FromDate = _FromDate.SelectedDate.Value;
                DateTime ToDate = _ToDate.SelectedDate.Value;
                if (LCS.Checkprocessesstatus(StateHelper.LocationID, FromDate.Year.ToString(), FromDate.Month.ToString()))
                {
                    throw new ArgumentException("Process is closed.");
                }
                ValidateInuptsForInsertion(con, FromDate, ToDate);
                int noOfRowsInserted = 0;
                for (DateTime date = FromDate; date <= ToDate; date = date.AddDays(1))
                {
                    string _sqlQuery = @"
                INSERT INTO TakenLeaves(Year,Emp_no,LeaveDate,RequestDate,IsApproved,IsDeducted,IsTaken,Comments,CreatedBy)
                VALUES
                  (
                    @Year,
                    @Emp_no,
                    @LeaveDate,
                    @RequestDate,
                    @IsApproved,
                    @IsDeducted,
                    @IsTaken,
                    @Comments,
                    @CreatedBy
                  ) ;


                ";
                    List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                       new MySqlParameter("@Year",int.Parse(ddlYear.SelectedValue)),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@LeaveDate",date),
                        new MySqlParameter("@RequestDate",DateTime.Now),
                        new MySqlParameter("@IsApproved",1),
                        new MySqlParameter("@IsDeducted",1),
                        new MySqlParameter("@IsTaken",1),
                        new MySqlParameter("@Comments",txtReason.Text.Trim()),
                        new MySqlParameter("@createdby",StateHelper.userid)
                        };

                    //toDate Validation
                    string _sqlQueryAdj = @"
                INSERT INTO hr_employeeattandenceadjust(emp_no,adjustmentDate,adjustmentType,year,month,reason,CreatedBy,Created_Date,UpdatedBy,Updated_Date)
                VALUES
                  (
                    @emp_no,
                    @adjustmentDate,
                    @adjustmentType,
                    @year,
                    @month,
                    @reason,
                    @CreatedBy,
                    @Created_Date,
                    @UpdatedBy,
                    @Updated_Date
                  ) ;


                ";
                    List<MySqlParameter> paramatersAdj = new List<MySqlParameter>()
                        {
                       new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@adjustmentDate",date),
                        new MySqlParameter("@adjustmentType",'A'),
                        new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue)),
                        new MySqlParameter("@month",date.Month),
                        new MySqlParameter("@reason",txtReason.Text.Trim()),
                        new MySqlParameter("@CreatedBy",StateHelper.userid),
                        new MySqlParameter("@Created_Date",DateTime.Now),
                        new MySqlParameter("@UpdatedBy",StateHelper.userid),
                        new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                    //toDate Validation



                    noOfRowsInserted += DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
                    noOfRowsInserted += DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQueryAdj, paramatersAdj.ToArray());


                }
                if(noOfRowsInserted > 0)
                {
                    string _sqlQuery = @"UPDATE  TotalLeaves SET RemainingLeaves = RemainingLeaves - @RemainingLeaves , DeductedLeaves = DeductedLeaves + @DeductedLeaves where Year=@Year and Emp_No=@Emp_No ;";
                    List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                       new MySqlParameter("@Year",int.Parse(ddlYear.SelectedValue)),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@RemainingLeaves",noOfRowsInserted),
                        new MySqlParameter("@DeductedLeaves",noOfRowsInserted),
                      
                        };

                    //toDate Validation



                    noOfRowsInserted += DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
                }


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

       // ValidateInuptsForInsertion(con);
        ValidateInputsForDeletion(con);
    }
    private void ValidateInputsForDeletion(MySqlConnection con)
    {

        /* ToDo 
         status checking , whether request has been appr or not ??
         */
        var status = DAL.ExecuteScalar(con, CommandType.Text, "SELECT Status FROM hr_employeeleaverequest where ELReq_No=@ELReq_No", new MySqlParameter("@ELReq_No", txtCode.Text.Trim()));


        if (!Convert.IsDBNull(status))
        {
            string __status = status.ToString();
            if (__status.Equals("R", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been rejected.You cannot Update or Delete this records.");
            }
            else if (__status.Equals("A", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Your request has been approved.You cannot Update or Delete this records.");

            }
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
                DateTime FromDate = _FromDate.SelectedDate.Value;
                DateTime ToDate = _ToDate.SelectedDate.Value;

                ValidateInuptsForInsertion(con,FromDate,ToDate);
                int updatedRecords =  0;
                string qry = @"update TakenLeaves set Comments=@Comments, UpdatedBy=@UpdatedBy,UpdatedDate=@UpdatedDate, LeaveDate=@LeaveDate
                where Emp_no = @Emp_no and Year=@year and LeaveDate = @fromdate ";
                MySqlParameter[] paramaters1 = new MySqlParameter[]
                        {
                          new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()),
                          new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue)),
                          new MySqlParameter("@fromdate",DateTime.Parse(tmpFromDate.ToString())),
                          new MySqlParameter("@LeaveDate",DateTime.Parse(FromDate.ToString())),
                          new MySqlParameter("@Comments",txtReason.Text.Trim()),
                          new MySqlParameter("@UpdatedBy",StateHelper.userid),
                          new MySqlParameter("@UpdatedDate",DateTime.Now),
                        };
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters1);
               

              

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
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

               // ValidateInputsForDeletion(con);
                _transaction = con.BeginTransaction();
                //if (LCS.CheckReferences("hr_employeeleaverequest", new Dictionary<string, object> { { "ELReq_No", txtCode.Text.Trim() } }))
                //{
                //    throw new ArgumentException("This Record has been referenced in another table");
                //}
                string qry = @"delete from TakenLeaves where Emp_no = @Emp_no and Year=@year and LeaveDate = @LeaveDate";
                
                MySqlParameter[] paramaters = new MySqlParameter[]
                        {
                          new MySqlParameter("@Emp_no",txtCode.Text.Trim()),
                          new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue)),
                          new MySqlParameter("@LeaveDate",DateTime.Parse(_FromDate.SelectedDate.Value.ToString())),
                        };
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);
                qry = @"delete from hr_employeeattandenceadjust where Emp_no = @Emp_no and Year=@year and adjustmentDate = @adjustmentDate and adjustmentType='A' and month=@month";
                paramaters = new MySqlParameter[]
                       {
                          new MySqlParameter("@Emp_no",txtCode.Text.Trim()),
                          new MySqlParameter("@year",int.Parse(ddlYear.SelectedValue)),
                          new MySqlParameter("@adjustmentDate",DateTime.Parse(_FromDate.SelectedDate.Value.ToString())),
                          new MySqlParameter("@month",_FromDate.SelectedDate.Value.Month),
                       };
                noOfRecordsDeleted += DAL.ExecuteNonQuery(con, CommandType.Text, qry, paramaters);

                if(noOfRecordsDeleted > 0)
                {
                    string _sqlQuery = @"UPDATE  TotalLeaves SET RemainingLeaves = RemainingLeaves+1 , DeductedLeaves = DeductedLeaves-1 where Year=@Year and Emp_No=@Emp_No ;";
                    List<MySqlParameter> paramaters1 = new List<MySqlParameter>()
                        {
                       new MySqlParameter("@Year",int.Parse(ddlYear.SelectedValue)),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        };

                    //toDate Validation



                    int updatedRows = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters1.ToArray());
                }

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
            Label _requestDate = (Label)e.Row.FindControl("lblRequestDate");
            Label _requestDate1 = (Label)e.Row.FindControl("lblRequestDate1");


            if (_requestDate != null)
            {
                if (!string.IsNullOrEmpty(_requestDate.Text))
                {
                    _requestDate.Text = DateTime.Parse(_requestDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            if (_requestDate1 != null)
            {
                if (!string.IsNullOrEmpty(_requestDate1.Text))
                {
                    _requestDate1.Text = DateTime.Parse(_requestDate1.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
        }
    }

    protected void btnActive_Click(object sender, EventArgs e)
    {
        string _sqlQuery = @"UPDATE  TotalLeaves SET IsActive = 1 where Year=@Year and Emp_No=@Emp_No ;";
        int rows = 0;
        if(string.IsNullOrEmpty(txtEmployeeCode.Text.Trim()))
        {
            message("Employee Code is empty", true);
            return;
        }
        using (var con = DAL.GetConnection())
        {
            List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                       new MySqlParameter("@Year",int.Parse(ddlYear.SelectedValue)),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        };
            rows += DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
        }
        if(rows > 0)
        {
            HProbationMode.Value = "1";
            buttonsCheckProbationMode();
        }
    }





    protected void btnSearch_Click(object sender, EventArgs e)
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

    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con, CommandType.Text, @"select TL.year,TL.emp_no,emp.NAME,TL.LeaveDate,TL.Comments from TakenLeaves TL
                                inner join hr_employeepersonaldetail emp on tl.emp_no = emp.EMP_NO and emp.LEFT_DATE is null and emp.EMP_STATUS <> 'I' 
                                order by TL.emp_no,TL.LeaveDate  desc; ");
    }
}