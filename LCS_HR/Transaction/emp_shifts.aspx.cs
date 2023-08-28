using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;



public partial class emp_shifts : Page
{
    private string lastShiftDetailCode = "";
    private string lastShiftCode = "";
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Shifts";
        DataRow dr = LCS.checkrights("003", "002", "007");page_id = "003002007";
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
        if (ModeUpdate.Value == "0")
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
                    bindCombo(ddlshifts);
                    SetColumns();
                    buttonscheck();

                }
                else
                {
                    if (txtToDate.Enabled)
                        if (Request[txtToDate.UniqueID].Length > 0)
                        {
                            txtToDate.Text = Request[txtToDate.UniqueID];
                            _ToDate.SelectedDate = DateTime.Parse(Request[txtToDate.UniqueID], new System.Globalization.CultureInfo("EN-GB"), System.Globalization.DateTimeStyles.AssumeLocal);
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
            Response.Redirect(redirectPath, true);
            Context.ApplicationInstance.CompleteRequest();
        }



    }
    private static DataTable GetGridData(MySqlConnection con)
    {
        return DAL.ExecuteDataTable(con,CommandType.Text,@"SELECT
  ID,
  sd.Name shiftname,
  ep.Name empname,
  ep.emp_no,
  DATE_FORMAT(FromDate, '%e/%m/%Y') FromDate,
  DATE_FORMAT(ToDate, '%e/%m/%Y') ToDate
FROM hr_employeeshifttimings es
  INNER JOIN hr_employeepersonaldetail ep
    ON es.emp_no = ep.emp_no
  INNER JOIN hr_shiftdetails sd
    ON sd.Code = es.ShiftCode
  INNER JOIN lcs_user_location lul
    ON ep.P_CITY_CODE = lul.city_code
WHERE lul.USERID = '" + StateHelper.userid + @"'
ORDER BY ID DESC");
    }
    protected void getdata()
    {
        try
        {
            ModeUpdate.Value = "0";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            txtToDate.Text = "";
            txtbranchid.Text = "Auto Generated";
            txtempcode.Clear();
            txtempdesc.Clear();
            ddlshifts.SelectedIndex = 0;
            txtcomments.Clear();
            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                }
                dg1.PageIndex=0;	
                dg1.DataSource = dt;
                dg1.DataBind();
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
            ModeUpdate.Value = "1";
            LinkButton ls = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, "SELECT ShiftCode, es.Emp_No, ep.NAME, FromDate, ToDate, es.Comments,es.OffDay from hr_employeeshifttimings  es INNER JOIN hr_employeepersonaldetail ep ON es.Emp_No=ep.EMP_NO where es.id = '" + ls.Text.Trim() + "'");
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtbranchid.Text = ls.Text;
                        txtempdesc.Text = dt.Rows[0]["name"].ToString();
                        txtempcode.Text = dt.Rows[0]["emp_no"].ToString();
                        ddlshifts.SelectedValue = dt.Rows[0]["ShiftCode"].ToString();


                        if (dt.Rows[0]["fromdate"] != DBNull.Value)
                        {
                            _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["fromdate"]);
                        }
                        else
                        {
                            txtFromDate.Text = "";
                            _ToDate.SelectedDate = null;
                        }
                        if (dt.Rows[0]["todate"] != DBNull.Value)
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["todate"]);
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                        }
                        txtcomments.Text = dt.Rows[0]["comments"].ToString();
                        if (dt.Rows[0]["OffDay"] != null && dt.Rows[0]["OffDay"].ToString()!="")
                        {
                            OffDayList.SelectedValue = dt.Rows[0]["OffDay"].ToString();
                            checkdayOff.Checked = true;
                        }
                        else
                        {
                            OffDayList.SelectedIndex = 0;
                            checkdayOff.Checked = false;
                        }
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
    private void GetLastShiftID(MySqlConnection con, string empID, out string shiftDetailCode, out string shiftCode)
    {
        shiftDetailCode = "";
        shiftCode = "";
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Emp_No", empID));

        if (ModeUpdate.Value == "0")
        {
            sqlQuery = @"SELECT ID shifDetailCode,ShiftCode FROM  hr_employeeshifttimings 
WHERE Emp_No=@Emp_No and ToDate is null
LIMIT 0,1

";
        }
        else
        {
            sqlQuery = @"SELECT ID shifDetailCode,ShiftCode FROM  hr_employeeshifttimings
WHERE Emp_No=@Emp_No and  ID<>@ID
ORDER BY ID desc
LIMIT 0,1;
";
            _params.Add(new MySqlParameter("@ID", txtbranchid.Text.Trim()));

        }

        var latestCode = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (latestCode != null)
        {
            if (latestCode.Rows.Count > 0)
            {
                if (!latestCode.Rows[0][0].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    shiftDetailCode = latestCode.Rows[0][0].ToString();
                }
                if (!latestCode.Rows[0][1].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    shiftCode = latestCode.Rows[0][1].ToString();
                }
            }

        }

    }
    private void ValidateInuptsInsert(MySqlConnection con)
    {
        if (lastShiftCode.Equals(ddlshifts.SelectedValue.Trim(), StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee is already working in \"" + ddlshifts.SelectedItem.Text + "\"");
        }


        var sqlQuery = @"SELECT FromDate FROM hr_employeeshifttimings WHERE Emp_No=@Emp_No
ORDER BY ID DESC 
LIMIT 0,1

";
        DateTime? latestTime = null;
        var lastShiftTiming = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtempcode.Text.Trim()) });

        if (lastShiftTiming != null)
        {
            if (lastShiftTiming != DBNull.Value)
            {

                latestTime = Convert.ToDateTime(lastShiftTiming);
            }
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
        //if (StateHelper.roleDesc != "Developers")
        if (StateHelper.isAdmin != "1")
        {
            if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtempcode.Text.Trim()).ToString("MM/dd/yyyy")))
            {
                throw new ArgumentException("Employee Entry Date is not matched.");
            }
        }


    }
    protected void btnsave_Click(object sender, EventArgs e)
    {
        var OffDay="";
       

        MySqlTransaction _transaction = null;
        try
        {
            if (checkdayOff.Checked)
            {
                if (OffDayList.SelectedIndex != 0)
                {
                    OffDay = OffDayList.SelectedValue;
                }
                else { throw new ArgumentException("Please select Off day"); }
            }
            else
            {
                OffDay = "";
            }

            using (var con = DAL.GetConnection())
            {


                /* Fetching lastShiftDetailCode code and lastShiftCode */
                GetLastShiftID(con, txtempcode.Text.Trim(), out lastShiftDetailCode, out lastShiftCode);


                /* Validation checking */
                ValidateInuptsInsert(con);
                
                string _sqlQuery = "";
                string ID = LCS.GetID("hr_employeeshifttimings", "ID");
                _sqlQuery = @"insert into hr_employeeshifttimings values (@id,@shiftcode,@emp_no,@fromdate,@todate,@comments,@createdby,@createddate,@updatedby,@updateddate,@dayOff);";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                          new MySqlParameter("@shiftcode",ddlshifts.SelectedValue),
                          new MySqlParameter("@id",ID),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",DBNull.Value),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@createdby",Session["userid"]),
                          new MySqlParameter("@createddate",DateTime.Now),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now), 
                        };
                if (OffDay == "")
                {
                    paramaters.Add(new MySqlParameter("@dayoff",DBNull.Value));
                }
                else { paramaters.Add(new MySqlParameter("@dayoff", OffDay)); }
                /* Updating current employee last shift's Todate to currentday-1*/
                if (!string.IsNullOrEmpty(lastShiftDetailCode))
                {
                    _sqlQuery += "Update hr_employeeshifttimings set todate=@toDateLast where id=@lastShiftDetailCode;";
                    paramaters.Add(new MySqlParameter("@lastShiftDetailCode", lastShiftDetailCode));
                    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }
                _transaction = con.BeginTransaction();
                int rowsInserted = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (rowsInserted == -1)
                {
                    throw new ArgumentException("Error while inserting data in the database.");
                }

                _transaction.Commit();
                getdata();
                buttonscheck();
                message("Record Saved Successfully", false);
                //}
            }
        }
        catch (ArgumentException ex)
        {

            try
            {
                if (_transaction != null)
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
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
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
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
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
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
        var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_employeeshifttimings","id=@id and ToDate IS NOT NULL")            
        
        }, con, new MySqlParameter[] {new MySqlParameter("@id",txtbranchid.Text.Trim())
        
        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtcomments.Focus();
            throw new ArgumentException("You cannot delete this record.You have to update or delete Employee's current Shift Detail record.");
        }

        GetLastShiftID(con, txtempcode.Text.Trim(), out lastShiftDetailCode, out lastShiftCode);
        if (!string.IsNullOrEmpty(lastShiftCode))
        {
            if (lastShiftCode.Equals(ddlshifts.SelectedItem.Text.Trim()))
            {
                throw new ArgumentException(string.Format("You cannot set current {0}'s Shift to \"{1}\"", txtempdesc.Text.Trim(), ddlshifts.SelectedItem.Text.Trim()));
            }
        }

        var sqlQuery = @"SELECT FromDate FROM hr_employeeshifttimings WHERE id<>@id and emp_no=@emp_no
ORDER BY ID DESC 
LIMIT 0,1

";
        
        DateTime? latestTime = null;
        var lastFetchedShiftTiming = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@id", txtbranchid.Text.Trim()),new MySqlParameter("@emp_no",txtempcode.Text.Trim()) });

        if (lastFetchedShiftTiming != null)
        {
            latestTime = Convert.ToDateTime(lastFetchedShiftTiming);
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
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        string offday;
       

        try
        {

            if (checkdayOff.Checked)
            {
               
                if(OffDayList.SelectedIndex!=0)
                { offday = OffDayList.SelectedValue; }
                else
                {
                    throw new ArgumentException("please select off day ");
                }
            }
            else
            { offday = null; }

            using (var con = DAL.GetConnection())
            {

                ValidateInputsForUpdate(con);
                string _sqlQuery = "";
                _sqlQuery = @"update hr_employeeshifttimings set shiftcode=@shiftcode,emp_no=@emp_no,fromdate=@fromdate,todate=@todate,comments=@comments,updatedby = @updatedby,updated_date=@updateddate,offDay=@offday where ID = @id;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@id",txtbranchid.Text),
                          new MySqlParameter("@shiftcode",ddlshifts.SelectedValue),
                          new MySqlParameter("@emp_no",txtempcode.Text.Trim()),
                          new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                          new MySqlParameter("@todate",DBNull.Value),
                          new MySqlParameter("@comments",txtcomments.Text.Trim()),
                          new MySqlParameter("@updatedby",Session["userid"]),
                          new MySqlParameter("@updateddate",DateTime.Now),
                          new MySqlParameter("@offDay",offday),
                        };

                /* Updating current employee last shift's Todate to currentday-1*/
                if (!string.IsNullOrEmpty(lastShiftDetailCode))
                {
                    _sqlQuery += "Update hr_employeeshifttimings set todate=@toDateLast where id=@lastShiftDetailCode;";
                    paramaters.Add(new MySqlParameter("@lastShiftDetailCode", lastShiftDetailCode));
                    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                }

                /* Recording Changes before update */

                //ID, ShiftCode, Emp_No    
                var _params = new MySqlParameter[] {
                    new MySqlParameter("@ID",txtbranchid.Text),
                new MySqlParameter("@Emp_No",txtempcode.Text.Trim())
                };

                LCS.AuditChanges(con,"hr_employeeshifttimings","U",_params);
                int i = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());

                if (i == -1)
                {
                    throw new ArgumentException("Error while updating data in the database");
                }
                getdata();
                buttonscheck();
                message("Record updated Successfully", false);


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
    private void ValidationForDelete(MySqlConnection con)
    {
        var validations = LCS.Exists(new List<Tuple<string, string>>(){                   
                Tuple.Create<string,string>("hr_employeeshifttimings","id=@id and todate IS NOT NULL")            
        
        }, con, new MySqlParameter[] {new MySqlParameter("@id",txtbranchid.Text.Trim())
        
        });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtcomments.Focus();
            throw new ArgumentException("You cannot delete this record.You have to update or delete Employee's current shift detail record.");
        }
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                if (LCS.CheckReferences("hr_employeeshifttimings", new Dictionary<string, object> { { "ID", txtbranchid.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                /* Checking for validation whethere current record can be  deleteed or not ! */
                ValidationForDelete(con);
                /* Getting last ShiftID of current employee for setting to date to null */
                GetLastShiftID(con, txtempcode.Text.Trim(), out lastShiftDetailCode, out lastShiftCode);


                string sqlQuery = @"";
                List<MySqlParameter> _params = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@ID",txtbranchid.Text.Trim()),
                        };
                if (!string.IsNullOrEmpty(lastShiftDetailCode))
                {
                    sqlQuery += "Update hr_employeeshifttimings set ToDate=null where ID=@lastShiftDetailCode;";
                    _params.Add(new MySqlParameter("@lastShiftDetailCode", lastShiftDetailCode));

                }

                sqlQuery += @"delete from hr_employeeshifttimings where ID = @ID;";

                _transaction = con.BeginTransaction();
                /* Recording Changes before delete */

                //ID, ShiftCode, Emp_No    
                var _params2 = new MySqlParameter[] {
                    new MySqlParameter("@ID",txtbranchid.Text),
                new MySqlParameter("@Emp_No",txtempcode.Text.Trim())
                };

                LCS.AuditChanges(con,"hr_employeeshifttimings","D",_params2);
                int rowsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, sqlQuery, _params.ToArray());

                if (rowsDeleted == -1)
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
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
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
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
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
                    if(_transaction.Connection!=null)
                        if(_transaction.Connection.State== ConnectionState.Open)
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
    protected void txtbank_TextChanged(object sender, EventArgs e)
    {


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

    public void bindCombo(DropDownList ddl)
    {
        ddl.Items.Clear();
        DataTable dt = null;
        if (ddl.ID == ddlshifts.ID)
        {
            dt = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, "SELECT CODE, Name FROM hr_shiftdetails where active='Y' ");
        }

        if (dt == null)
        {
            dt = new DataTable();
            dt.Columns.Add("col1");
            dt.Columns.Add("col2");
        }
        if (dt.Rows.Count != 0)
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
    protected void txtempdesc_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string[] result = LCS.SplitString(txtempdesc.Text.Trim());
            if (result != null)
            {
                if (result.Length == 2)
                {
                    if(result[0].Split('~').Count() == 2)
                    {
                        if(LCS.CheckEmployeeExistence(result[0].Split('~')[1], result[1]))
                        {
                            txtempdesc.Text = result[0].Split('~')[1];
                            txtempcode.Text = result[1];
                            ddlshifts.Focus();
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
            txtempdesc.Clear();
            txtempcode.Clear();
            txtempdesc.Focus();
        }
    }
    protected void btnClearSearch_Click(object sender,EventArgs e)
    {
        try
        {
            getdata();
            txtsearch.Clear();
            ddlsearch.SelectedIndex = 0;
            ModeUpdate.Value="0";
            buttonscheck();
        }
        catch(Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }



    protected void dg1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}