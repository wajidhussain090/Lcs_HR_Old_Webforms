using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;
using System.Text;
using System.Globalization;
using System.Web.Services;
using AjaxControlToolkit;

public partial class EmployeeRoutCode : Page
{

    private string lastRouteCodeDetailCode = "";
    private string lastRouteCode = "";
    private string currentEmpID = "";
    private string currentEmpName = "";
    private bool isExludeRBI = false;
    string page_id = "";
    protected void Page_PreInit(object sender, EventArgs e)
    {
        Label title = (Label)Master.FindControl("_pageTitle");
        title.Text = "Employee Route Code";
        DataRow dr = LCS.checkrights("003","002","008"); 
        page_id = "003002008";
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
        IsRBIExcludeCheck.Checked = false;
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
                                txtToDate.Text = "";
                                _ToDate.SelectedDate = null;


                            }

                        }
                    }
                    else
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
hr.`Code`,
empdet.`NAME`,
empdet.emp_no,
c.`FullName` AS City,
l.`LocationName`,
CONCAT(rthead.`Description`,' - ',rtHead.RouteCode) Route,
cc.`Name` AS LeopardType,
hr.`FromDate`,
hr.`ToDate`
FROM
`hr_employeeroutecode` hr
INNER JOIN `hr_employeepersonaldetail` empDet ON hr.`Emp_No` = empdet.`EMP_NO`
left JOIN `hr_routecodes_hdr` rtHead
ON hr.`RouteCode` = rtHead.`RouteCode` AND hr.citycode=rtHead.CityCode INNER JOIN lcs_user_location lul ON hr.CityCode=lul.city_code 
LEFT JOIN `couriercodetype` cc ON cc.`Id` = hr.`CodeType`
INNER JOIN `hr_city` c ON c.`Code` = empDet.`P_CITY_CODE`
INNER JOIN `lcs_setup`.`locations` l ON l.`LocationID` = hr.`LocationId`
WHERE lul.userid='" + StateHelper.userid + "' ORDER BY hr.`Code` desc  ");
    }
    protected void getdata()
    {
        try
        {
            ModeUpdate.Value = "0";
            txtCode.Text = "Auto Generated";
            txtEmployeeCode.Text = "";
            txtEmployeeDescription.Text = "";
            txtRouteDescription.Text = "";
            txtRouteCode.Text = "";
            txtComments.Text = "";
            _FromDate.SelectedDate = StateHelper.workingdate;
            txtToDate.Clear();
            _ToDate.SelectedDate = null;
            txtToDate.Enabled = false;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = GetGridData(con);
                if (dt != null)
                {
                    if (dt.Rows.Count == 0)
                    {
                        dt.Rows.Add(dt.NewRow());
                    }
                    dg1.PageIndex=0;	
                    dg1.DataSource = dt;
                    dg1.DataBind();
                    if (dt.Rows[0][0].ToString() == "")
                    {
                        dg1.Rows[0].Visible = false;
                    }
                }
                Session[page_id] = dt;

            }
            BindCourierCodeTypeDDL();
        }
        catch(Exception ex)
        {
            throw new ArgumentException("Error while fetching data.");
        }

    }
    protected void BindCourierCodeTypeDDL()
    {
        using (var con = DAL.GetConnection())
        {
            DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"SELECT ID,`NAME` FROM `couriercodetype` WHERE `IsDeleted` = 0 ORDER BY OrderID ASC;");
            if (dt != null)
            {
                DataRow toInsert = dt.NewRow();
                toInsert[0] = 0;
                toInsert[1] = "--Please Select--";
                dt.Rows.InsertAt(toInsert, 0);

                if (dt.Rows.Count > 0)
                {
                    ddlCourierCodeType.DataSource = dt;

                    ddlCourierCodeType.DataTextField = "NAME";
                    ddlCourierCodeType.DataValueField = "ID";
                    ddlCourierCodeType.DataBind();
                }

            }


        }
    }
    protected void bid_Click(object sender, EventArgs e)
    {
        try
        {
            ModeUpdate.Value = "1";
            txtToDate.Enabled = true;
            buttonscheck();
            LinkButton _routeCode = sender as LinkButton;

            using (var con = DAL.GetConnection())
            {
                DataTable dt = DAL.ExecuteDataTable(con, CommandType.Text, @"
SELECT 
  hr.`Code`,
hr.citycode,
hr.`LocationId`,
  empdet.`EMP_NO`,
  empdet.`NAME`,
  rthead.`RouteCode`,
  rthead.`Description` Route,
  hr.`FromDate`,
  hr.`ToDate`,
  hr.`Comments` ,
IFNULL(hr.CodeType,0) AS CodeType,
hr.RBIExclude
FROM
  `hr_employeeroutecode` hr 
  INNER JOIN `hr_employeepersonaldetail` empDet 
    ON hr.`Emp_No` = empdet.`EMP_NO` 
  INNER JOIN `hr_routecodes_hdr` rtHead 
    ON hr.`RouteCode` = rtHead.`RouteCode` and hr.citycode= rtHead.citycode
where hr.`Code`=@Code
", new MySqlParameter("@Code",_routeCode.Text.Trim()));
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCode.Text = _routeCode.Text.Trim();
                        txtEmployeeDescription.Text = dt.Rows[0]["NAME"].ToString();
                        txtEmployeeCode.Text = dt.Rows[0]["EMP_NO"].ToString();
                        txtRouteCode.Text = dt.Rows[0]["RouteCode"].ToString();
                        txtRouteDescription.Text = dt.Rows[0]["Route"].ToString();
                        _FromDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["FromDate"]);
                        ddlCourierCodeType.SelectedValue = dt.Rows[0]["CodeType"].ToString();

                        if (!Convert.IsDBNull(dt.Rows[0]["ToDate"]))
                        {
                            _ToDate.SelectedDate = Convert.ToDateTime(dt.Rows[0]["ToDate"]);
                            txtToDate.Enabled = false;
                            btnupdate.Enabled = false;
                            btndelete.Enabled = false;
                        }
                        else
                        {
                            _ToDate.SelectedDate = null;
                            txtToDate.Text = "";
                            txtToDate.Enabled = true;
                        }
                        //if (ddlCity.DataSource==null)
                        //{
                        //    GetCities(string.Empty, "City");
                        //    ddlCity.SelectedValue = dt.Rows[0]["citycode"].ToString();
                        //}
                        cddDdlCity.SelectedValue = dt.Rows[0]["citycode"].ToString();
                        cddDdlLoc.SelectedValue = dt.Rows[0]["LocationID"].ToString();
                        txtComments.Text = dt.Rows[0]["Comments"].ToString();
                        if (dt.Rows[0]["RBIExclude"].ToString() == "1")
                        { IsRBIExcludeCheck.Checked = true; }
                        else
                        {
                            IsRBIExcludeCheck.Checked = false;
                        }
                       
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
    private void ValidateInuptsInsert(MySqlConnection con, string cityid)
    {
        //if (StateHelper.roleDesc != "Developers")
        //{
        //    if (Convert.ToDateTime(StateHelper.workingdate.ToString("MM/dd/yyyy")) != Convert.ToDateTime(LCS.GetEmpCreatedate(txtEmployeeCode.Text.Trim()).ToString("MM/dd/yyyy")))
        //    {
        //        throw new ArgumentException("Employee Entry Date is not matched.");
        //    }
        //}

        var validation_Ds = LCS.Exists(
           new List<Tuple<string, string>>(){
                    Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and Name=@Name and EMP_STATUS <> 'I'"),             
                    Tuple.Create<string,string>("hr_routecodes_hdr","RouteCode=@RouteCode")
                }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@Name", txtEmployeeDescription.Text.Trim()), new MySqlParameter("@RouteCode", txtRouteCode.Text.Trim()) }
           );

        if (validation_Ds != null)
        {
            if (validation_Ds.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            {
                txtEmployeeDescription.Focus();
                throw new ArgumentException("Employee does not exist in database.");
            }

            if (validation_Ds.Tables[1].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            {
                txtEmployeeDescription.Focus();
                throw new ArgumentException("Route does not exist in database.");
            }

        }


        if (!string.IsNullOrEmpty(currentEmpID) || !string.IsNullOrEmpty(currentEmpName))
        {
            if(currentEmpID.Equals(txtEmployeeCode.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
                throw new ArgumentException(string.Format("{1} is already on {0} Route .", txtRouteDescription.Text.Trim().ToDQuote(), currentEmpName.ToDQuote()));
            else
                throw new ArgumentException(string.Format("{1} is currently on {0} Route.", txtRouteDescription.Text.Trim().ToDQuote(), currentEmpName.ToDQuote()));
        }

        if (lastRouteCode.Equals(txtRouteCode.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("Employee already have current Route Code which you are assigning.");
        }

        //var sqlQuery = @"SELECT ToDate FROM hr_employeeroutecode WHERE RouteCode=@RouteCode and citycode = '" + dropDownCity.SelectedValue + "' ORDER BY CODE DESC LIMIT 0,1";

        //DateTime? lastRouteCodeDate = null;
        //var lastTimeDateFetched = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@RouteCode", txtRouteCode.Text.Trim()) });

        //if (lastTimeDateFetched != null)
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
            //{
        string sqlQuery = @"SELECT empRc.Code FROM hr_employeeroutecode  empRc
WHERE empRc.Emp_No=@Emp_No and empRc.ToDate is NULL   AND empRc.RouteCode=@RouteCode AND empRc.citycode=@citycode LIMIT 1;";
            //    txtFromDate.Focus();
        var lastRecordNo = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,
            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@RouteCode",txtRouteCode.Text.Trim()),
            new MySqlParameter("@citycode",cityid)
            );
        if(lastRecordNo != null && lastRecordNo != DBNull.Value)
        {
            string message = string.Format("You should update ToDate of record number \"{0}\" for selected employee.",lastRecordNo.ToString());
            throw new ArgumentException(message);
        }


    }
    private void GetCurrentRouteCodeDetails(MySqlConnection con, string empID,string city, out string routeCodeDetailCode, out string routeCode, out string _currentEmpID, out string _currentEmpName)
    {
        routeCodeDetailCode = "";
        routeCode = "";
        _currentEmpID = "";
        _currentEmpName = "";
        string sqlQuery = "";
        List<MySqlParameter> _params = new List<MySqlParameter>();

        _params.Add(new MySqlParameter("@Emp_No", empID));

        _params.Add(new MySqlParameter("@RouteCode", txtRouteCode.Text.Trim()));
        _params.Add(new MySqlParameter("@city", city));

        if (ModeUpdate.Value == "0")
        {

            sqlQuery = @"SELECT 
    rout.Emp_No, det.NAME
FROM
    hr_employeeroutecode rout
        INNER JOIN
    hr_employeepersonaldetail det
    on rout.Emp_No=det.EMP_NO
    where rout.ToDate is null and RouteCode=@RouteCode and citycode=@city
LIMIT 0,1

";
        }
        else
        {
            sqlQuery = @"SELECT 
    rout.Emp_No, det.NAME
FROM
    hr_employeeroutecode rout
        INNER JOIN
    hr_employeepersonaldetail det
    on rout.Emp_No=det.EMP_NO
    where rout.ToDate is null and rout.RouteCode=@RouteCode and rout.code<>@code and citycode=@city 
LIMIT 0,1

";
            _params.Add(new MySqlParameter("@code", txtCode.Text.Trim()));
        }
        




        var CurrentRouteCode_Dt = DAL.ExecuteDataTable(con, CommandType.Text, sqlQuery, _params.ToArray());
        if (CurrentRouteCode_Dt != null)
        {
            if (CurrentRouteCode_Dt.Rows.Count > 0)
            {
                if (!CurrentRouteCode_Dt.Rows[0]["Emp_No"].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    //routeCodeDetailCode = latestRouteCode_Dt.Rows[0][0].ToString();
                    _currentEmpID = CurrentRouteCode_Dt.Rows[0]["Emp_No"].ToString();

                }
                if (!CurrentRouteCode_Dt.Rows[0]["NAME"].ToString().Equals(string.Empty, StringComparison.InvariantCultureIgnoreCase))
                {
                    _currentEmpName = CurrentRouteCode_Dt.Rows[0]["NAME"].ToString();
                    //routeCode = latestRouteCode_Dt.Rows[0][1].ToString();
                }
            }

        }

    }
    protected void btnsave_Click(object sender, EventArgs e)
    {

        MySqlTransaction _transaction = null;
        try
        {
            isExludeRBI = IsRBIExcludeCheck.Checked ? true : false;
            using (var con = DAL.GetConnection())
            {
                var cityid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.P_CITY_CODE  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='"+txtEmployeeCode.Text+"'");
               // var LocationID = DAL.ExecuteScalar(con, CommandType.Text, "SELECT `LocationId` FROM `hr_employeelocationdetails` WHERE Emp_no = '" + txtEmployeeCode.Text + "' ORDER BY Created_Date DESC LIMIT 1;");
                if (cityid == null)
                {
                    throw new ArgumentException("Employee City not found.");
                }
                //if (LocationID == null)
                //{
                //    throw new ArgumentException("Employee Location not found.");
                //}
                /* Only 1 Route can be active @ a time 
                   1 employee can be over more than 1 route
                 */

                /* Fetching lastRouteCouteDetail code and lastRouteCode */
                GetCurrentRouteCodeDetails(con, txtEmployeeCode.Text.Trim(), cityid.ToString() ,  out lastRouteCodeDetailCode, out lastRouteCode, out currentEmpID, out currentEmpName);

                /* Validation checking */
                ValidateInuptsInsert(con,cityid.ToString());

                /* Generating Auto ID */
                string _routeCode = LCS.GetID("hr_employeeroutecode", "Code");

                string _sqlQuery = @"INSERT INTO hr_employeeroutecode 
VALUES
  (
    @Code,
    @RouteCode,
    @citycode,
     @locationID,
    @Emp_No,
    @FromDate,
    @ToDate,
    @Comments,
    @codeType,
    @isRBIExclude,
    @CreatedBy,
    @Created_Date,
    @UpdatedBy,
    @Updated_Date);";
                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                   new MySqlParameter("@Code",_routeCode),
                   new MySqlParameter("@RouteCode",txtRouteCode.Text.Trim()),
                   new MySqlParameter("@citycode",cityid.ToString()),
                   new MySqlParameter("@locationID",Convert.ToInt32(ddlLocation.SelectedValue)),
                   new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                   new MySqlParameter("@FromDate",_FromDate.SelectedDate.Value),                   
                   new MySqlParameter("@ToDate", DBNull.Value),
                   new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                   new MySqlParameter("@codeType",ddlCourierCodeType.SelectedValue),
                   new MySqlParameter("@isRBIExclude",isExludeRBI),
                          new MySqlParameter("@createdby",StateHelper.userid),
                          new MySqlParameter("@Created_Date",DateTime.Now),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };

                //if (!string.IsNullOrEmpty(lastRouteCodeDetailCode))
                //{
                //    _sqlQuery += "Update hr_employeeroutecode set ToDate=@toDateLast where code=@lastRouteCodeDetailCode;";
                //    paramaters.Add(new MySqlParameter("@lastRouteCodeDetailCode", lastRouteCodeDetailCode));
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

    private void ValidateInputsForUpdate(MySqlConnection con, string cityid)
    {

        var validation_Ds = LCS.Exists(
        new List<Tuple<string, string>>(){              
              Tuple.Create<string,string>("hr_employeepersonaldetail","Emp_No=@Emp_No and Name=@Name"),                    
                    Tuple.Create<string,string>("hr_routecodes_hdr","RouteCode=@RouteCode")
                }, con, new MySqlParameter[] { new MySqlParameter("@Emp_No", txtEmployeeCode.Text.Trim()), new MySqlParameter("@Name", txtEmployeeDescription.Text.Trim()), new MySqlParameter("@RouteCode", txtRouteCode.Text.Trim()), new MySqlParameter("@Code", txtCode.Text.Trim()) }
        );

        if (validation_Ds != null)
        {
            if (validation_Ds.Tables[0].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            {
                txtEmployeeDescription.Focus();
                throw new ArgumentException("Employee does not exist in database.");
            }

            if (validation_Ds.Tables[1].Rows[0][0].ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
            {
                txtRouteDescription.Focus();
                throw new ArgumentException("Route does not exist in database.");
            }

        }

        if (!string.IsNullOrEmpty(currentEmpID) || !string.IsNullOrEmpty(currentEmpName))
        {
            if(currentEmpID.Equals(txtEmployeeCode.Text.Trim(), StringComparison.InvariantCultureIgnoreCase))
                throw new ArgumentException(string.Format("{1} is already currently on {0} Route.", txtRouteDescription.Text.Trim().ToDQuote(), currentEmpName.ToDQuote()));
            else
                throw new ArgumentException(string.Format("{1} is currently on {0} Route.", txtRouteDescription.Text.Trim().ToDQuote(), currentEmpName.ToDQuote()));
        }

        if (!string.IsNullOrEmpty(txtToDate.Text))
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


        string sqlQuery = @"SELECT empRc.Code FROM hr_employeeroutecode  empRc
WHERE empRc.Emp_No=@Emp_No and empRc.ToDate is NULL   AND empRc.RouteCode=@RouteCode 
AND empRc.citycode=@citycode and empRc.Code<>@Code
LIMIT 1;";
        List<MySqlParameter> _params = new List<MySqlParameter>(){
            new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
            new MySqlParameter("@Code",txtCode.Text.Trim())  ,          
            new MySqlParameter("@RouteCode",txtRouteCode.Text.Trim())  ,
            new MySqlParameter("@citycode",cityid)
            };
        //    }
        //}
        object currentRecord = DAL.ExecuteScalar(con,CommandType.Text,sqlQuery,_params.ToArray());
        if(currentRecord != null && currentRecord != DBNull.Value)
        {
            throw new ArgumentException(string.Format("You've to update employee's current record.(i.e. Record # {0})",currentRecord));
        }

        #region Old


        //    lastRouteCodeDate = Convert.ToDateTime(lastTimeDateFetched);

        //        txtFromDate.Focus();
        //        throw new ArgumentException(string.Format("From Date should be greater than \"{0}\"", lastRouteCodeDate.Value.ToString("dd/MM/yyyy")));
        //    }
            //if (_FromDate.SelectedDate.Value.AddDays(-1) == lastRouteCodeDate.Value)
            //{
            //    txtFromDate.Focus();
            //    throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", lastRouteCodeDate.Value.ToString("dd/MM/yyyy")));
            //}
        //}



        //        var sqlQuery = @"SELECT EffectiveFrom FROM hr_employeeroutecode WHERE code<>@code and emp_no=@emp_no
        //ORDER BY CODE DESC 
        //LIMIT 0,1";

        //        DateTime? latestTime = null;
        //        var lastFromDateFetched = DAL.ExecuteScalar(con, CommandType.Text, sqlQuery, new MySqlParameter[] { new MySqlParameter("@code", txtCode.Text.Trim()), new MySqlParameter("@emp_no", txtEmployeeCode.Text.Trim()) });

        //        if (lastFromDateFetched != null)
        //        {
        //            latestTime = Convert.ToDateTime(lastFromDateFetched);
        //        }

        //        if (latestTime.HasValue)
        //        {
        //            if (_FromDate.SelectedDate <= latestTime.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("Date from should be greater than \"{0}\"", latestTime.Value.AddDays(1).ToString("dd/MM/yyyy")));
        //            }
        //            if (_FromDate.SelectedDate.Value.AddDays(-1) == latestTime.Value)
        //            {
        //                txtFromDate.Focus();
        //                throw new ArgumentException(string.Format("There should be at least 2 days difference between \"{0}\" and the date you have selected.", latestTime.Value.ToString("dd/MM/yyyy")));
        //            }
        //        }
        #endregion



    }
    protected void btnupdate_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            isExludeRBI = IsRBIExcludeCheck.Checked ? true : false;
            using (var con = DAL.GetConnection())
            {
                var cityid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.P_CITY_CODE  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + txtEmployeeCode.Text + "'");
              //  var LocationID = DAL.ExecuteScalar(con, CommandType.Text, "SELECT `LocationId` FROM `hr_employeelocationdetails` WHERE Emp_no = '" + txtEmployeeCode.Text + "' ORDER BY Created_Date DESC LIMIT 1;");
                if (cityid == null)
                {
                    throw new ArgumentException("Employee City not found.");
                }
                //if (LocationID == null)
                //{
                //    throw new ArgumentException("Employee Location not found.");
                //}
                /* Fetching lastRouteCouteDetail code and lastRouteCode */
                GetCurrentRouteCodeDetails(con, txtEmployeeCode.Text.Trim(),cityid.ToString(), out lastRouteCodeDetailCode, out lastRouteCode, out currentEmpID, out currentEmpName);

                /* Updation Validation */
                ValidateInputsForUpdate(con,cityid.ToString());


                string _sqlQuery = @"UPDATE 
  hr_employeeroutecode 
SET  
  RouteCode = @RouteCode,
  citycode = @citycode,
LocationId =@locationID, 
  Emp_No = @Emp_No,
  FromDate = @FromDate,
  ToDate = @ToDate,
  Comments = @Comments,
CodeType = @codeType,
RBIExclude=@IsRbiExclude,
  UpdatedBy = @UpdatedBy,
  Updated_Date = @Updated_Date 
WHERE Code = @Code ;";
                List<MySqlParameter> paramaters = new List<MySqlParameter>
                        {                         
                        new MySqlParameter("@Code",txtCode.Text.Trim()),
                        new MySqlParameter("@RouteCode",txtRouteCode.Text.Trim()),
                        new MySqlParameter("@citycode",cityid.ToString()),
                         new MySqlParameter("@locationID",Convert.ToInt32(ddlLocation.SelectedValue)),
                        new MySqlParameter("@Emp_No",txtEmployeeCode.Text.Trim()),
                        new MySqlParameter("@FromDate",_FromDate.SelectedDate),  
                        new MySqlParameter("@ToDate",_ToDate.SelectedDate),
                        new MySqlParameter("@Comments",string.IsNullOrEmpty(txtComments.Text)?DBNull.Value:(object)txtComments.Text.Trim()),
                          new MySqlParameter("@codeType",ddlCourierCodeType.SelectedValue),
                          new MySqlParameter("@IsRbiExclude",isExludeRBI),
                          new MySqlParameter("@updatedby",StateHelper.userid),
                          new MySqlParameter("@Updated_Date",DateTime.Now)
                        };



                //if (!string.IsNullOrEmpty(lastRouteCodeDetailCode))
                //{
                //    _sqlQuery += "Update hr_employeeroutecode set ToDate=@toDateLast where code=@lastRouteCodeDetailCode;";
                //    paramaters.Add(new MySqlParameter("@lastRouteCodeDetailCode", lastRouteCodeDetailCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast", _FromDate.SelectedDate.Value.AddDays(-1)));
                //}



                _transaction = con.BeginTransaction();

                /* Recording Changes before update */

                    var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim())
                };

                    LCS.AuditChanges(con,"hr_employeeroutecode","U",_params);
                    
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
    private void ValidateIfRecordIsDeletable(MySqlConnection con, string cityid)
    {
        //var validations = LCS.Exists(new List<Tuple<string,string>>(){
        //                    Tuple.Create<string,string>("hr_employeeroutecode","code=@code and ToDate IS NOT NULL")
        
        //            },con,new MySqlParameter[] {new MySqlParameter("@code",txtCode.Text.Trim())
        



        string query = @"select Code  from hr_employeeroutecode empRc
 where empRc.Code>@code and empRc.Emp_no=@Emp_no and empRc.ToDate is NULL 
AND empRc.RouteCode=@RouteCode and empRc.citycode=@citycode LIMIT 1;";
        var lastActiveRecord = DAL.ExecuteScalar(
            con,CommandType.Text,query
            ,new MySqlParameter("@code",txtCode.Text.Trim())
            ,new MySqlParameter("@Emp_no",txtEmployeeCode.Text.Trim())
            ,new MySqlParameter("@RouteCode",txtRouteCode.Text.Trim())
            ,new MySqlParameter("@citycode",cityid)
            );
        if(lastActiveRecord != DBNull.Value && lastActiveRecord != null)
        {

            throw new ArgumentException(string.Format("You cannot delete this record.You have to update ToDate of record # {0}.",lastActiveRecord));
        }
    }
    protected void btndelete_Click(object sender, EventArgs e)
    {
        MySqlTransaction _transaction = null;
        try
        {
            using (var con = DAL.GetConnection())
            {
                var cityid = DAL.ExecuteScalar(con, CommandType.Text, "SELECT he.P_CITY_CODE  FROM hr_employeepersonaldetail he WHERE he.EMP_NO='" + txtEmployeeCode.Text + "'");
                if (cityid == null)
                {
                    throw new ArgumentException("Employee City not found.");
                }
                /* Checking if current record can be deleted or not */
                ValidateIfRecordIsDeletable(con,cityid.ToString());

                /* Chcecking for child records */
                if (LCS.CheckReferences("hr_employeeroutecode", new Dictionary<string, object> { { "Code", txtCode.Text.Trim() } }))
                {
                    throw new ArgumentException("This Record has been referenced in another table");
                }


                string deleteQuery = @"delete from hr_employeeroutecode where Code = @Code;";

                List<MySqlParameter> paramaters = new List<MySqlParameter>()
                        {
                          new MySqlParameter("@Code",txtCode.Text.Trim()),
                        };

                //if(!string.IsNullOrEmpty(lastRouteCodeDetailCode))
                //{
                //    deleteQuery += "Update hr_employeeroutecode set ToDate=@toDateLast where code=@lastRouteCodeDetailCode;";
                //    paramaters.Add(new MySqlParameter("@lastRouteCodeDetailCode",lastRouteCodeDetailCode));
                //    paramaters.Add(new MySqlParameter("@toDateLast",DBNull.Value));
                //}

                _transaction = con.BeginTransaction();
                /* Recording Changes before delete */

                    var _params = new MySqlParameter[] {
                    new MySqlParameter("@Code",txtCode.Text.Trim())
                };

                    LCS.AuditChanges(con,"hr_employeeroutecode","D",_params);
                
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
            if(Session[page_id] != null)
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

    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetCities(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _cities = new List<CascadingDropDownNameValue>();

        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, string.Format(@"SELECT Code, FullName  FROM hr_city where Code in ({0})", StateHelper.usercities));
            while (reader.Read())
            {
                _cities.Add(new CascadingDropDownNameValue(reader["FullName"].ToString(), reader["CODE"].ToString()));
            }
        }


        return _cities.ToArray();

    }
    [WebMethod, System.Web.Script.Services.ScriptMethodAttribute()]
    public static CascadingDropDownNameValue[] GetLocations(string knownCategoryValues, string category)
    {

        List<CascadingDropDownNameValue> _LocationList = new List<CascadingDropDownNameValue>();
        string sqlQuery = @"SELECT l.`LocationID`,l.`LocationName` FROM `lcs_setup`.`locations` l 
INNER JOIN hr_locationmapping LM ON LM.GlLocationId =L.LocationID
WHERE l.`BILLINGCITYID` = (SELECT c.`station_id` FROM `hr_city` c WHERE c.`Code` = @cityID)";
        var cityCode = CascadingDropDown.ParseKnownCategoryValuesString(knownCategoryValues);
        using (var con = DAL.GetConnection())
        {
            var reader = DAL.ExecuteReader(con, CommandType.Text, sqlQuery, new MySqlParameter("@cityID", cityCode["city"]));
            while (reader.Read())
            {
                _LocationList.Add(new CascadingDropDownNameValue(reader["LocationName"].ToString(), reader["LocationID"].ToString()));

            }
        }


        return _LocationList.ToArray();

    }


    protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
    {
       
    }
}