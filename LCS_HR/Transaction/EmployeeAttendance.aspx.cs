using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.IO;
using System.Threading.Tasks;
using Dapper;

public partial class EmployeeAttendance: Page
{

    string page_id = "";



    /// <summary>
    ///   Shift Details (i.e. Only Active employees)
    ///<para>Columns are : "</para>   
    ///<para>emp_no,</para>   
    ///<para>ShiftCode</para>   
    ///<para>Start_Time</para>   
    ///<para>End_Time</para>   
    ///<para>Grace_Time_IN</para>   
    ///<para>Grace_Time_OUT</para>   
    ///<para>Begin_IN</para>   
    ///<para>End_IN</para>   
    ///<para>Begin_OUT</para>   
    ///<para>End_OUT</para>   
    ///<para>Active</para>   
    ///<para>NightShift</para>
    /// </summary>
    DataTable _shiftDetails = new DataTable();
    /// <summary>
    /// Selected Year
    /// </summary>
    int _year;
    /// <summary>
    /// Selected Month
    /// </summary>
    int _month;
    private string _cityID;
    private List<int> _Holidays;


    protected void Page_PreInit(object sender,EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Attendance Data Upload";
        DataRow dr = LCS.checkrights("003","003","004");
        page_id = "003003004";
        if(dr != null)
        {
            StateHelper.Insert = dr[0].ToString();
            StateHelper.Update = dr[1].ToString();
            StateHelper.Delete = dr[2].ToString();
        }
        else
        {
            Response.Redirect("~/home.aspx",false);
            Context.ApplicationInstance.CompleteRequest();

        }

    }
    #region Common Function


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
        btnUpload.Enabled = false;
        btnupdate.Enabled = false;
        btndelete.Enabled = false;
        if(ModeUpdate.Value == "0")
        {
            if (StateHelper.Insert == "1")
            {
                btnUpload.Enabled = true;
            }
 
        }
        else
        {
            btnupdate.Enabled = true;
            btndelete.Enabled = true;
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

                    StateHelper.SignatureFilePath = null;
                    bindCombo(ddlcity);
                    LCS.BindYearDropDown(ddlYear);
                    LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
                    buttonscheck();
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


    protected void imgUploadSignature_UploadComplete(object sender,AjaxControlToolkit.AjaxFileUploadEventArgs e)
    {

        StateHelper.SignatureFilePath = Server.MapPath("ExcelFiles\\" + e.FileName);


        try
        {
            if(!Directory.Exists(Server.MapPath(@"ExcelFiles")))
            {
                Directory.CreateDirectory(Server.MapPath(@"ExcelFiles"));
            }

            if(!Path.GetExtension(StateHelper.SignatureFilePath).Equals(".xlsx",StringComparison.InvariantCultureIgnoreCase) && !Path.GetExtension(StateHelper.SignatureFilePath).Equals(".xls",StringComparison.InvariantCultureIgnoreCase))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;
                throw new ArgumentException("File should have .xlsx Or .xls extension.");
            }
            if(e.FileSize > (10000000))
            {
                File.Delete(StateHelper.SignatureFilePath);
                StateHelper.SignatureFilePath = null;

                ScriptManager.RegisterStartupScript(this,this.GetType(),"Wolla","alert('File Size should be less than 10 MB.');",true);
            }

            if(File.Exists(StateHelper.SignatureFilePath))
            {
                File.Delete(StateHelper.SignatureFilePath);
            }
            imgUploadSignature.SaveAs(StateHelper.SignatureFilePath);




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

    private async Task<int> MasterDetailEntry(DataSet ds,MySqlConnection _connection)
    {

       
        int result = 1;
        try
        {

            foreach(DataTable _dataTable in ds.Tables)
            {
                if (_dataTable.TableName == "hr_employeeattendance" && _dataTable.Rows.Count > 0)
                {
                    List<EmployeeAttendanceModel> objatt = new List<EmployeeAttendanceModel>();
                    objatt = (from DataRow dr in _dataTable.Rows
                                       select new EmployeeAttendanceModel()
                                       {

                                           Emp_no = dr["emp_no"].ToString(),
                                           CHECKTIME = Convert.ToDateTime( dr["CHECKTIME"]).ToString("yyyy-MM-dd HH:mm:ss"),
                                           Month = Convert.ToInt32(dr["Month"]),
                                           Year = Convert.ToInt32(dr["Year"]),
                                           Day = Convert.ToInt32(dr["Day"]),
                                           CHECKTYPE = dr["CHECKTYPE"].ToString(),
                                           City = dr["City"].ToString(),
                                           USERID = Convert.ToInt32(dr["USERID"]), 

                                       }).ToList();
                    var trans = await _connection.BeginTransactionAsync();

                    try
                    {
                        string query = string.Empty;

                        query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_employeeattendance`(emp_no, CHECKTIME, Month, Year, Day, CHECKTYPE, City, USERID, CreatedBy, Created_Date)
   VALUES(@emp_No,@checkTime,@month,@year, @day,@checkType,@city,@userId,@createdBy, @createdDate)"
            );
                        result = await _connection.ExecuteAsync(query, objatt.Select(x => new
                        {
                            @emp_No = x.Emp_no,
                            @checkTime =x.CHECKTIME,
                            @month = x.Month,
                            @year = x.Year,
                            @day = x.Day,
                            @checkType = x.CHECKTYPE,
                            @city = x.City,
                            @userId = x.USERID,
                            @createdBy = StateHelper.userid,
                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        }), transaction: trans);



                        trans.Commit();




                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        _connection.CloseAsync().Wait();
                        throw ex;
                    }



                }

                //string csvFileName = _dataTable.ConvertDtToCsv();
                //csvFiles.Add(csvFileName);
                //MySqlBulkLoader bulkLoader = new MySqlBulkLoader(_connection);

                //bulkLoader.TableName = _dataTable.TableName;
                //bulkLoader.FieldTerminator = "\t";
                //bulkLoader.LineTerminator = "\n";
                //bulkLoader.FileName = csvFileName;
                //bulkLoader.NumberOfLinesToSkip = 0;
                //bulkLoader.Timeout = int.MaxValue;
                //result = bulkLoader.Load();
            }
        }
        catch(Exception ex)
        {
            throw ex;
        }
        
        return result;

    }
    private async Task<int> DeleteRecords(MySqlConnection _connection,DataSet ds)
    {


        /* Truncating Temp Table i.e. "hr_employeeattendance_temp" */
       // int result = 0;
        var rowsTruncated = DAL.ExecuteNonQuery(_connection,CommandType.Text,"TRUNCATE hr_employeeattendance_temp;");

        try
        {

            foreach (DataTable _dataTable in ds.Tables)
            {
                if (_dataTable.TableName == "hr_employeeattendance" && _dataTable.Rows.Count > 0)
                {
                    List<EmployeeAttendanceModel> objatt = new List<EmployeeAttendanceModel>();
                    objatt = (from DataRow dr in _dataTable.Rows
                              select new EmployeeAttendanceModel()
                              {
                                  Emp_no = dr["emp_no"].ToString(),
                                  CHECKTIME = Convert.ToDateTime(dr["CHECKTIME"]).ToString("yyyy-MM-dd HH:mm:ss"),
                                  Month = Convert.ToInt32(dr["Month"]),
                                  Year = Convert.ToInt32(dr["Year"]),
                                  Day = Convert.ToInt32(dr["Day"]),
                                  CHECKTYPE = dr["CHECKTYPE"].ToString(),
                                  City = dr["City"].ToString(),
                                  USERID = Convert.ToInt32(dr["USERID"]),

                              }).ToList();
                    var trans = await _connection.BeginTransactionAsync();

                    try
                    {
                        string query = string.Empty;

                        query = string.Format(@"
  INSERT INTO `lcs_hr`.`hr_employeeattendance_temp`
   VALUES(@emp_No,@checkTime,@month,@year, @day,@checkType,@city,@userId,@createdBy, @createdDate)"
            );
                        int noOfRows = await _connection.ExecuteAsync(query, objatt.Select(x => new
                        {
                            @emp_No = x.Emp_no,
                            @checkTime = x.CHECKTIME,
                            @month = x.Month,
                            @year = x.Year,
                            @day = x.Day,
                            @checkType = x.CHECKTYPE,
                            @city = x.City,
                            @userId = x.USERID,
                            @createdBy = StateHelper.userid,
                            @createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        }), transaction: trans, commandTimeout: int.MaxValue);



                        trans.Commit();

                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        _connection.CloseAsync().Wait();
                        throw ex;
                    }



                }

                //string csvFileName = _dataTable.ConvertDtToCsv();
                //csvFiles.Add(csvFileName);
                //MySqlBulkLoader bulkLoader = new MySqlBulkLoader(_connection);

                //bulkLoader.TableName = _dataTable.TableName;
                //bulkLoader.FieldTerminator = "\t";
                //bulkLoader.LineTerminator = "\n";
                //bulkLoader.FileName = csvFileName;
                //bulkLoader.NumberOfLinesToSkip = 0;
                //bulkLoader.Timeout = int.MaxValue;
                //result = bulkLoader.Load();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

       





        //List<string> csvFiles = new List<string>();

        //try
        //{

        //    foreach(DataTable _dataTable in ds.Tables)
        //    {
        //        string csvFileName = _dataTable.ConvertDtToCsv();
        //        csvFiles.Add(csvFileName);
        //        MySqlBulkLoader bulkLoader = new MySqlBulkLoader(_connection);
        //        bulkLoader.TableName = "hr_employeeattendance_temp";
        //        bulkLoader.FieldTerminator = "\t";
        //        bulkLoader.LineTerminator = "\n";
        //        bulkLoader.FileName = csvFileName;
        //        bulkLoader.NumberOfLinesToSkip = 0;
        //        //bulkLoader.ConflictOption = MySqlBulkLoaderConflictOption.Replace;

        //        bulkLoader.Timeout = int.MaxValue;
        //        bulkLoader.Load();
        //    }

        //    var resultsDeleted = DAL.ExecuteNonQuery(_connection,CommandType.StoredProcedure,"proc_AttendanceDeletion");
        //}
        //catch
        //{
        //    // no need to handle  , caller will handle
        //    throw;
        //}
        //finally
        //{

        //    try
        //    {
        //        foreach(string fileName in csvFiles)
        //        {
        //            File.Delete(fileName);
        //        }
        //    }
        //    catch
        //    {
        //    }
        //}

        return 0;
    }

    protected void btnsave_Click(object sender,EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            int result = 0;
            _year = int.Parse(ddlYear.SelectedValue.Trim());
            _month = int.Parse(ddlMonth.SelectedValue.Trim());
            _cityID = ddlcity.SelectedValue.Trim();



            if(StateHelper.SignatureFilePath != null)
            {
                using(var _connection = DAL.GetConnection())
                {


                    /* Validation for Checking Closing Process ! */
                    if(LCS.IsProcessesClosed(_connection,_year,_month,ddlcity.SelectedValue.Trim()))
                    {
                        throw new ArgumentException("You cannot update any record for selected month.All processes for selected month have been locked!");
                    }
                    /*Fetching list of holidays*/
                    SetTotalSundaysAndHolidays(_connection);

                    DataSet excelDataSet = DAL.GetDataTableFromExcel(StateHelper.SignatureFilePath);
                    //  excelDataSet.Tables[0].TableName = "hr_employeeattendance";
                    DAL.RemoveEmptyRow(excelDataSet);

                    LCS.ValidateDateTime(excelDataSet.Tables[0],"CHECKTIME");
                    _shiftDetails = LCS.GetEmployeesCurrentShiftDetailsCityWise(_connection,ddlcity.SelectedValue.Trim(),_year,_month);


                   

                    foreach(DataRow dr in excelDataSet.Tables[0].Rows)
                    {
                        if(dr["city"].ToString().ToUpper() != ddlcity.SelectedItem.Text.Trim().ToUpper())
                        {

                            throw new ArgumentException("City Not Matched");
                        }
                    }

                    DataSet final_ds = new DataSet();
                    final_ds = LCS.GetDataTableSchema(_connection,"hr_employeeattendance");
                    final_ds.Tables[0].TableName = "hr_employeeattendance";
                    final_ds.Tables.Add(DAL.ExecuteDataTable(_connection,CommandType.Text,"SELECT he.EMP_NO,IFNULL(he.attandanceid,0) attandanceid  FROM hr_employeepersonaldetail he WHERE he.EMP_STATUS='A' AND he.P_CITY_CODE='" + ddlcity.SelectedValue + "'"));
                    if(final_ds.Tables[1] != null && final_ds.Tables[1].Rows.Count > 0)
                    {
                        foreach(DataRow dr in final_ds.Tables[1].Rows)
                        {
                            DataRow[] empAttLogs = excelDataSet.Tables[0].Select("userid = '" + dr[1] + "'");

                            /* For Karachi Region (i.e. if emp got no empNo in Excel file) */

                            if(empAttLogs != null && empAttLogs.Count() > 0)
                            {
                                InsertLogRecords(final_ds,dr,empAttLogs,true);
                            }
                            /* For regions  other than karachi where empNo is mentioned in excel sheet*/
                            else
                            {
                                empAttLogs = excelDataSet.Tables[0].Select("emp_no = '" + dr[0] + "'");
                                if(empAttLogs != null && empAttLogs.Count() > 0)
                                {
                                    InsertLogRecords(final_ds,dr,empAttLogs,false);

                                }



                            }

                        }



                    }


                  

                    if(final_ds.Tables[0] != null)
                    {
                        if(final_ds.Tables[0].Rows.Count > 0)
                        {


                            final_ds.Tables.RemoveAt(1);
                         int a =   DeleteRecords(_connection,final_ds).Result;
                            result = MasterDetailEntry(final_ds,_connection).Result;
                        }
                    }

                    if(result == 0)
                    {
                        throw new ArgumentException("No Record(s) inserted");

                    }
                  
                    message(result + " Record(s) inserted.",false);

                }

            }
            else
            {
                throw new ArgumentException("No file uploaded yet.Please upload file again.");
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
            string exMessage = ex.Message;
            if(ex.Data["RowNo"] != null)
            {
                exMessage = string.Concat(exMessage,string.Format("Error @ RowNo {0}",Convert.ToInt32(ex.Data["RowNo"]) + 2));

            }
            message(exMessage,true);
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
        finally
        {
            if(StateHelper.SignatureFilePath != null)
            {
                try
                {
                    if(File.Exists(StateHelper.SignatureFilePath))
                    {
                        File.Delete(StateHelper.SignatureFilePath);
                    }
                }
                catch
                {
                }
                StateHelper.SignatureFilePath = null;
            }
        }
    }

    protected void btnreset_Click(object sender,EventArgs e)
    {
        try
        {
            Response.Redirect(Request.RawUrl,false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }

    }
    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if(ddl.ID == ddlcity.ID)
        {
            dt = LCS.GetCities(DAL.GetConnection(),"001",StateHelper.userid,true);
        }
        ddl.DataSource = dt;
        ddl.DataTextField = dt.Columns[1].ToString();
        ddl.DataValueField = dt.Columns[0].ToString();
        ddl.DataBind();
    }

    protected void btnDownloadSample_Click(object sender,EventArgs e)
    {
        try
        {
            Response.Redirect("Attendance_Sheet.aspx",false);
            Context.ApplicationInstance.CompleteRequest();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);

        }

    }
    protected void ddlYear_SelectedIndexChanged(object sender,EventArgs e)
    {
        if(int.Parse(ddlYear.SelectedValue.Trim()) < StateHelper.workingdate.Year)
        {
            LCS.BindMonthDropDown(ddlMonth);
        }
        else
        {
            LCS.BindMonthDropDown(ddlMonth,StateHelper.workingdate.Month);
        }
    }

    private void InsertLogRecords(DataSet final_ds,DataRow dr,DataRow[] empAttLogs,bool ForKarachi)
    {



        TimeSpan? Start_Time = null;
        TimeSpan? End_Time = null;
        TimeSpan? Grace_Time_IN = null;
        TimeSpan? Grace_Time_OUT = null;
        TimeSpan? Begin_IN = null;
        TimeSpan? End_IN = null;
        TimeSpan? Begin_OUT = null;
        TimeSpan? End_OUT = null;
        bool Active = false;
        bool NightShift = false;
        /* 
         emp_no	CHECKTIME	CHECKTYPE	city	USERID
         
         */


        /* If employee has any shift */
        var empShiftDetail = _shiftDetails.Select(string.Format("emp_no='{0}'",dr[0]));



        if(empShiftDetail != null)
        {
            if(empShiftDetail.Count() > 0)
            {
                /* Setting Shift Details */
                if(!empShiftDetail[0].IsNull("Start_Time"))
                {

                    Start_Time = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("Start_Time");

                }
                else
                {
                    throw new ArgumentException("Start time cannot be null");
                }
                if(!empShiftDetail[0].IsNull("End_Time"))
                {

                    End_Time = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("End_Time");


                }
                else
                {
                    throw new ArgumentException("End time cannot be null");
                }


                if(!empShiftDetail[0].IsNull("Grace_Time_IN"))
                {

                    Grace_Time_IN = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("Grace_Time_IN");

                }
                else
                {
                    throw new ArgumentException("Grace time in cannot be null");
                }



                if(!empShiftDetail[0].IsNull("Grace_Time_OUT"))
                {

                    Grace_Time_OUT = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("Grace_Time_OUT");

                }
                else
                {
                    throw new ArgumentException("Grace time out cannot be null");
                }



                if(!empShiftDetail[0].IsNull("Begin_IN"))
                {
                    Begin_IN = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("Begin_IN");
                }
                else
                {
                    throw new ArgumentException("Begin in time cannot be null");

                }

                if(!empShiftDetail[0].IsNull("End_IN"))
                {
                    End_IN = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("End_IN");
                }
                else
                {
                    throw new ArgumentException("End in time cannot be null");
                }



                if(!empShiftDetail[0].IsNull("Begin_OUT"))
                {
                    Begin_OUT = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("Begin_OUT");
                }
                else
                {
                    throw new ArgumentException("Begin out time cannot be null");

                }



                if(!empShiftDetail[0].IsNull("End_OUT"))
                {
                    End_OUT = (TimeSpan?)empShiftDetail[0].Field<TimeSpan>("End_OUT");
                }
                else
                {
                    throw new ArgumentException("End out time cannot be null");
                }

                if(!empShiftDetail[0].IsNull("Active"))
                {
                    Active = empShiftDetail[0].Field<string>("Active").Equals("y",StringComparison.InvariantCultureIgnoreCase);
                }
                else
                {
                    throw new ArgumentException("Shift Active Flag cannot be null");
                }

                if(!empShiftDetail[0].IsNull("NightShift"))
                {
                    NightShift = empShiftDetail[0].Field<string>("NightShift").Equals("y",StringComparison.InvariantCultureIgnoreCase);
                }
                else
                {
                    throw new ArgumentException("Shift NightShift Flag cannot be null");
                }


                if(NightShift)
                {

                    for(int day = 1;day <= DateTime.DaysInMonth(_year,_month);day++)
                    {
                        DateTime toDay = new DateTime(_year,_month,day);
                        DateTime previousDay = toDay - (new TimeSpan(1,0,0,0,0));
                        TimeSpan noon = new TimeSpan(12,0,0);

                        if(toDay.DayOfWeek == DayOfWeek.Sunday || _Holidays.Contains(day))
                        {
                            continue;
                        }

                        //if(day == 1)
                        //{

                        /* Fetching previous month logs*/
                        //var startInRange = previousDay + Begin_IN.Value;
                        var startInRange = previousDay + noon;
                        //var EndOutRange = toDay + End_OUT.Value;
                        var EndOutRange = toDay + noon;

                        long halfShiftDurationTicks;
                        TimeSpan halfShiftDuration = TimeSpan.Zero;



                        var filteredThumbs = empAttLogs.Where(a => a.Field<DateTime>("CHECKTIME") >= startInRange
                            && a.Field<DateTime>("CHECKTIME") <= EndOutRange);
                        if(filteredThumbs != null)
                        {
                            if(filteredThumbs.IsAny())
                            {

                                IEnumerable<DataRow> inLogs = null;
                                if((End_Time < Start_Time))
                                {
                                    halfShiftDurationTicks = (End_Time.Value.Add(TimeSpan.FromHours(24)) - Start_Time.Value).Duration().Ticks / 2;
                                    halfShiftDuration = TimeSpan.FromTicks(halfShiftDurationTicks);
                                }
                                else if(Start_Time == TimeSpan.Zero)
                                {
                                    halfShiftDurationTicks = (End_Time.Value - Start_Time.Value).Duration().Ticks / 2;
                                    halfShiftDuration = TimeSpan.FromTicks(halfShiftDurationTicks);
                                }


                                //Before 
                                if(End_IN.Value == TimeSpan.Zero || (End_IN.Value > TimeSpan.Zero && End_IN.Value < noon))
                                {

                                    //inLogs = filteredThumbs
                                    //    .Where(a => a.Field<DateTime>("CHECKTIME") >= (previousDay + Begin_IN.Value)
                                    //        && a.Field<DateTime>("CHECKTIME") <= (toDay + End_IN.Value));

                                    inLogs = filteredThumbs
                                        .Where(a => a.Field<DateTime>("CHECKTIME") >= (previousDay + Begin_IN.Value)
                                            && a.Field<DateTime>("CHECKTIME") <= (toDay + Start_Time + halfShiftDuration));
                                }
                                else
                                {
                                    halfShiftDurationTicks = (End_Time.Value - Start_Time.Value).Duration().Ticks / 2;
                                    halfShiftDuration = TimeSpan.FromTicks(halfShiftDurationTicks);

                                    inLogs = filteredThumbs
                                        .Where(a => a.Field<DateTime>("CHECKTIME") >= (previousDay + Begin_IN.Value)
                                            && a.Field<DateTime>("CHECKTIME") <= (previousDay + Start_Time + halfShiftDuration));
                                }

                                if(inLogs != null)
                                {
                                    if(inLogs.IsAny())
                                    {
                                        var thumbInDr = inLogs
                                            .OrderBy(a => a.Field<DateTime>("CHECKTIME"))
                                            .FirstOrDefault();

                                        DataRow clonDr = final_ds.Tables[0].NewRow();
                                        clonDr["emp_no"] = dr[0].ToString();
                                        clonDr["CHECKTIME"] = thumbInDr["CHECKTIME"];
                                        clonDr["CHECKTYPE"] = 'I';
                                        clonDr["City"] = thumbInDr["city"].ToString().ToUpper();
                                        clonDr["Year"] = _year;
                                        clonDr["Month"] = _month;
                                        clonDr["Status"] = "N";
                                        clonDr["Day"] = day;
                                        if(ForKarachi)
                                        {

                                            clonDr["USERID"] = dr[1];
                                        }
                                        else
                                        {
                                            clonDr["USERID"] = 0;
                                        }
                                        clonDr["Created_Date"] = DateTime.Now;
                                        clonDr["CreatedBy"] = StateHelper.userid;

                                        final_ds.Tables[0].Rows.Add(clonDr);

                                    }
                                }


                                IEnumerable<DataRow> outLogs = null;
                                if(Begin_OUT == TimeSpan.Zero || (Begin_OUT.Value > TimeSpan.Zero && Begin_OUT < noon))
                                {
                                    outLogs = filteredThumbs
                                        .Where(a => a.Field<DateTime>("CHECKTIME") >= (toDay + Begin_OUT.Value)
                                            && a.Field<DateTime>("CHECKTIME") <= (toDay + End_OUT.Value));
                                }
                                else
                                {

                                    outLogs = filteredThumbs
                                        .Where(a => a.Field<DateTime>("CHECKTIME") >= (previousDay + Begin_OUT.Value)
                                            && a.Field<DateTime>("CHECKTIME") <= (previousDay + End_OUT.Value));
                                }

                                /* For Out have to fetch Last Thumb entry */
                                var lastThumbOut = outLogs
                                    //.Where(a => a.Field<DateTime>("CHECKTIME").Day == day)
                                    .OrderBy(a => a.Field<DateTime>("CHECKTIME"))
                                    .LastOrDefault();
                                if(lastThumbOut != null)
                                {
                                    DataRow clonDr = final_ds.Tables[0].NewRow();
                                    clonDr["emp_no"] = dr[0].ToString();
                                    clonDr["CHECKTYPE"] = 'O';
                                    clonDr["CHECKTIME"] = lastThumbOut["CHECKTIME"];
                                    clonDr["City"] = lastThumbOut["city"].ToString().ToUpper();
                                    clonDr["Year"] = _year;
                                    clonDr["Month"] = _month;
                                    clonDr["Status"] = "N";
                                    clonDr["Day"] = day;
                                    if(ForKarachi)
                                    {

                                        clonDr["USERID"] = dr[1];
                                    }
                                    else
                                    {
                                        clonDr["USERID"] = 0;
                                    }
                                    clonDr["Created_Date"] = DateTime.Now;
                                    clonDr["CreatedBy"] = StateHelper.userid;

                                    final_ds.Tables[0].Rows.Add(clonDr);
                                }


                            }
                        }


                    }
                }

                    /* For shift those are not of Night Shift type */
                else
                {
                    var shiftHalfDurationTicks = ((End_Time.Value == TimeSpan.Zero ? TimeSpan.FromHours(24) : End_Time.Value) - Start_Time.Value).Duration().Ticks / 2;
                    var shiftHalfDuration = TimeSpan.FromTicks(shiftHalfDurationTicks);

                    var wholeMonthThumbs = empAttLogs
                        .Where(a => a.Field<DateTime>("CHECKTIME").Month == _month);


                    for(int day = 1;day <= DateTime.DaysInMonth(_year,_month);day++)
                    {
                        DateTime toDay = new DateTime(_year,_month,day);
                        DateTime previousDay = toDay - (new TimeSpan(1,0,0,0,0));
                        TimeSpan noon = new TimeSpan(12,0,0);

                        if(toDay.DayOfWeek == DayOfWeek.Sunday || _Holidays.Contains(day))
                        {
                            continue;
                        }


                        //var intThumbs = toDayThumbs
                        //    .Where(a => a.Field<DateTime>("CHECKTIME").TimeOfDay >= Begin_IN
                        //        && a.Field<DateTime>("CHECKTIME").TimeOfDay <= End_IN);

                        var intThumbs = wholeMonthThumbs
                            .Where(a => a.Field<DateTime>("CHECKTIME") >= ((Begin_IN > Start_Time) ? (a.Field<DateTime>("CHECKTIME").AddDays(-1) + Begin_IN) : ((new DateTime(_year,_month,day)) + Begin_IN))
                                && a.Field<DateTime>("CHECKTIME") <= (toDay + Start_Time.Value + shiftHalfDuration));

                        if(intThumbs != null)
                        {
                            if(intThumbs.IsAny())
                            {
                                /* For In have to fetch First Thumb entry */
                                var firstThumbIn = intThumbs
                                    .OrderBy(a => a.Field<DateTime>("CHECKTIME"))
                                    .FirstOrDefault();
                                if(firstThumbIn != null)
                                {
                                    DataRow clonDr = final_ds.Tables[0].NewRow();
                                    clonDr["emp_no"] = dr[0].ToString();
                                    clonDr["CHECKTIME"] = firstThumbIn["CHECKTIME"];
                                    clonDr["CHECKTYPE"] = 'I';
                                    clonDr["City"] = firstThumbIn["city"].ToString().ToUpper();
                                    clonDr["Year"] = _year;
                                    clonDr["Month"] = _month;
                                    clonDr["Status"] = "N";
                                    clonDr["Day"] = day;
                                    if(ForKarachi)
                                    {

                                        clonDr["USERID"] = dr[1];
                                    }
                                    else
                                    {
                                        clonDr["USERID"] = 0;
                                    }
                                    clonDr["Created_Date"] = DateTime.Now;
                                    clonDr["CreatedBy"] = StateHelper.userid;

                                    final_ds.Tables[0].Rows.Add(clonDr);
                                }


                            }
                        }

                        var endLimit = TimeSpan.Zero;
                        if(End_Time > TimeSpan.FromTicks(1) && End_Time < TimeSpan.FromHours(20))
                        {
                            endLimit = TimeSpan.FromHours(24);
                        }
                        else
                        {
                            endLimit = TimeSpan.FromHours(28);
                        }
                        var outThumbs = wholeMonthThumbs
                            //.Where(a => a.Field<DateTime>("CHECKTIME") >= (toDay + Begin_OUT)
                                .Where(a => a.Field<DateTime>("CHECKTIME") > (toDay + Start_Time.Value + shiftHalfDuration)
                                && a.Field<DateTime>("CHECKTIME") <= (toDay + endLimit));

                        if(outThumbs != null)
                        {
                            if(outThumbs.IsAny())
                            {
                                /* For Out have to fetch Last Thumb entry */
                                var lastThumbOut = outThumbs
                                    .OrderBy(a => a.Field<DateTime>("CHECKTIME"))
                                    .LastOrDefault();
                                if(lastThumbOut != null)
                                {
                                    DataRow clonDr = final_ds.Tables[0].NewRow();
                                    clonDr["emp_no"] = dr[0].ToString();
                                    clonDr["CHECKTIME"] = lastThumbOut["CHECKTIME"];
                                    clonDr["CHECKTYPE"] = 'O';
                                    clonDr["City"] = lastThumbOut["city"].ToString().ToUpper();
                                    clonDr["Year"] = _year;
                                    clonDr["Month"] = _month;
                                    clonDr["Status"] = "N";
                                    clonDr["Day"] = day;
                                    if(ForKarachi)
                                    {

                                        clonDr["USERID"] = dr[1];
                                    }
                                    else
                                    {
                                        clonDr["USERID"] = 0;
                                    }
                                    clonDr["Created_Date"] = DateTime.Now;
                                    clonDr["CreatedBy"] = StateHelper.userid;

                                    final_ds.Tables[0].Rows.Add(clonDr);
                                }


                            }
                        }

                    }
                }

            }
        }

    }
    private void SetTotalSundaysAndHolidays(MySqlConnection _connection)
    {



        /* Holidays DataRows (FromDate , ToDate) for all cities */
        DataTable _HolidaysFound; _HolidaysFound = LCS.GetListOfHolidays(_connection,_year,_month,_cityID);
        //if (!Convert.IsDBNull(holidaysFound))
        //{
        //    totalMonthHolidays = int.Parse(holidaysFound.ToString());
        //}

        if(_HolidaysFound != null)
        {
            _Holidays = new List<int>();

            foreach(DataRow row in _HolidaysFound.Rows)
            {

                _Holidays.AddRange(LCS.GetListOfDaysExcludingWeekDay(row.Field<DateTime>("ToDate"),
                            row.Field<DateTime>("FromDate"),DayOfWeek.Sunday));


            }

        }
    }
}

public class EmployeeAttendanceModel
{
    public string Emp_no { get; set; }
    public string CHECKTIME { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public int Day { get; set; }
    public string CHECKTYPE { get; set; }
    public string City { get; set; }
    public int USERID { get; set; }
    public string Status { get; set; }
   
}

