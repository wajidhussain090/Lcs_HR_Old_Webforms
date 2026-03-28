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
using OfficeOpenXml;

public partial class EmpADdetails : Page
{

    private string lastAdDetailCode = "";
    private string lastAdCode = "";
    private DateTime? latestToDate = null;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Allownce/Deducation Details";
        DataRow dr = LCS.checkrights("003", "002", "006"); page_id = "003002006";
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
        if (ModeUpdate.Value == "0")
        {
            if (new List<string> { "135", "125", "163" }.Contains(StateHelper.userid) && StateHelper.Insert == "1")
            {
                btnsave.Enabled = true;
            }
            else
            {
                btnsave.Enabled = false;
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
            // pnlmessage.Visible = false;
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
                        if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            DateTime t;

                            if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out t))
                            {
                                txtToDate.Text = Request[txtToDate.UniqueID];
                                _ToDate.SelectedDate = t;
                            }
                            else
                            {
                                txtToDate.Clear();
                                _ToDate.SelectedDate = null;
                            }

                        }
                        else
                        {
                            txtToDate.Clear();
                            _ToDate.SelectedDate = null;
                        }
                    }
                    else
                    {
                        txtToDate.Clear();
                        _ToDate.SelectedDate = null;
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
        int isExecutive = StateHelper.user_role == "023" ? 1 : 0;
        return DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT
                                     hr.`Code`,
                                     empdet.`NAME`,
                                     empdet.`emp_no`,
                                     adDet.`FullName` adName,
                                     hr.`EffectiveFrom`,
                                     hr.`EffectiveTo`,
                                     hr.`AD_Year`,
                                     hr.`Comments`
                                   FROM
                                     `hr_employeead_details` hr
                                     INNER JOIN `hr_employeepersonaldetail` empDet
                                       ON hr.`Emp_No` = empdet.`EMP_NO`
                                     INNER JOIN `hr_allow_ded_details` adDet
                                       ON hr.ad_code = addet.`Code` INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE = lul.city_code 
                               WHERE lul.userid = '" + StateHelper.userid + "' AND empDet.`IsExecutive` = " + isExecutive + " ORDER BY hr.`Code` desc  ");
    }
    protected void getdata()
    {
        try
        {
            ModeUpdate.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtAdDescription.Text = "";
            txtAdCode.Text = "";
            txtComments.Text = "";
            txtComments.Text = "";
            _FromDate.SelectedDate = StateHelper.workingdate;
            _ToDate.SelectedDate = null;
            txtToDate.Enabled = false;
            txtToDate.Text = "";
            txtFromDate.Clear();
            txtToDate.Clear();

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
            ModeUpdate.Value = "1";
            txtToDate.Enabled = true;
            LinkButton _adCode = sender as LinkButton;
            buttonscheck();

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT 
  hr.`Code`,
hr.`Emp_No`,  
  empdet.`NAME`,
hr.ad_code,
  adDet.`FullName` adName,
  hr.`EffectiveFrom`,
  hr.`EffectiveTo`,
  hr.`AD_Year`,
  hr.`Comments` 
FROM
  `hr_employeead_details` hr 
  INNER JOIN `hr_employeepersonaldetail` empDet 
    ON hr.`Emp_No` = empdet.`EMP_NO` 
  INNER JOIN `hr_allow_ded_details` adDet 
    ON hr.ad_code = addet.`Code` 

where hr.`Code`=@Code
", new MySqlParameter("@Code", _adCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _adCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                        txtAdCode.Text = dt.Rows[0]["ad_code"].ToString();
                        txtAdDescription.Text = dt.Rows[0]["adName"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["EffectiveFrom"]);

                        if (!Convert.IsDBNull(dt.Rows[0]["EffectiveTo"]))
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["EffectiveTo"]);
                            //     txtToDate.Text = Convert.ToDateTime(dt.Rows[0]["EffectiveTo"]).ToString("dd/MM/yyyy");
                            //txtToDate.Enabled = false;
                            //btnupdate.Enabled = false;
                            //btndelete.Enabled = false;
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                            txtToDate.Enabled = true;
                        }


                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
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

        string sqlQuery = @"SELECT empAD.Code FROM hr_employeead_details empAD
WHERE empAD.Emp_No=@Emp_No and empAD.EffectiveTo is NULL   AND empAD.AD_Code=@AD_Code LIMIT 1;";
        var lastRecordNo = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery,
            new MySqlParameter("@Emp_no", txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@AD_Code", txtAdCode.Text.Trim())
            );
        if (lastRecordNo != null && lastRecordNo != DBNull.Value)
        {
            string message = string.Format("You should update ToDate of record number \"{0}\" for selected employee.", lastRecordNo.ToString());
            throw new ArgumentException(message);
        }
        //if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
        //{
        //    txtFromDate.Focus();
        //    throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
        //}






    }
    private void GetLastAdID(MySqlConnection con, string empID, out string AdDetailCode, out string AdCode, out DateTime? _latestToDate)
    {
        AdDetailCode = "";
        AdCode = "";
        string sqlQuery = "";
        _latestToDate = null;
        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Emp_No", empID));

        if (ModeUpdate.Value == "0")
        {
            sqlQuery = @"SELECT CODE ,AD_Code,EffectiveTo FROM  hr_employeead_details 
WHERE Emp_No=@Emp_No and AD_Code =@AD_Code and EffectiveTo is null
order by code desc
LIMIT 0,1

";
            _params.Add(new MySqlParameter("@AD_Code", txtAdCode.Text.Trim()));

        }
        else
        {
            sqlQuery = @"SELECT CODE ,AD_Code,EffectiveTo  FROM  hr_employeead_details
WHERE code<>@code and Emp_No=@Emp_No
ORDER BY code desc
LIMIT 0,1;
";
            _params.Add(new MySqlParameter("@code", txtCode.Text.Trim()));

        }

        var latestCode = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (latestCode != null)
        {
            if (latestCode.Rows.Count > 0)
            {
                if (!latestCode.Rows[0][0].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    AdDetailCode = latestCode.Rows[0][0].ToString();
                }
                if (!latestCode.Rows[0][1].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    AdCode = latestCode.Rows[0][1].ToString();
                }
                if (latestCode.Rows[0][2] != DBNull.Value)
                {
                    _latestToDate = Convert.ToDateTime(latestCode.Rows[0][2]);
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


                /* Fetching lastAdDetailCode code and lastAdCode */
                //GetLastAdID(con,txtEmployeeCode.Text.Trim(),out lastAdDetailCode,out lastAdCode,out latestToDate);

                /* Validation checking */
                ValidateInuptsInsert(con);




                string _adCode = LCS.GetID("hr_employeead_details", "Code");
                string _sqlQuery = @"INSERT INTO hr_employeead_details 
VALUES
  (
    @Code,
    '" + txtEmployeeCode.Text.Trim() + @"',
    '" + txtAdCode.Text.Trim() + @"',
    @EffectiveFrom,
    @EffectiveTo,
    @AD_Year,
    @Current_Flag,
    @Comments,
b'0',
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                    new MySqlParameter("@Code",_adCode),
    //new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    //new MySqlParameter("@AD_Code",txtAdCode.Text.Trim()),
    new MySqlParameter("@EffectiveFrom",_FromDate.SelectedDate),
    new MySqlParameter("@EffectiveTo", DBNull.Value),
    new MySqlParameter("@AD_Year",_FromDate.SelectedDate.Value.Year),
    new MySqlParameter("@Current_Flag",DBNull.Value),
    new MySqlParameter("@Comments",txtComments.Text.Trim()),
    new MySqlParameter("@createdby",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@updatedby",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                //if (!string.IsNullOrEmpty(lastAdDetailCode))
                //{
                //    _sqlQuery += "Update hr_employeead_details set EffectiveTo=@toDateLast where code=@lastAdDetailCode;";
                //    paramaters.Add(new MySqlParameter("@lastAdDetailCode", lastAdDetailCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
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
    private void ValidateIfRecordIsDeletable(MySqlConnection con)
    {
        var validations = LCS.Exists(new List<Tuple<string, string>>(){
                            Tuple.Create<string,string>("hr_employeead_details","code=@code and EffectiveTo IS NOT NULL")

                    }, con, new MySqlParameter[] {new MySqlParameter("@code",txtCode.Text.Trim())

                    });

        if (validations.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.OrdinalIgnoreCase))
        {

            txtComments.Focus();
            throw new ArgumentException("You cannot delete this record. You have to update or delete Employee's current Allownce/Deducation record.");
        }
    }
    private void ValidateInputsForUpdate(MySqlConnection con)
    {
        //  ValidateIfRecordIsDeletable(con);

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
        string sqlQuery = @"SELECT empAD.Code FROM hr_employeead_details empAD
WHERE empAD.Emp_no=@Emp_no and empAD.EffectiveTo IS NULL AND empAD.Code<>@Code 
AND empAD.AD_Code=@AD_Code
LIMIT 1;";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@Code",txtCode.Text.Trim())  ,
            new MySqlParameter("@AD_Code",txtAdCode.Text.Trim())
            };
        object currentRecord = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (currentRecord != null && currentRecord != DBNull.Value)
        {
            throw new ArgumentException(string.Format("You've to update employee's current record.(i.e. Record # {0})", currentRecord));
        }
        #region OLD
        //GetLastAdID(con, txtEmployeeCode.Text.Trim(), out lastAdDetailCode, out lastAdCode);
        //if (!string.IsNullOrEmpty(lastAdCode))
        //{
        //    if (lastAdCode.Equals(txtAdCode.Text.Trim()))
        //    {
        //        throw new ArgumentException(string.Format("You cannot set current Allownce/Deducation to {0}. You cannot assign same Allownce/Deducation over and over.", txtAdDescription.Text.Trim().ToDQuote()));
        //    }
        //}

        //        var sqlQuery = @"SELECT EffectiveTo FROM hr_employeead_details WHERE  code<@code and emp_no=@emp_no and AD_Code=@AD_Code
        //ORDER BY CODE DESC 
        //LIMIT 0,1

        //";
        //        DateTime? __latestToDate = null;
        //        var latestFetchedDate = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,new MySqlParameter[] { new MySqlParameter("@code",txtCode.Text.Trim()),new MySqlParameter("@emp_no",txtEmployeeCode.Text.Trim()),new MySqlParameter("@AD_Code",txtAdCode.Text.Trim()) });

        //        if(latestFetchedDate != null)
        //        {
        //            __latestToDate = Convert.ToDateTime(latestFetchedDate);
        //        }

        //        if(__latestToDate.HasValue)
        //        {
        //            if(_FromDate.SelectedDate <= __latestToDate.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"",__latestToDate.Value.AddDays(1).ToString("dd/MM/yyyy")));
        //            }
        //if (_FromDate.SelectedDate.Value.AddDays(-1) == __latestToDate.Value)
        //{
        //    txtFromDate.Focus();
        //    throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", __latestToDate.Value.ToString("dd/MM/yyyy")));
        //}

        #endregion
    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                ValidateInputsForUpdate(con);

                string _sqlQuery = @"UPDATE 
  hr_employeead_details 
SET  
  Emp_No = @Emp_No,
  AD_Code = @AD_Code,
  EffectiveFrom = @EffectiveFrom,  
  EffectiveTo = @EffectiveTo,
  AD_Year = @AD_Year,
  Current_Flag = @Current_Flag,
  Comments = @Comments,
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
   new MySqlParameter("@Code",txtCode.Text.Trim()),
    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
    new MySqlParameter("@AD_Code",txtAdCode.Text.Trim()),
    new MySqlParameter("@EffectiveFrom",_FromDate.SelectedDate),
    new MySqlParameter("@EffectiveTo",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:(object)_ToDate.SelectedDate),
    new MySqlParameter("@AD_Year",_FromDate.SelectedDate.Value.Year),
    new MySqlParameter("@Current_Flag",DBNull.Value),
    new MySqlParameter("@Comments",txtComments.Text.Trim()),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                //if (!string.IsNullOrEmpty(lastAdDetailCode))
                //{
                //    _sqlQuery += "Update hr_employeead_details set EffectiveTo=@toDateLast where code=@lastAdDetailCode;";
                //    paramaters.Add(new MySqlParameter("@lastAdDetailCode", lastAdDetailCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                //}
                _transaction = con.BeginTransaction();
                var _params = new MySqlParameter[] {
                        //Code, Emp_No, AD_Code
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())
                };

                LCS.AuditChanges(con, "hr_employeead_details", "U", _params);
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
    private void ValidationForDelete(MySqlConnection con)
    {
        string query = @"select Code  from hr_employeead_details 
 where Code>@code and Emp_no=@Emp_no and EffectiveTo is NULL 
AND AD_Code=@AD_Code LIMIT 1";
        var lastActiveRecord = DAL.ExecuteScalar(
            con, CommandType.Text, query
            , new MySqlParameter("@code", txtCode.Text.Trim())
            , new MySqlParameter("@Emp_no", txtEmployeeCode.Text.Trim())
            , new MySqlParameter("@AD_Code", txtAdCode.Text.Trim())
            );
        if (lastActiveRecord != DBNull.Value && lastActiveRecord != null)
        {
            throw new ArgumentException(string.Format("You cannot delete this record.You have to update ToDate of record # {0}.", lastActiveRecord));
        }
        //ValidateIfRecordIsDeletable(con);

    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {

                if (LCS.CheckReferences("hr_employeead_details", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }

                ValidationForDelete(con);
                string deleteQuery = @"delete from hr_employeead_details where Code = @Code;";

                /* Getting last AD COde for updation i-e setting todate to null */
                // GetLastAdID(con, txtEmployeeCode.Text.Trim(), out lastAdDetailCode, out lastAdCode);

                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                        };

                if (!string.IsNullOrEmpty(lastAdDetailCode))
                {
                    deleteQuery += "Update hr_employeead_details set EffectiveTo=@toDateLast where code=@lastAdDetailCode;";
                    paramaters.Add(new MySqlParameter("@lastAdDetailCode", lastAdDetailCode));
                    paramaters.Add(new MySqlParameter("@toDateLast", DBNull.Value));
                }

                _transaction = con.BeginTransaction();
                /* Recording Changes before delete */

                var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                    new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())

                };

                LCS.AuditChanges(con, "hr_employeead_details", "D", _params);
                int noOfRecordsDeleted = DAL.ExecuteNonQuery(con, CommandType.Text, deleteQuery, paramaters.ToArray());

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
            Label fromDate = (Label)e.Row.FindControl("lblEffetiveFrom");
            Label toDate = (Label)e.Row.FindControl("lblEffectiveTo");


            if (fromDate != null)
            {
                if (!string.IsNullOrEmpty(fromDate.Text))
                {
                    fromDate.Text = DateTime.Parse(fromDate.Text.Trim()).ToString("dd/MM/yyyy");
                }

            }
            if (toDate != null)
            {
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
            ModeUpdate.Value = "0";
            buttonscheck();
        }
        catch (Exception ex)
        {
            ErrorLogger.LogError(ex);
        }
    }

    protected void btnBulkUpload_Click(object sender, EventArgs e)
    {

        if (!bulkEmployeeAllowences.HasFile)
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

                using (var package = new ExcelPackage(bulkEmployeeAllowences.FileContent))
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

                    foreach (DataRow row in dt.Rows)
                    {
                        string empCode = row["EmpCode"].ToString().Trim();

                        DateTime fromDate = DateTime.Parse(row["FromDate"].ToString());
                        string toDateText = row["ToDate"].ToString().Trim();
                        DateTime? toDate = string.IsNullOrEmpty(toDateText) ? (DateTime?)null : DateTime.Parse(toDateText);
                        string comments = row["Comments"].ToString().Trim();

                        string ADQuery = "SELECT ad.Code FROM  hr_allow_ded_details ad WHERE ad.FullName LIKE  @AD LIMIT 1";
                        MySqlParameter ADParam = new MySqlParameter("@AD", row["AD_Name"].ToString().Trim());
                        object ADTypeCodeobj = DAL.ExecuteScalar(_transaction, CommandType.Text, ADQuery, ADParam);
                        if (ADTypeCodeobj == null || ADTypeCodeobj == DBNull.Value)
                        {
                            throw new Exception($"ADName  '{row["AD_Name"]}' not found.");
                        }
                        if (empCode.Length == 13)
                        {
                            empCode = empCode.PadLeft(14, '0');
                        }

                        if (!string.IsNullOrEmpty(empCode))
                        {
                            if (empCode.Length <= 5)
                            {
                                empCode = empCode.PadLeft(14, '0');
                            }
                        }


                        string existingCheckQuery = @"SELECT Code FROM hr_employeead_details 
                                  WHERE Emp_No = @Emp_No AND AD_Code = @AD_Code AND EffectiveTo IS NULL  LIMIT 1";
                        List<MySqlParameter> checkParams = new List<MySqlParameter>
    {
        new MySqlParameter("@Emp_No", empCode),
        new MySqlParameter("@AD_Code", ADTypeCodeobj)
    };

                        object existingCodeObj = DAL.ExecuteScalar(_transaction, CommandType.Text, existingCheckQuery, checkParams.ToArray());
                        if (existingCodeObj != null && existingCodeObj != DBNull.Value)
                        {

                            string updateQuery = "UPDATE hr_employeead_details SET EffectiveTo = @ToDate, UpdatedBy = @UpdatedBy, Updated_Date = @UpdatedDate WHERE Code = @Code";
                            List<MySqlParameter> updateParams = new List<MySqlParameter>
        {
            new MySqlParameter("@ToDate", fromDate.AddDays(-1)),
            new MySqlParameter("@UpdatedBy", StateHelper.userid),
            new MySqlParameter("@UpdatedDate", DateTime.Now),
            new MySqlParameter("@Code", existingCodeObj.ToString())
        };

                            DAL.ExecuteNonQuery(_transaction, CommandType.Text, updateQuery, updateParams.ToArray());
                        }
                        ValidateBulkUploaderDates(fromDate, toDate, empCode);

                        string _adCode = LCS.GetID("hr_employeead_details", "Code");
                        string _sqlQuery = @"INSERT INTO hr_employeead_details 
VALUES
  (
    @Code,
@Emp_No,
@AD_Code,
    @EffectiveFrom,
    @EffectiveTo,
    @AD_Year,
    @Current_Flag,
    @Comments,
b'0',
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date
  ) ;";
                        List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                    new MySqlParameter("@Code",_adCode),
   new MySqlParameter("@Emp_No",empCode),
   new MySqlParameter("@AD_Code",ADTypeCodeobj),
    new MySqlParameter("@EffectiveFrom",fromDate),
    new MySqlParameter("@EffectiveTo", toDate),
    new MySqlParameter("@AD_Year",fromDate.Year),
    new MySqlParameter("@Current_Flag",DBNull.Value),
    new MySqlParameter("@Comments",comments),
    new MySqlParameter("@createdby",StateHelper.userid),
    new MySqlParameter("@Created_Date",DateTime.Now),
    new MySqlParameter("@updatedby",StateHelper.userid),
    new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                        try
                        {
                            int insertResult = DAL.ExecuteNonQuery(con, CommandType.Text, _sqlQuery, paramaters.ToArray());
                            if (insertResult <= 0)
                                throw new Exception($"Insert failed for EmpCode: {empCode}");

                        }
                        catch (MySqlException ex)
                        {
                            ErrorLogger.LogError(ex);
                            message("Database Error", true);
                        }


                    }
                }

                _transaction.Commit();

                Session["UploadSuccessMessage"] = "Bulk Upload Complated Sucessfully";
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

