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
using System.Threading.Tasks;
using Dapper;

public partial class Transaction_TagFuelCard : System.Web.UI.Page
{
  
        string page_id = "";
        private List<BulkInsertionFuelTransactionRecords> FuelTransactionList = new List<BulkInsertionFuelTransactionRecords>();
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Label title = (Label)Master.FindControl("_pageTitle");
            title.Text = "Employee Fuel Card Detail";
            DataRow dr = LCS.checkrights("003", "002", "012"); page_id = "003002012";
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
                        Session[page_id] = null;
                        getdata();
                        SetColumns();
                        buttonscheck();
                        BindFuelModeCombo();
                        trUploader.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" || StateHelper.userid == "163" ? true : false;
                        btnBulkUpload.Visible = (StateHelper.isAdmin != null && StateHelper.isAdmin == "1") || StateHelper.userid == "135" || StateHelper.userid == "044" || StateHelper.userid == "127" || StateHelper.userid == "137" || StateHelper.userid == "163" ? true : false;
                        btnBulkDelete.Visible = StateHelper.userid == "135" || StateHelper.userid == "163" || StateHelper.userid == "127" ? true : false;
                    }
                    else
                    {
                        if (Request[txtToDate.UniqueID] != null && Request[txtToDate.UniqueID].Length > 0)
                        {
                            DateTime __toDate;
                            if (!string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                            {
                                if (DateTime.TryParse(Request[txtToDate.UniqueID], new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out __toDate))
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
                        else if (string.IsNullOrEmpty(Request[txtToDate.UniqueID]))
                        {
                            txtToDate.Text = "";
                            _ToDate.SelectedDate = null;
                        }
                        if (txtFromDate.Enabled)
                            if (Request[txtFromDate.UniqueID] != null && Request[txtFromDate.UniqueID].Length > 0)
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
            string sqlQury = $@"
SELECT
 LPAD(emFuDet.`ID`, 6, 0)  AS `Code`,
  empDet.emp_no,
  empDet.`Name`,
  emFuDet.`FuelCardNo`,
  emFuDet.`FuelCardName`,
  emFuDet.CardLimit,
  DATE_FORMAT(emFuDet.FromDate,'%d/%m/%Y')FromDate,
  DATE_FORMAT(emFuDet.ToDate,'%d/%m/%Y')ToDate,
  emFuDet.`Comments`

FROM hr_fuelcarddetail emFuDet 
INNER JOIN `hr_employeepersonaldetail` empDet ON emFuDet.`emp_no` = empDet.`emp_no`
INNER JOIN lcs_user_location lul ON empDet.P_CITY_CODE = lul.city_code
WHERE lul.UserID = '{ StateHelper.userid }' 

-- AND `empDet`.`IsExecutive` = {(StateHelper.user_role == "023" ? 1 : 0)} 

ORDER BY emFuDet.`ID` DESC;";

            return DAL.ExecuteDataTable(con, CommandType.Text, sqlQury);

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

               
                ddlFuelMode.SelectedValue = "PDC";
               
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
        private void BindFuelModeCombo()
        {

            using (var _connection = DAL.GetConnection())
            {
                DataTable dt_FuelMode = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, string.Format(@"SELECT f.`ModeId`,f.`FuelMode` FROM `hr_fuelmode` f WHERE f.`IsDeleted` = 0 AND f.ModeId in ('PDC','FLC') ORDER BY SortID ASC;"));
                if (dt_FuelMode != null)
                {



                    ddlFuelMode.DataTextField = "FuelMode";
                    ddlFuelMode.DataValueField = "ModeId";
                    ddlFuelMode.DataSource = dt_FuelMode;
                    ddlFuelMode.DataBind();
                }
            DataTable dt_FuelCompany = DAL.ExecuteDataTable(DAL.GetConnection(), CommandType.Text, string.Format(@"SELECT f.`CompanyId`,f.`CompanyName` FROM `hr_fuelcompany` f WHERE f.`IsDeleted` =0 ORDER BY f.`SOrder`;"));
            if (dt_FuelCompany != null)
            {



                ddlFuelCompany.DataTextField = "CompanyName";
                ddlFuelCompany.DataValueField = "CompanyId";
                ddlFuelCompany.DataSource = dt_FuelCompany;
                ddlFuelCompany.DataBind();
            }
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
  fcd.ID AS `Code`,
  fcd.`Emp_No`,
  empdet.`NAME`,
  hr.fcode,
  hr.`Fuel_Mode`,
  hr.`Fuel_Pday`,
  fcd.`Comments`,
  fcd.FromDate ,
fcd.ToDate,
fcd.`FuelCardNo`,
fcd.`FuelCardName`,
fcd.`FuelCompanyId`,
fcd.`CardLimit`
FROM
 hr_fuelcarddetail fcd 
  INNER JOIN `hr_employeepersonaldetail` empDet  ON fcd.`Emp_No` = empdet.`EMP_NO` 
LEFT JOIN hr_employeefueldetails hr  ON hr.`Emp_No`  = fcd.`Emp_No` AND hr.ToDate IS NULL
WHERE fcd.`ID`=@Code", new MySqlParameter("@Code", _fuelDetailCode.Text.Trim()));
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            txtCode.Text = _fuelDetailCode.Text.Trim();
                            txtEmployeeDescription.Text = dt.Rows[0]["name"].ToString();
                            txtEmployeeCode.Text = dt.Rows[0]["emp_no"].ToString();
                           
                            /*   if (dt.Rows[0]["Fuel_Mode"].ToString() == "PD")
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
                               }*/
                            ddlFuelMode.SelectedValue = (dt.Rows[0]["Fuel_Mode"].ToString() == "PD" && !string.IsNullOrEmpty(dt.Rows[0]["FuelCardNo"].ToString())) ? "PDC" : (dt.Rows[0]["Fuel_Mode"].ToString() == "FL" && !string.IsNullOrEmpty(dt.Rows[0]["FuelCardNo"].ToString())) ? "FLC" : "FLC";
                           
                            txtComments.Text = dt.Rows[0]["Comments"].ToString();
                            txtCardName.Text = dt.Rows[0]["FuelCardName"].ToString();
                            txtCardNo.Text = dt.Rows[0]["FuelCardNo"].ToString();
                            txtLitreValue.Text = dt.Rows[0]["CardLimit"].ToString();
                            ddlFuelCompany.SelectedValue =  dt.Rows[0]["FuelCompanyId"].ToString();
                            if (dt.Rows[0]["fromdate"] != DBNull.Value)
                            {
                                _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["fromdate"]);
                            }
                            else
                            {
                                txtFromDate.Text = "";
                            }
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
                            if (!string.IsNullOrEmpty(txtCardNo.Text))
                            {
                                txtCardName.Enabled = true;
                                txtCardNo.Enabled = true;
                            }
                            else
                            {
                                txtCardName.Enabled = false;
                                txtCardNo.Enabled = false;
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
                    // throw new ArgumentException("Employee Entry Date is not matched.");
                }
            }
            var month = _FromDate.SelectedDate.Value.Month;
            var year = _FromDate.SelectedDate.Value.Year;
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
            string sqlQuery = @"SELECT empFuDet.ID AS Code FROM hr_fuelcarddetail empFuDet
WHERE empFuDet.Emp_No=@Emp_No and empFuDet.ToDate is NULL LIMIT 1;";
            var lastRecordNo = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter("@Emp_no", txtEmployeeCode.Text.Trim()));
            if (lastRecordNo != null && lastRecordNo != DBNull.Value)
            {
                string message = string.Format("You should update ToDate of record number \"{0}\" for selected employee.", lastRecordNo.ToString());
                throw new ArgumentException(message);
            }

            /* Checking Whether employee exists or not */
            var employeeExistence = LCS.Exists(new List<Tuple<string, string>>() {
Tuple.Create<string, string>("hr_fuelcarddetail", "EMP_NO=@EMP_NO   and ToDate IS NULL")}, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()),  new MySqlParameter("@year", year.ToString()), new MySqlParameter("@month", month.ToString()) }
                                                   );

            if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Employee already has active fuel card.");
            }
            string fuelMode = ddlFuelMode.SelectedValue.ToString();
            if (fuelMode == "PDC")
            {
            bool IsPerDayDefine = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeefueldetails WHERE Emp_no = '" + txtEmployeeCode.Text.Trim() + "' and  ToDate IS NULL And  (Fuel_Mode = 'PD' || Fuel_Mode = 'FA') ) AS IsExist").Rows[0][0]) > 0 ? true : false;
            if (!IsPerDayDefine)
            {
                throw new ArgumentException("Please Define Per Day Fuel Firstly then assign Card.");
            }
       
            }
            bool IsRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeefueldetails WHERE Emp_no = '" + txtEmployeeCode.Text.Trim() + "' and  ToDate IS NULL) AS IsExist").Rows[0][0]) > 0 ? true : false;
            if (fuelMode == "FLC" && IsRecordExist)
            {
                throw new ArgumentException("Employee already has fuel allowance Please Close firstly then assign card.");
            }
        bool IsCardActive = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT IF(EXISTS(SELECT 1 FROM hr_fuelcarddetail WHERE `FuelCardNo` = '"+txtCardNo.Text.Trim()+"'  AND ToDate IS NULL), 1, 0)  AS IsExist").Rows[0][0]) > 0 ? true : false;
        if (IsCardActive)
        {
            throw new ArgumentException("This Fuel Card Already Assign to Another Employee.");
        }
       
        bool IsCardGivenToEmployee = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, $@"SELECT IF((SELECT 1 FROM hr_fuelcarddetail WHERE `FuelCardNo` = '{txtCardNo.Text.Trim()}' LIMIT 1),
IF((SELECT 1 FROM hr_fuelcarddetail
WHERE `FuelCardNo` = '{txtCardNo.Text.Trim()}'
AND(ToDate IS NULL
OR ToDate >= '{_FromDate.SelectedDate.Value.ToString("yyyy-MM-dd")}')
LIMIT 1), 1, 0), 0) AS Is_In_Use; ").Rows[0][0]) == 0 ? false : true;
        if (IsCardGivenToEmployee)
        {
            throw new ArgumentException("This Fuel Card Issue Date Is Less Then Previous Closing Date.");
        }


        if (LCS.IsExecutiveEmp(txtEmployeeCode.Text.Trim()) && StateHelper.user_role != "023" && StateHelper.userid!="135")
        {
            throw new ArgumentException("You are not authorized for Executive Emp");
        }
        else if (!LCS.IsExecutiveEmp(txtEmployeeCode.Text.Trim()) && StateHelper.user_role == "023"  && StateHelper.userid != "135")
        {
            throw new ArgumentException("You are not authorized for this Emp");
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

                    
                    string fuelmode = ddlFuelMode.SelectedValue.ToString();
                    //  if (rdbPD.Checked) fuelmode = "PD"; else if (rdbFL.Checked) fuelmode = "FL"; else fuelmode = "FA";
                    string _sqlQuery = string.Empty;
                    if (fuelmode == "PDC" || fuelmode == "FLC")
                    {
                        _sqlQuery = @"INSERT INTO hr_fuelcarddetail 
VALUES
  (
NULL,
@Emp_No,
@CardNo,
@CardName,
@FuelCompanyId,
@CardLimit,
@fromdate,
@todate,
@Comments,
@createdby,
@Created_Date,
NULL,
NULL
);";


                    }
                   
                    List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {

                       
                       
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                
                        new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                        new MySqlParameter("@todate",DBNull.Value),
                        new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                        new MySqlParameter("@CardNo",string.IsNullOrEmpty(txtCardNo.Text)?DBNull.Value:(object)txtCardNo.Text.Trim()),
                        new MySqlParameter("@CardName",string.IsNullOrEmpty(txtCardName.Text)?DBNull.Value:(object)txtCardName.Text.Trim()),
                        new MySqlParameter("@FuelCompanyId",ddlFuelCompany.SelectedValue.ToString()),
                        new MySqlParameter("@CardLimit",string.IsNullOrEmpty(txtLitreValue.Text)?0:(object)txtLitreValue.Text.Trim()),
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
            var month = _FromDate.SelectedDate.Value.Month;
            var year = _FromDate.SelectedDate.Value.Year;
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
            string sqlQuery = @"SELECT empFuDet.ID AS Code FROM hr_fuelcarddetail empFuDet
WHERE empFuDet.Emp_no=@Emp_no and empFuDet.ToDate IS NULL AND empFuDet.ID<>@Code LIMIT 1;";
            List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@Code",txtCode.Text.Trim())
            };
            object currentRecord = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, _params.ToArray());
            if (currentRecord != null && currentRecord != DBNull.Value)
            {
                throw new ArgumentException(string.Format("You've to update employee's current record.(i.e. Record # {0})", currentRecord));
            }
            /* Checking Whether employee exists or not */
            var employeeExistence = LCS.Exists(
                                new List<Tuple<string, string>>() {
                                                   Tuple.Create<string, string>("hr_employeefueldetails", "EMP_NO=@EMP_NO and Fcode=@Fcode and YEAR(FromDate)=@year and MONTH(FromDate)=@month and code<>@code")}, con, new MySqlParameter[] { new MySqlParameter("@EMP_NO", txtEmployeeCode.Text.Trim()), new MySqlParameter("@Code", txtCode.Text.Trim()), new MySqlParameter("@year", year.ToString()), new MySqlParameter("@month", month.ToString()) }
                                                   );

            if (employeeExistence.Tables[0].Rows[0][0].ToString().Equals("1", StringComparison.InvariantCultureIgnoreCase))
            {
                throw new ArgumentException("Employee already has fuel allowance in selected month.");
            }
            string fuelMode = ddlFuelMode.SelectedValue.ToString();
            bool IsRecordExist = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeefueldetails WHERE Emp_no = '" + txtEmployeeCode.Text.Trim() + "' and  ToDate IS NULL) AS IsExist").Rows[0][0]) > 0 ? true : false;
            if (fuelMode == "FLC" && IsRecordExist)
            {
                throw new ArgumentException("Employee already has fuel allowance Please Close firstly then assign card.");
            }
        if (fuelMode == "PDC")
        {
            bool IsPerDayDefine = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT EXISTS(SELECT * FROM hr_employeefueldetails WHERE Emp_no = '" + txtEmployeeCode.Text.Trim() + "' and  ToDate IS NULL And  (Fuel_Mode = 'PD' || Fuel_Mode = 'FA') ) AS IsExist").Rows[0][0]) > 0 ? true : false;
            
            if (!IsPerDayDefine)
            {
                throw new ArgumentException("Please Define Per Day Fuel Firstly then assign Card.");
            }

        }

        bool IsCardActive = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, "SELECT IF(EXISTS(SELECT 1 FROM hr_fuelcarddetail WHERE `FuelCardNo` = '" + txtCardNo.Text.Trim() + "' AND Emp_no <> '" + txtEmployeeCode.Text.Trim() + "'  AND ToDate IS NULL), 1, 0)  AS IsExist").Rows[0][0]) > 0 ? true : false;
        if (IsCardActive)
        {
            throw new ArgumentException("This Fuel Card Already Assign to Another Employee.");
        }
        bool IsCardGivenToEmployee = Convert.ToInt32(DAL.ExecuteDataTable(con, CommandType.Text, $@"SELECT IF((SELECT 1 FROM hr_fuelcarddetail WHERE `FuelCardNo` = '{txtCardNo.Text.Trim()}' LIMIT 1),
IF((SELECT 1 FROM hr_fuelcarddetail
WHERE `FuelCardNo` = '{txtCardNo.Text.Trim()}'
AND(ToDate IS NULL
OR ToDate >= '{_FromDate.SelectedDate.Value.ToString("yyyy-MM-dd")}')
LIMIT 1), 1, 0), 0) AS Is_In_Use; ").Rows[0][0]) == 0 ? false : true;
        if (IsCardGivenToEmployee && string.IsNullOrEmpty(_ToDate.SelectedDate.Value.ToString("yyyy-MM-dd")))
        {
            throw new ArgumentException("This Fuel Card Issue Date Is Less Then Previous Closing Date.");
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
                    string fuelmode = ddlFuelMode.SelectedValue.ToString();
                    // if (rdbPD.Checked) fuelmode = "PD"; else if (rdbFL.Checked) fuelmode = "FL"; else fuelmode = "FA";

                    string _sqlQuery = @"

UPDATE hr_fuelcarddetail fcd SET fcd.`FuelCardNo` = @CardNo ,fcd.`FuelCardName` =@CardName ,FuelCompanyId=@FuelCompanyId,CardLimit=@CardLimit,FromDate = @fromdate
, ToDate  =  @todate,fcd.`Comments` = @Comments , UpdatedBy = @updatedby,UpdatedDate = @Updated_Date  
WHERE Emp_No = @Emp_No   ;";

                    List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {
                        new MySqlParameter("@Code",txtCode.Text.Trim()),
                       
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                    
                        new MySqlParameter("@Fuel_Mode",fuelmode=="PDC"?"PD":fuelmode=="FLC"?"FL":fuelmode),
                        new MySqlParameter("@fromdate",_FromDate.SelectedDate),
                        new MySqlParameter("@ToDate",string.IsNullOrEmpty(txtToDate.Text)?DBNull.Value:GetToDate(txtToDate.Text)),
                        new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                         new MySqlParameter("@CardNo",string.IsNullOrEmpty(txtCardNo.Text)?DBNull.Value:(object)txtCardNo.Text.Trim()),
                        new MySqlParameter("@CardName",string.IsNullOrEmpty(txtCardName.Text)?DBNull.Value:(object)txtCardName.Text.Trim()),
                         new MySqlParameter("@FuelCompanyId",ddlFuelCompany.SelectedValue.ToString()),
                        new MySqlParameter("@CardLimit",string.IsNullOrEmpty(txtLitreValue.Text)?0:(object)txtLitreValue.Text.Trim()),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };
                    /* Recording Changes before update */

                    var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())

                };

                    LCS.AuditChanges(con, "hr_employeefueldetails", "U", _params);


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
                    ValidationForDelete(con);

                  
                    string qry = @"delete from hr_fuelcarddetail where ID = @Code";
                    MySqlParameter[] paramaters = new MySqlParameter[]
                            {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                            };
          

                    var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim()),
                new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim())

                };

                    _transaction = con.BeginTransaction();
                   // LCS.AuditChanges(con, "hr_fuelcarddetail", "D", _params);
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
        //protected void rdbPD_CheckedChanged(object sender, EventArgs e)
        //{

        //}
        private object GetToDate(string _toDate)
        {
            DateTime testDateTime;
            if (DateTime.TryParse(_toDate, new CultureInfo("EN-GB"), DateTimeStyles.AssumeLocal, out testDateTime))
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
            string query = $@" SELECT COUNT(*) FROM `hr_fuel_transaction` ft
 INNER JOIN `hr_fuelcarddetail` fd ON ft.`CardNumber` = fd.`FuelCardNo`
 WHERE ft.`CardNumber` = @card AND fd.`Emp_No` = @Emp_no ;";
            var  ISCardUsed = DAL.ExecuteScalar(
                con, CommandType.Text, query
                , new MySqlParameter("@card", txtCardNo.Text.Trim())
                , new MySqlParameter("@Emp_no", txtEmployeeCode.Text.Trim())
                );
            if (Convert.ToInt32(ISCardUsed)>0)
            {
                throw new ArgumentException(string.Format("You cannot delete this record.Employee Used  Card for Transaction."));
            }
        }


        protected void bulkFuelTransactionFile_UploadComplete(object sender, AjaxControlToolkit.AjaxFileUploadEventArgs e)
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
                bulkFuelTransactionFile.SaveAs(StateHelper.SignatureFilePath);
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
            int counter = 0;
            if (StateHelper.SignatureFilePath != null)
            {
                int row = 0;
                bool isFormatCorrect = true;
                using (var reader = new StreamReader(StateHelper.SignatureFilePath))
                {

                    while (!reader.EndOfStream)
                    {
                        BulkInsertionFuelTransactionRecords objModel = new BulkInsertionFuelTransactionRecords();
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        if (values.Length != 11)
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
                            objModel.SiteName = (values[0] == string.Empty) ? null : values[0].ToString();
                            objModel.DeliveryDate = (string.IsNullOrEmpty(values[1])) ? null : values[1].ToString();
                            objModel.DTime = (string.IsNullOrEmpty(values[2])) ? null : values[2].ToString();
                            objModel.CardNumber = (values[3] == string.Empty) ? null : values[3].Trim();
                            objModel.ReceiptNumber = (string.IsNullOrEmpty(values[4])) ? null : values[4].ToString();
                            objModel.AccountNumber = (values[5] == string.Empty) ? null : values[5].ToString();
                            objModel.Quantity = (string.IsNullOrEmpty(values[6])) ? 0 : Convert.ToDecimal(values[6]);
                            objModel.UnitPrice = (string.IsNullOrEmpty(values[7])) ? 0 : Convert.ToDecimal(values[7]);
                            objModel.GrossAmount = (string.IsNullOrEmpty(values[8])) ? 0 : Convert.ToDecimal(values[8]);
                            objModel.DriverName = (string.IsNullOrEmpty(values[9])) ? null : values[9].ToString();
                            objModel.FuelCompany = (string.IsNullOrEmpty(values[10])) ? null : values[10].ToString();


                            FuelTransactionList.Add(objModel);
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
                            int noOfRecords = DataEntry(FuelTransactionList, con).Result;
                            getdata();
                            buttonscheck();
                            message(noOfRecords + " Record Saved Successfully", false);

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
        protected void btnBulkDelete_Click(object sender, EventArgs e)
        {
            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT * FROM (
SELECT COUNT(ex.TID) AS Records,u.`userID`, u.username AS `CreatedBy`,ex.CreatedDate AS Created_Date
FROM  `hr_fuel_transaction` ex 
INNER JOIN `lcs_users` u ON u.`userID` = ex.`CreatedBy`
WHERE MONTH(ex.`CreatedDate`) IN (MONTH(CURRENT_DATE())  , MONTH(CURRENT_DATE - INTERVAL 1 MONTH))
AND YEAR(ex.`CreatedDate`) = YEAR(CURRENT_DATE())
GROUP BY  ex.CreatedDate ,ex.`CreatedBy`) AS xb WHERE xb.Records >1 
ORDER BY xb.Created_Date DESC;");
                if (dt != null)
                {

                    BDFuelTransactionRepeater.DataSource = dt;
                    BDFuelTransactionRepeater.DataBind();
                    RegisterPostBackControl();

                }


            }
        }

        private async Task<int> DataEntry(List<BulkInsertionFuelTransactionRecords> ftList, MySqlConnection con)
        {

            int noOfRowsEffected = 0;
            var trans = await con.BeginTransactionAsync();
            try
            {






                string tranDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss");
                string query = @"INSERT INTO `lcs_hr`.`hr_fuel_transaction` (
SiteName
,DeliveryDate
,DTime
,CardNumber
,ReceiptNumber
,AccountNumber
,Quantity
,UnitPrice
,GrossAmount
,DriverName
,FuelCompany
,CreatedBy
,CreatedDate
                        )
                        VALUES
                          (
@SiteName
,@DeliveryDate
,@DTime
,@CardNumber
,@ReceiptNumber
,@AccountNumber
,@Quantity
,@UnitPrice
,@GrossAmount
,@DriverName
,@fuelcomp
,@CreatedBy
,@CreatedDate
                          );";


                noOfRowsEffected = await con.ExecuteAsync(query, ftList.Select(x => new
                {
                    @SiteName = x.SiteName,
                    @DeliveryDate =  DateTime.ParseExact(x.DeliveryDate, "dd/MM/yy", CultureInfo.InvariantCulture).ToString("yyyy-MM-dd"),
                    @DTime = x.DTime,
                    @CardNumber = x.CardNumber.Remove(0,1),
                    @ReceiptNumber = x.ReceiptNumber,
                    @AccountNumber = x.AccountNumber,
                    @Quantity = x.Quantity,
                    @UnitPrice = x.UnitPrice,
                    @GrossAmount = x.GrossAmount,
                    @DriverName = x.DriverName,
                    @fuelcomp = x.FuelCompany,
                    @CreatedBy = StateHelper.userid,
                    @CreatedDate = tranDateTime,

                }), transaction: trans);

                trans.Commit();

                //noOfRowsDeleted = 0;
                //noOfRowsDeleted = await con.ExecuteAsync(query, dt, transaction: trans);

                //trans.Commit();


                await con.CloseAsync();


            }
            catch (MySqlException ex)
            {
                trans.Rollback();
                ErrorLogger.LogError(ex);
                throw;
            }


            return noOfRowsEffected;

        }

        protected void BDFuelTransactionRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {
                using (var con = DAL.GetConnection())
                {
                    string queryFileDownlaod = $@"SELECT * FROM hr_fuel_transaction p WHERE CreatedDate = '{e.CommandArgument.ToString().Split(',')[1]}' 
                                          AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}'; ";

                    DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, queryFileDownlaod);
                    if (dt != null && dt.Rows.Count > 0)
                    {

                        LCS.ExportToExcel(dt, Response, $"Fuel Transaction Records({e.CommandArgument.ToString().Split(',')[1]})", Context, "", "");

                    }


                }
            }
            else if (e.CommandName == "Delete")
            {
                using (var con = DAL.GetConnection())
                {
                    string queryFileDel = $@"Delete  FROM `hr_fuel_transaction`   WHERE CreatedDate = '{e.CommandArgument.ToString().Split(',')[1]}' AND CreatedBy = '{e.CommandArgument.ToString().Split(',')[0]}' ; ";
                    int rowsAffected = DAL.ExecuteNonQuery(con, CommandType.Text, queryFileDel);
                    btnBulkDelete_Click(null, null);
                    message(rowsAffected + " Record Delete Successfully", false);
                }
            }
        }
        private void RegisterPostBackControl()
        {
            foreach (RepeaterItem row in BDFuelTransactionRepeater.Items)
            {
                Button download = row.FindControl("btnDownload") as Button;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(download);
            }


        }
    
}



class BulkInsertionFuelTransactionRecords
{
    public int RowNumber { get; set; }
    public string SiteName { get; set; }
    public string DeliveryDate { get; set; }
    public string DTime { get; set; }
    public string CardNumber { get; set; }
    public string ReceiptNumber { get; set; }
    public string AccountNumber { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal GrossAmount { get; set; }
    public string DriverName { get; set; }
    public string FuelCompany { get; set; }


}